using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Tests.EditMode.Buildings
{
    public sealed class BuildingTests
    {
        [Test]
        public void CreateReady_NullDefinition_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => Building.CreateReady(null, new GridPosition(0, 0)));
        }

        [Test]
        public void CreateUnderConstruction_NullDefinition_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => Building.CreateUnderConstruction(null, new GridPosition(0, 0)));
        }

        [Test]
        public void CreateReady_ValidArguments_StartsReadyAtFirstLevel()
        {
            FakeBuildingDefinition definition = CreateDefinition(maxLevel: 3);
            var origin = new GridPosition(4, 2);

            Building building = Building.CreateReady(definition, origin);

            Assert.That(building.Definition, Is.SameAs(definition));
            Assert.That(building.Origin, Is.EqualTo(origin));
            Assert.That(building.Level, Is.EqualTo(Building.FirstLevel));
            Assert.That(building.Status, Is.EqualTo(BuildingStatus.Ready));
            Assert.That(building.IsReady, Is.True);
            Assert.That(building.IsMaxLevel, Is.False);
            Assert.That(building.CanStartUpgrade, Is.True);
        }

        [Test]
        public void CreateUnderConstruction_ValidArguments_StartsUnderConstructionAtFirstLevel()
        {
            Building building = Building.CreateUnderConstruction(CreateDefinition(maxLevel: 3), new GridPosition(0, 0));

            Assert.That(building.Level, Is.EqualTo(Building.FirstLevel));
            Assert.That(building.Status, Is.EqualTo(BuildingStatus.UnderConstruction));
            Assert.That(building.IsReady, Is.False);
            Assert.That(building.CanStartUpgrade, Is.False);
        }

        [Test]
        public void CompleteWork_UnderConstruction_BecomesReadyAtFirstLevel()
        {
            Building building = Building.CreateUnderConstruction(CreateDefinition(maxLevel: 3), new GridPosition(0, 0));

            building.CompleteWork();

            Assert.That(building.Status, Is.EqualTo(BuildingStatus.Ready));
            Assert.That(building.Level, Is.EqualTo(Building.FirstLevel));
        }

        [Test]
        public void StartUpgrade_ReadyBelowMaxLevel_StartsUpgradingAndKeepsLevel()
        {
            Building building = Building.CreateReady(CreateDefinition(maxLevel: 3), new GridPosition(0, 0));

            building.StartUpgrade();

            Assert.That(building.Status, Is.EqualTo(BuildingStatus.Upgrading));
            Assert.That(building.Level, Is.EqualTo(Building.FirstLevel));
            Assert.That(building.CanStartUpgrade, Is.False);
        }

        [Test]
        public void CompleteWork_Upgrading_RaisesLevelByOneAndBecomesReady()
        {
            Building building = Building.CreateReady(CreateDefinition(maxLevel: 3), new GridPosition(0, 0));
            building.StartUpgrade();

            building.CompleteWork();

            Assert.That(building.Level, Is.EqualTo(2));
            Assert.That(building.Status, Is.EqualTo(BuildingStatus.Ready));
        }

        [Test]
        public void CompleteWork_ReachingMaxLevel_MarksBuildingAsMaxLevel()
        {
            Building building = Building.CreateReady(CreateDefinition(maxLevel: 3), new GridPosition(0, 0));

            UpgradeOnce(building);
            UpgradeOnce(building);

            Assert.That(building.Level, Is.EqualTo(3));
            Assert.That(building.IsMaxLevel, Is.True);
            Assert.That(building.CanStartUpgrade, Is.False);
        }

        [Test]
        public void StartUpgrade_AtMaxLevel_ThrowsInvalidOperationAndKeepsState()
        {
            Building building = Building.CreateReady(CreateDefinition(maxLevel: 2), new GridPosition(0, 0));
            UpgradeOnce(building);

            Assert.Throws<InvalidOperationException>(() => building.StartUpgrade());
            Assert.That(building.Level, Is.EqualTo(2));
            Assert.That(building.Status, Is.EqualTo(BuildingStatus.Ready));
        }

        [Test]
        public void StartUpgrade_UnderConstruction_ThrowsInvalidOperation()
        {
            Building building = Building.CreateUnderConstruction(CreateDefinition(maxLevel: 3), new GridPosition(0, 0));

            Assert.Throws<InvalidOperationException>(() => building.StartUpgrade());
        }

        [Test]
        public void StartUpgrade_AlreadyUpgrading_ThrowsInvalidOperation()
        {
            Building building = Building.CreateReady(CreateDefinition(maxLevel: 3), new GridPosition(0, 0));
            building.StartUpgrade();

            Assert.Throws<InvalidOperationException>(() => building.StartUpgrade());
        }

        [Test]
        public void CompleteWork_Ready_ThrowsInvalidOperation()
        {
            Building building = Building.CreateReady(CreateDefinition(maxLevel: 3), new GridPosition(0, 0));

            Assert.Throws<InvalidOperationException>(() => building.CompleteWork());
        }

        [Test]
        public void StartUpgradeAndCompleteWork_ChangeState_RaiseChangedWithTheBuilding()
        {
            Building building = Building.CreateReady(CreateDefinition(maxLevel: 3), new GridPosition(0, 0));
            var raised = new List<(Building Sender, BuildingStatus Status, int Level)>();
            building.Changed += sender => raised.Add((sender, sender.Status, sender.Level));

            UpgradeOnce(building);

            Assert.That(raised.Count, Is.EqualTo(2));
            Assert.That(raised[0], Is.EqualTo((building, BuildingStatus.Upgrading, 1)));
            Assert.That(raised[1], Is.EqualTo((building, BuildingStatus.Ready, 2)));
        }

        [Test]
        public void DailyProduction_AfterUpgrade_ReturnsTheNewLevelsProduction()
        {
            FakeBuildingDefinition definition = CreateDefinition(maxLevel: 3)
                .WithDailyProduction(1, new ResourceAmount(ResourceType.Wood, 20))
                .WithDailyProduction(2, new ResourceAmount(ResourceType.Wood, 30));
            Building building = Building.CreateReady(definition, new GridPosition(0, 0));

            UpgradeOnce(building);

            Assert.That(building.DailyProduction, Is.EqualTo(new[] { new ResourceAmount(ResourceType.Wood, 30) }));
        }

        [Test]
        public void DailyTrainingCapacity_AfterUpgrade_ReturnsTheNewLevelsCapacity()
        {
            // Barracks capacity from doc 03: 3 / 5 / 8 troops per day.
            FakeBuildingDefinition definition = CreateDefinition(maxLevel: 3)
                .WithDailyTrainingCapacity(1, 3)
                .WithDailyTrainingCapacity(2, 5)
                .WithDailyTrainingCapacity(3, 8);
            Building building = Building.CreateReady(definition, new GridPosition(0, 0));
            Assert.That(building.DailyTrainingCapacity, Is.EqualTo(3));

            UpgradeOnce(building);
            UpgradeOnce(building);

            Assert.That(building.DailyTrainingCapacity, Is.EqualTo(8));
        }

        [Test]
        public void Occupies_CellOfItsFootprint_ReturnsTrue()
        {
            Building building = Building.CreateReady(CreateDefinition(3), new GridPosition(4, 2));

            Assert.That(building.Occupies(new GridPosition(5, 3)), Is.True);
        }

        [Test]
        public void Occupies_CellNextToIt_ReturnsFalse()
        {
            Building building = Building.CreateReady(CreateDefinition(3), new GridPosition(4, 2));

            Assert.That(building.Occupies(new GridPosition(6, 3)), Is.False);
        }

        private static void UpgradeOnce(Building building)
        {
            building.StartUpgrade();
            building.CompleteWork();
        }

        private static FakeBuildingDefinition CreateDefinition(int maxLevel)
        {
            return new FakeBuildingDefinition(
                new Footprint(2, 2),
                new ResourceCost(new ResourceAmount(ResourceType.Wood, 40)),
                maxLevel: maxLevel);
        }
    }
}
