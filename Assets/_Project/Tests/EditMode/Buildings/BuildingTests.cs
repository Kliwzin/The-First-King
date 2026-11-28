using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Tests.EditMode.Buildings
{
    public sealed class BuildingTests
    {
        [Test]
        public void Constructor_NullDefinition_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new Building(null, new GridPosition(0, 0)));
        }

        [Test]
        public void Constructor_ValidArguments_StartsAtFirstLevel()
        {
            FakeBuildingDefinition definition = CreateDefinition(maxLevel: 3);
            var origin = new GridPosition(4, 2);

            var building = new Building(definition, origin);

            Assert.That(building.Definition, Is.SameAs(definition));
            Assert.That(building.Origin, Is.EqualTo(origin));
            Assert.That(building.Level, Is.EqualTo(Building.FirstLevel));
            Assert.That(building.IsMaxLevel, Is.False);
        }

        [Test]
        public void IncreaseLevel_BelowMaxLevel_RaisesLevelByOne()
        {
            var building = new Building(CreateDefinition(maxLevel: 3), new GridPosition(0, 0));

            building.IncreaseLevel();

            Assert.That(building.Level, Is.EqualTo(2));
        }

        [Test]
        public void IncreaseLevel_ReachingMaxLevel_MarksBuildingAsMaxLevel()
        {
            var building = new Building(CreateDefinition(maxLevel: 3), new GridPosition(0, 0));

            building.IncreaseLevel();
            building.IncreaseLevel();

            Assert.That(building.Level, Is.EqualTo(3));
            Assert.That(building.IsMaxLevel, Is.True);
        }

        [Test]
        public void IncreaseLevel_AtMaxLevel_ThrowsInvalidOperationAndKeepsLevel()
        {
            var building = new Building(CreateDefinition(maxLevel: 2), new GridPosition(0, 0));
            building.IncreaseLevel();

            Assert.Throws<InvalidOperationException>(() => building.IncreaseLevel());
            Assert.That(building.Level, Is.EqualTo(2));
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
