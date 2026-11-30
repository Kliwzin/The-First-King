using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Tests.EditMode.Buildings;

namespace TheFirstKing.Tests.EditMode.Village
{
    public sealed class BuildingRegistryTests
    {
        private BuildingRegistry _registry;
        private FakeBuildingDefinition _farm;
        private FakeBuildingDefinition _mine;

        [SetUp]
        public void SetUp()
        {
            _registry = new BuildingRegistry();
            _farm = new FakeBuildingDefinition(new Footprint(2, 2), ResourceCost.Empty);
            _mine = new FakeBuildingDefinition(new Footprint(2, 2), ResourceCost.Empty);
        }

        [Test]
        public void Buildings_NewRegistry_IsEmpty()
        {
            Assert.That(_registry.Buildings, Is.Empty);
        }

        [Test]
        public void Add_NewBuilding_ListsItAndRaisesBuildingAdded()
        {
            Building farm = Building.CreateReady(_farm, new GridPosition(0, 0));
            var added = new List<Building>();
            _registry.BuildingAdded += added.Add;

            _registry.Add(farm);

            Assert.That(_registry.Buildings, Is.EqualTo(new[] { farm }));
            Assert.That(_registry.Contains(farm), Is.True);
            Assert.That(added, Is.EqualTo(new[] { farm }));
        }

        [Test]
        public void Add_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _registry.Add(null));
        }

        [Test]
        public void Add_SameBuildingTwice_ThrowsInvalidOperationAndKeepsOneEntry()
        {
            Building farm = Building.CreateReady(_farm, new GridPosition(0, 0));
            _registry.Add(farm);

            Assert.Throws<InvalidOperationException>(() => _registry.Add(farm));
            Assert.That(_registry.Buildings.Count, Is.EqualTo(1));
        }

        [Test]
        public void Contains_BuildingNotAdded_ReturnsFalse()
        {
            Assert.That(_registry.Contains(Building.CreateReady(_farm, new GridPosition(0, 0))), Is.False);
        }

        [Test]
        public void CountCopies_MixedKinds_CountsOnlyTheSameDefinition()
        {
            _registry.Add(Building.CreateReady(_farm, new GridPosition(0, 0)));
            _registry.Add(Building.CreateUnderConstruction(_farm, new GridPosition(2, 0)));
            _registry.Add(Building.CreateReady(_mine, new GridPosition(4, 0)));

            Assert.That(_registry.CountCopies(_farm), Is.EqualTo(2));
            Assert.That(_registry.CountCopies(_mine), Is.EqualTo(1));
        }

        [Test]
        public void CountCopies_KindNeverBuilt_ReturnsZero()
        {
            Assert.That(_registry.CountCopies(_farm), Is.EqualTo(0));
        }

        [Test]
        public void CountCopies_NullDefinition_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _registry.CountCopies(null));
        }
    

        [Test]
        public void TryGetAt_CellOfABuilding_ReturnsThatBuilding()
        {
            Building farm = Building.CreateReady(_farm, new GridPosition(0, 0));
            Building mine = Building.CreateReady(_mine, new GridPosition(4, 2));
            _registry.Add(farm);
            _registry.Add(mine);

            bool found = _registry.TryGetAt(new GridPosition(5, 3), out Building building);

            Assert.That(found, Is.True);
            Assert.That(building, Is.SameAs(mine));
        }

        [Test]
        public void TryGetAt_FreeCell_ReturnsFalseAndNull()
        {
            _registry.Add(Building.CreateReady(_farm, new GridPosition(0, 0)));

            bool found = _registry.TryGetAt(new GridPosition(2, 0), out Building building);

            Assert.That(found, Is.False);
            Assert.That(building, Is.Null);
        }

        [Test]
        public void TryGetAt_BuildingUnderConstruction_FindsIt()
        {
            Building farm = Building.CreateUnderConstruction(_farm, new GridPosition(1, 1));
            _registry.Add(farm);

            Assert.That(_registry.TryGetAt(new GridPosition(1, 1), out Building building), Is.True);
            Assert.That(building, Is.SameAs(farm));
        }
    }
}
