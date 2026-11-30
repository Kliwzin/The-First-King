using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Army
{
    public sealed class ReserveTests
    {
        private Reserve _reserve;
        private FakeUnitDefinition _swordsman;
        private FakeUnitDefinition _archer;
        private List<(IUnitDefinition Unit, int NewCount)> _changes;

        [SetUp]
        public void SetUp()
        {
            _reserve = new Reserve();
            _swordsman = new FakeUnitDefinition(ResourceCost.Empty);
            _archer = new FakeUnitDefinition(ResourceCost.Empty);

            _changes = new List<(IUnitDefinition Unit, int NewCount)>();
            _reserve.CountChanged += (unit, newCount) => _changes.Add((unit, newCount));
        }

        [Test]
        public void GetCount_KindNeverAdded_ReturnsZero()
        {
            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(0));
        }

        [Test]
        public void Add_PositiveCount_IncreasesCountAndRaisesEvent()
        {
            // Starting army from doc 03: 4 Espadachins.
            _reserve.Add(_swordsman, 4);

            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(4));
            Assert.That(_changes, Is.EqualTo(new[] { ((IUnitDefinition)_swordsman, 4) }));
        }

        [Test]
        public void Add_SameKindTwice_AddsUp()
        {
            _reserve.Add(_swordsman, 4);

            _reserve.Add(_swordsman, 2);

            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(6));
            Assert.That(_changes[1], Is.EqualTo(((IUnitDefinition)_swordsman, 6)));
        }

        [Test]
        public void Add_DifferentKinds_KeepsSeparateCounts()
        {
            _reserve.Add(_swordsman, 4);
            _reserve.Add(_archer, 2);

            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(4));
            Assert.That(_reserve.GetCount(_archer), Is.EqualTo(2));
        }

        [Test]
        public void Add_Zero_DoesNotRaiseEvent()
        {
            _reserve.Add(_swordsman, 0);

            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void Add_NegativeCount_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _reserve.Add(_swordsman, -1));
        }

        [Test]
        public void Add_NullUnit_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _reserve.Add(null, 1));
        }

        [Test]
        public void GetCount_NullUnit_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _reserve.GetCount(null));
        }

        [Test]
        public void TryRemove_EnoughTroops_DecreasesCountAndRaisesEvent()
        {
            _reserve.Add(_swordsman, 4);

            bool removed = _reserve.TryRemove(_swordsman, 1);

            Assert.That(removed, Is.True);
            Assert.That(_reserve.GetCount(_swordsman), Is.EqualTo(3));
            Assert.That(_changes[1], Is.EqualTo(((IUnitDefinition)_swordsman, 3)));
        }

        [Test]
        public void TryRemove_AllTroops_LeavesZero()
        {
            _reserve.Add(_archer, 2);

            bool removed = _reserve.TryRemove(_archer, 2);

            Assert.That(removed, Is.True);
            Assert.That(_reserve.GetCount(_archer), Is.EqualTo(0));
        }

        [Test]
        public void TryRemove_MoreThanAvailable_ReturnsFalseAndKeepsCount()
        {
            _reserve.Add(_archer, 2);

            bool removed = _reserve.TryRemove(_archer, 3);

            Assert.That(removed, Is.False);
            Assert.That(_reserve.GetCount(_archer), Is.EqualTo(2));
            Assert.That(_changes.Count, Is.EqualTo(1));
        }

        [Test]
        public void TryRemove_KindNeverAdded_ReturnsFalse()
        {
            Assert.That(_reserve.TryRemove(_swordsman, 1), Is.False);
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void TryRemove_Zero_ReturnsTrueWithoutEvent()
        {
            Assert.That(_reserve.TryRemove(_swordsman, 0), Is.True);
            Assert.That(_changes, Is.Empty);
        }

        [Test]
        public void TryRemove_OtherKind_IsNotAffected()
        {
            _reserve.Add(_swordsman, 4);
            _reserve.Add(_archer, 2);

            _reserve.TryRemove(_swordsman, 1);

            Assert.That(_reserve.GetCount(_archer), Is.EqualTo(2));
        }

        [Test]
        public void TryRemove_NegativeCount_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _reserve.TryRemove(_swordsman, -1));
        }

        [Test]
        public void TryRemove_NullUnit_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _reserve.TryRemove(null, 1));
        }
    }
}
