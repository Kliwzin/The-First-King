using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Army
{
    public sealed class TrainingQueueTests
    {
        private TrainingQueue _queue;
        private FakeUnitDefinition _swordsman;
        private FakeUnitDefinition _archer;
        private int _changes;

        [SetUp]
        public void SetUp()
        {
            _queue = new TrainingQueue();
            _swordsman = new FakeUnitDefinition(ResourceCost.Empty);
            _archer = new FakeUnitDefinition(ResourceCost.Empty);

            _changes = 0;
            _queue.Changed += () => _changes++;
        }

        [Test]
        public void Pending_NewQueue_IsEmpty()
        {
            Assert.That(_queue.Pending, Is.Empty);
        }

        [Test]
        public void Enqueue_Unit_AddsItToTheEndAndRaisesChanged()
        {
            _queue.Enqueue(_swordsman);
            _queue.Enqueue(_archer);

            Assert.That(_queue.Pending, Is.EqualTo(new IUnitDefinition[] { _swordsman, _archer }));
            Assert.That(_changes, Is.EqualTo(2));
        }

        [Test]
        public void Enqueue_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _queue.Enqueue(null));
        }

        [Test]
        public void DequeueUpTo_FewerThanQueued_TakesTheOldestInOrder()
        {
            _queue.Enqueue(_swordsman);
            _queue.Enqueue(_archer);
            _queue.Enqueue(_swordsman);

            IReadOnlyList<IUnitDefinition> taken = _queue.DequeueUpTo(2);

            Assert.That(taken, Is.EqualTo(new IUnitDefinition[] { _swordsman, _archer }));
            Assert.That(_queue.Pending, Is.EqualTo(new IUnitDefinition[] { _swordsman }));
        }

        [Test]
        public void DequeueUpTo_MoreThanQueued_TakesEverything()
        {
            _queue.Enqueue(_swordsman);
            _queue.Enqueue(_archer);

            IReadOnlyList<IUnitDefinition> taken = _queue.DequeueUpTo(5);

            Assert.That(taken.Count, Is.EqualTo(2));
            Assert.That(_queue.Pending, Is.Empty);
        }

        [Test]
        public void DequeueUpTo_SomethingTaken_RaisesChangedOnce()
        {
            _queue.Enqueue(_swordsman);
            _queue.Enqueue(_archer);
            _changes = 0;

            _queue.DequeueUpTo(2);

            Assert.That(_changes, Is.EqualTo(1));
        }

        [Test]
        public void DequeueUpTo_EmptyQueue_ReturnsEmptyAndDoesNotRaiseChanged()
        {
            IReadOnlyList<IUnitDefinition> taken = _queue.DequeueUpTo(3);

            Assert.That(taken, Is.Empty);
            Assert.That(_changes, Is.EqualTo(0));
        }

        [Test]
        public void DequeueUpTo_Zero_TakesNothing()
        {
            _queue.Enqueue(_swordsman);
            _changes = 0;

            IReadOnlyList<IUnitDefinition> taken = _queue.DequeueUpTo(0);

            Assert.That(taken, Is.Empty);
            Assert.That(_queue.Pending.Count, Is.EqualTo(1));
            Assert.That(_changes, Is.EqualTo(0));
        }

        [Test]
        public void DequeueUpTo_Negative_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _queue.DequeueUpTo(-1));
        }
    }
}
