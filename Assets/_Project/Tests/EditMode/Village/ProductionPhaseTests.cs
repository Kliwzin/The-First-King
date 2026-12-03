using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Tests.EditMode.Buildings;

namespace TheFirstKing.Tests.EditMode.Village
{
    public sealed class ProductionPhaseTests
    {
        private const int NextDay = 2;

        private BuildingRegistry _registry;
        private ResourceWallet _wallet;
        private ProductionPhase _phase;
        private FakeBuildingDefinition _lumberMill;
        private List<Building> _produced;

        [SetUp]
        public void SetUp()
        {
            _registry = new BuildingRegistry();
            _wallet = new ResourceWallet();
            _phase = new ProductionPhase(_registry, _wallet);
            _produced = new List<Building>();
            _phase.BuildingProduced += _produced.Add;

            // Madeireira from doc 03: 20 / 30 / 45 wood per day.
            _lumberMill = new FakeBuildingDefinition(new Footprint(2, 2), ResourceCost.Empty)
                .WithDailyProduction(1, new ResourceAmount(ResourceType.Wood, 20))
                .WithDailyProduction(2, new ResourceAmount(ResourceType.Wood, 30))
                .WithDailyProduction(3, new ResourceAmount(ResourceType.Wood, 45));
        }

        [Test]
        public void Constructor_NullRegistry_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ProductionPhase(null, _wallet));
        }

        [Test]
        public void Constructor_NullWallet_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ProductionPhase(_registry, null));
        }

        [Test]
        public void Phase_Always_IsProduction()
        {
            Assert.That(_phase.Phase, Is.EqualTo(DayPhase.Production));
        }

        [Test]
        public void OnDayAdvanced_ReadyBuilding_AddsItsLevelProduction()
        {
            _registry.Add(Building.CreateReady(_lumberMill, new GridPosition(0, 0)));

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(20));
        }

        [Test]
        public void OnDayAdvanced_UpgradedBuilding_AddsTheNewLevelProduction()
        {
            Building building = Building.CreateReady(_lumberMill, new GridPosition(0, 0));
            building.StartUpgrade();
            building.CompleteWork();
            _registry.Add(building);

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(30));
        }

        [Test]
        public void OnDayAdvanced_BuildingUnderConstruction_ProducesNothing()
        {
            _registry.Add(Building.CreateUnderConstruction(_lumberMill, new GridPosition(0, 0)));

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(0));
        }

        [Test]
        public void OnDayAdvanced_SeveralBuildingsAndResources_AddsEverything()
        {
            FakeBuildingDefinition mixed = new FakeBuildingDefinition(new Footprint(2, 2), ResourceCost.Empty)
                .WithDailyProduction(1, new ResourceAmount(ResourceType.Food, 25), new ResourceAmount(ResourceType.Gold, 10));
            _registry.Add(Building.CreateReady(_lumberMill, new GridPosition(0, 0)));
            _registry.Add(Building.CreateReady(_lumberMill, new GridPosition(2, 0)));
            _registry.Add(Building.CreateReady(mixed, new GridPosition(4, 0)));

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(40));
            Assert.That(_wallet.Get(ResourceType.Food), Is.EqualTo(25));
            Assert.That(_wallet.Get(ResourceType.Gold), Is.EqualTo(10));
        }

        [Test]
        public void OnDayAdvanced_BuildingThatProducesNothing_LeavesWalletUnchanged()
        {
            var barracks = new FakeBuildingDefinition(new Footprint(3, 3), ResourceCost.Empty, isUnique: true);
            _registry.Add(Building.CreateReady(barracks, new GridPosition(0, 0)));
            int changes = 0;
            _wallet.AmountChanged += (_, _) => changes++;

            _phase.OnDayAdvanced(NextDay);

            Assert.That(changes, Is.EqualTo(0));
        }

        [Test]
        public void GameCalendar_BuildingPlacedToday_ProducesWhenTheNextDayStarts()
        {
            // Construction runs before production, so a building finished today already produces today.
            var calendar = new GameCalendar(new IDayTickable[] { _phase, new ConstructionPhase(_registry) }, 60);
            _registry.Add(Building.CreateUnderConstruction(_lumberMill, new GridPosition(0, 0)));

            calendar.TryAdvanceDay();

            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(20));
        }

        [Test]
        public void OnDayAdvanced_ReadyBuilding_TellsItProduced()
        {
            Building building = Building.CreateReady(_lumberMill, new GridPosition(0, 0));
            _registry.Add(building);

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_produced, Is.EqualTo(new[] { building }));
        }

        [Test]
        public void OnDayAdvanced_BuildingUnderConstruction_IsNotTold()
        {
            _registry.Add(Building.CreateUnderConstruction(_lumberMill, new GridPosition(0, 0)));

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_produced, Is.Empty);
        }

        [Test]
        public void OnDayAdvanced_BuildingThatProducesNothing_IsNotTold()
        {
            var barracks = new FakeBuildingDefinition(new Footprint(3, 3), ResourceCost.Empty, isUnique: true);
            _registry.Add(Building.CreateReady(barracks, new GridPosition(0, 0)));

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_produced, Is.Empty);
        }

        [Test]
        public void OnDayAdvanced_SeveralBuildings_TellsEachOnceInVillageOrder()
        {
            Building first = Building.CreateReady(_lumberMill, new GridPosition(4, 0));
            Building second = Building.CreateReady(_lumberMill, new GridPosition(0, 0));
            _registry.Add(first);
            _registry.Add(second);

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_produced, Is.EqualTo(new[] { first, second }));
        }

        [Test]
        public void BuildingProduced_Listener_SeesTheResourcesAlreadyAdded()
        {
            _registry.Add(Building.CreateReady(_lumberMill, new GridPosition(0, 0)));
            int woodSeen = -1;
            _phase.BuildingProduced += _ => woodSeen = _wallet.Get(ResourceType.Wood);

            _phase.OnDayAdvanced(NextDay);

            Assert.That(woodSeen, Is.EqualTo(20));
        }

        [Test]
        public void GameCalendar_BuildingPlacedToday_IsToldWhenTheNextDayStarts()
        {
            var calendar = new GameCalendar(new IDayTickable[] { _phase, new ConstructionPhase(_registry) }, 60);
            Building building = Building.CreateUnderConstruction(_lumberMill, new GridPosition(0, 0));
            _registry.Add(building);

            calendar.TryAdvanceDay();

            Assert.That(_produced, Is.EqualTo(new[] { building }));
        }
    }
}
