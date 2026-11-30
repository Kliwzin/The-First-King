using System;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Tests.EditMode.Buildings;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Army
{
    public sealed class TrainingPhaseTests
    {
        private const int NextDay = 2;

        private BuildingRegistry _registry;
        private TrainingQueue _queue;
        private Reserve _reserve;
        private TrainingPhase _phase;
        private FakeBuildingDefinition _barracks;
        private FakeUnitDefinition _swordsman;
        private FakeUnitDefinition _archer;

        [SetUp]
        public void SetUp()
        {
            _registry = new BuildingRegistry();
            _queue = new TrainingQueue();
            _reserve = new Reserve();
            _phase = new TrainingPhase(_registry, _queue, _reserve);

            // Barracks capacity from doc 03: 3 / 5 / 8 troops per day.
            _barracks = new FakeBuildingDefinition(new Footprint(3, 3), ResourceCost.Empty, isUnique: true)
                .WithDailyTrainingCapacity(1, 3)
                .WithDailyTrainingCapacity(2, 5)
                .WithDailyTrainingCapacity(3, 8);

            _swordsman = new FakeUnitDefinition(ResourceCost.Empty);
            _archer = new FakeUnitDefinition(ResourceCost.Empty);
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new TrainingPhase(null, _queue, _reserve));
            Assert.Throws<ArgumentNullException>(() => new TrainingPhase(_registry, null, _reserve));
            Assert.Throws<ArgumentNullException>(() => new TrainingPhase(_registry, _queue, null));
        }

        [Test]
        public void Phase_Always_IsTraining()
        {
            Assert.That(_phase.Phase, Is.EqualTo(DayPhase.Training));
        }

        [Test]
        public void OnDayAdvanced_QueueLongerThanCapacity_TrainsOnlyTheCapacity()
        {
            _registry.Add(Building.CreateReady(_barracks, new GridPosition(0, 0)));
            Enqueue(_swordsman, 5);

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(3));
            Assert.That(_queue.Pending.Count, Is.EqualTo(2));
        }

        [Test]
        public void OnDayAdvanced_MixedQueue_SendsEachKindToTheReserveInOrder()
        {
            _registry.Add(Building.CreateReady(_barracks, new GridPosition(0, 0)));
            _queue.Enqueue(_swordsman);
            _queue.Enqueue(_archer);
            _queue.Enqueue(_swordsman);
            _queue.Enqueue(_archer);

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(2));
            Assert.That(_reserve.GetCount(_archer), Is.EqualTo(1));
            Assert.That(_queue.Pending, Is.EqualTo(new[] { _archer }));
        }

        [Test]
        public void OnDayAdvanced_BarracksAtLevelThree_UsesTheLevelThreeCapacity()
        {
            Building barracks = Building.CreateReady(_barracks, new GridPosition(0, 0));
            barracks.StartUpgrade();
            barracks.CompleteWork();
            barracks.StartUpgrade();
            barracks.CompleteWork();
            _registry.Add(barracks);
            Enqueue(_swordsman, 10);

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(8));
        }

        [Test]
        public void OnDayAdvanced_NoBuildingThatTrains_TrainsNothing()
        {
            var farm = new FakeBuildingDefinition(new Footprint(2, 2), ResourceCost.Empty);
            _registry.Add(Building.CreateReady(farm, new GridPosition(0, 0)));
            Enqueue(_swordsman, 2);

            _phase.OnDayAdvanced(NextDay);

            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(0));
            Assert.That(_queue.Pending.Count, Is.EqualTo(2));
        }

        [Test]
        public void OnDayAdvanced_EmptyQueue_LeavesReserveUnchanged()
        {
            _registry.Add(Building.CreateReady(_barracks, new GridPosition(0, 0)));
            int changes = 0;
            _reserve.CountChanged += (_, _) => changes++;

            _phase.OnDayAdvanced(NextDay);

            Assert.That(changes, Is.EqualTo(0));
        }

        [Test]
        public void GameCalendar_BarracksUpgradeFinishedToday_TrainsWithTheNewCapacityToday()
        {
            // Construction runs before training, so the upgraded barracks already uses level 2 today.
            Building barracks = Building.CreateReady(_barracks, new GridPosition(0, 0));
            _registry.Add(barracks);
            barracks.StartUpgrade();
            Enqueue(_swordsman, 10);
            var calendar = new GameCalendar(new IDayTickable[] { _phase, new ConstructionPhase(_registry) }, 60);

            calendar.TryAdvanceDay();

            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(5));
        }

        private void Enqueue(FakeUnitDefinition unit, int count)
        {
            for (int i = 0; i < count; i++)
            {
                _queue.Enqueue(unit);
            }
        }
    }
}
