using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Tests.EditMode.Buildings;

namespace TheFirstKing.Tests.EditMode.Village
{
    public sealed class ConstructionPhaseTests
    {
        private const int NextDay = 2;

        private BuildingRegistry _registry;
        private ConstructionPhase _phase;
        private FakeBuildingDefinition _definition;

        [SetUp]
        public void SetUp()
        {
            _registry = new BuildingRegistry();
            _phase = new ConstructionPhase(_registry);
            _definition = new FakeBuildingDefinition(new Footprint(2, 2), ResourceCost.Empty);
        }

        [Test]
        public void Constructor_NullRegistry_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new ConstructionPhase(null));
        }

        [Test]
        public void Phase_Always_IsConstruction()
        {
            Assert.That(_phase.Phase, Is.EqualTo(DayPhase.Construction));
        }

        [Test]
        public void OnDayAdvanced_BuildingUnderConstruction_BecomesReady()
        {
            Building building = Add(Building.CreateUnderConstruction(_definition, new GridPosition(0, 0)));

            _phase.OnDayAdvanced(NextDay);

            Assert.That(building.IsReady, Is.True);
            Assert.That(building.Level, Is.EqualTo(Building.FirstLevel));
        }

        [Test]
        public void OnDayAdvanced_BuildingUpgrading_RaisesLevelAndBecomesReady()
        {
            Building building = Add(Building.CreateReady(_definition, new GridPosition(0, 0)));
            building.StartUpgrade();

            _phase.OnDayAdvanced(NextDay);

            Assert.That(building.IsReady, Is.True);
            Assert.That(building.Level, Is.EqualTo(2));
        }

        [Test]
        public void OnDayAdvanced_ReadyBuilding_StaysUnchanged()
        {
            Building building = Add(Building.CreateReady(_definition, new GridPosition(0, 0)));
            int changes = 0;
            building.Changed += _ => changes++;

            _phase.OnDayAdvanced(NextDay);

            Assert.That(building.Level, Is.EqualTo(Building.FirstLevel));
            Assert.That(changes, Is.EqualTo(0));
        }

        [Test]
        public void OnDayAdvanced_BuildingAddedByAListenerDuringThePhase_StaysUnderConstruction()
        {
            Building first = Add(Building.CreateUnderConstruction(_definition, new GridPosition(0, 0)));
            Building addedLater = Building.CreateUnderConstruction(_definition, new GridPosition(2, 0));
            first.Changed += _ => _registry.Add(addedLater);

            _phase.OnDayAdvanced(NextDay);

            Assert.That(first.IsReady, Is.True);
            Assert.That(addedLater.IsReady, Is.False);
        }

        [Test]
        public void GameCalendar_WorkStartedOnDayOne_IsReadyOnDayTwo()
        {
            // The rule from the GDD: every construction work is ready on the next day.
            var calendar = new GameCalendar(new IDayTickable[] { _phase }, 60);
            Building building = Add(Building.CreateUnderConstruction(_definition, new GridPosition(0, 0)));

            calendar.TryAdvanceDay();

            Assert.That(calendar.CurrentDay, Is.EqualTo(2));
            Assert.That(building.IsReady, Is.True);
        }

        private Building Add(Building building)
        {
            _registry.Add(building);
            return building;
        }
    }
}
