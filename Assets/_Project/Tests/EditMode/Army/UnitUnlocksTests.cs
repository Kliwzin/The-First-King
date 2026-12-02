using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Army
{
    public sealed class UnitUnlocksTests
    {
        private FakeUnitDefinition _swordsman;
        private FakeUnitDefinition _lancer;
        private FakeUnitDefinition _archer;
        private FakeUnitDefinition _axeman;
        private UnitUnlocks _unlocks;
        private List<IUnitDefinition> _unlocked;

        [SetUp]
        public void SetUp()
        {
            _swordsman = new FakeUnitDefinition();
            _lancer = new FakeUnitDefinition();
            _archer = new FakeUnitDefinition();
            _axeman = new FakeUnitDefinition();

            // Doc 03: Espadachim, Lanceiro and Arqueiro from the start.
            _unlocks = new UnitUnlocks(new IUnitDefinition[] { _swordsman, _lancer, _archer });

            _unlocked = new List<IUnitDefinition>();
            _unlocks.UnitUnlocked += unit => _unlocked.Add(unit);
        }

        [Test]
        public void Constructor_NullList_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new UnitUnlocks(null));
        }

        [Test]
        public void Constructor_NullTroop_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => new UnitUnlocks(new IUnitDefinition[] { _swordsman, null }));
        }

        [Test]
        public void Constructor_RepeatedTroop_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => new UnitUnlocks(new IUnitDefinition[] { _swordsman, _swordsman }));
        }

        [Test]
        public void Constructor_StartingTroops_AreUnlockedInOrder()
        {
            Assert.That(_unlocks.Units, Is.EqualTo(new IUnitDefinition[] { _swordsman, _lancer, _archer }));
            Assert.That(_unlocks.IsUnlocked(_lancer), Is.True);
            Assert.That(_unlocks.IsUnlocked(_axeman), Is.False);
        }

        [Test]
        public void Constructor_NoStartingTroops_IsEmpty()
        {
            var unlocks = new UnitUnlocks(Array.Empty<IUnitDefinition>());

            Assert.That(unlocks.Units, Is.Empty);
        }

        [Test]
        public void IsUnlocked_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _unlocks.IsUnlocked(null));
        }

        [Test]
        public void Unlock_NewTroop_AddsItAtTheEndAndRaisesUnitUnlocked()
        {
            _unlocks.Unlock(_axeman);

            Assert.That(_unlocks.IsUnlocked(_axeman), Is.True);
            Assert.That(_unlocks.Units, Is.EqualTo(new IUnitDefinition[] { _swordsman, _lancer, _archer, _axeman }));
            Assert.That(_unlocked, Is.EqualTo(new IUnitDefinition[] { _axeman }));
        }

        [Test]
        public void Unlock_AlreadyUnlocked_ChangesNothingAndRaisesNothing()
        {
            _unlocks.Unlock(_lancer);

            Assert.That(_unlocks.Units, Is.EqualTo(new IUnitDefinition[] { _swordsman, _lancer, _archer }));
            Assert.That(_unlocked, Is.Empty);
        }

        [Test]
        public void Unlock_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _unlocks.Unlock(null));
        }

        [Test]
        public void Units_ReadBeforeUnlock_FollowsTheNewTroop()
        {
            IReadOnlyList<IUnitDefinition> units = _unlocks.Units;

            _unlocks.Unlock(_axeman);

            Assert.That(units, Has.Member(_axeman));
        }
    }
}
