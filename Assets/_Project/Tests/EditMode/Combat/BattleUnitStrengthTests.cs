using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat
{
    public sealed class BattleUnitStrengthTests
    {
        private UnitBehaviours _behaviours;

        [SetUp]
        public void SetUp()
        {
            _behaviours = new UnitBehaviours(new NearestTargetSelector(), new FakeMovementBehaviour(), new FakeAttackBehaviour());
        }

        [Test]
        public void Constructor_NoStrength_UsesTheDefinitionStats()
        {
            var unit = new BattleUnit(TestBattle.Infantryman(), BattleSide.Defender, new GridPosition(9, 0), _behaviours);

            Assert.That(unit.StrengthPercent, Is.EqualTo(100));
            Assert.That(unit.MaxHealth, Is.EqualTo(80));
            Assert.That(unit.Damage, Is.EqualTo(9));
        }

        // Infante (doc 03): 80 health, 9 damage. Rounded to the nearest, a half up (9,9 → 10; 13,5 → 14).
        [TestCase(100, 80, 9)]
        [TestCase(110, 88, 10)]
        [TestCase(120, 96, 11)]
        [TestCase(150, 120, 14)]
        public void Constructor_Strength_ScalesHealthAndDamageWithFullHealth(int strengthPercent, int expectedHealth, int expectedDamage)
        {
            BattleUnit unit = Create(TestBattle.Infantryman(), strengthPercent);

            Assert.That(unit.StrengthPercent, Is.EqualTo(strengthPercent));
            Assert.That(unit.MaxHealth, Is.EqualTo(expectedHealth));
            Assert.That(unit.Health, Is.EqualTo(expectedHealth));
            Assert.That(unit.Damage, Is.EqualTo(expectedDamage));
        }

        [Test]
        public void Constructor_Strength_KeepsTheOtherStats()
        {
            FakeUnitDefinition archer = TestBattle.Archer();

            BattleUnit unit = Create(archer, 150);

            Assert.That(unit.AttackRange, Is.EqualTo(archer.AttackRange));
            Assert.That(unit.MoveTicks, Is.EqualTo(archer.MoveTicks));
            Assert.That(unit.AttackTicks, Is.EqualTo(archer.AttackTicks));
            Assert.That(unit.Class, Is.EqualTo(archer.Class));
            Assert.That(unit.DamageModifiers, Is.EqualTo(archer.DamageModifiers));
        }

        [Test]
        public void Constructor_Strength_NeverChangesTheDefinition()
        {
            FakeUnitDefinition infantryman = TestBattle.Infantryman();

            BattleUnit unit = Create(infantryman, 150);

            Assert.That(unit.Definition, Is.SameAs(infantryman));
            Assert.That(infantryman.MaxHealth, Is.EqualTo(80));
            Assert.That(infantryman.Damage, Is.EqualTo(9));
        }

        [Test]
        public void Constructor_ZeroDamageTroop_StaysAtZero()
        {
            FakeUnitDefinition harmless = new FakeUnitDefinition().WithCombatStats(damage: 0);

            Assert.That(Create(harmless, 150).Damage, Is.EqualTo(0));
        }

        [TestCase(99)]
        [TestCase(0)]
        [TestCase(-10)]
        public void Constructor_StrengthBelowHundred_ThrowsArgumentOutOfRange(int strengthPercent)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Create(TestBattle.Infantryman(), strengthPercent));
        }

        [Test]
        public void ReceiveDamage_StrengthenedUnit_UsesTheScaledHealth()
        {
            BattleUnit unit = Create(TestBattle.Infantryman(), 150);

            unit.ReceiveDamage(100);

            Assert.That(unit.Health, Is.EqualTo(20));
            Assert.That(unit.IsAlive, Is.True);
        }

        private BattleUnit Create(IUnitDefinition definition, int strengthPercent)
        {
            return new BattleUnit(definition, BattleSide.Defender, new GridPosition(9, 0), _behaviours, strengthPercent);
        }
    }
}
