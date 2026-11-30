using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat
{
    public sealed class BattleUnitTests
    {
        private UnitBehaviours _behaviours;

        [SetUp]
        public void SetUp()
        {
            _behaviours = new UnitBehaviours(new NearestTargetSelector(), new FakeMovementBehaviour(), new FakeAttackBehaviour());
        }

        [Test]
        public void Constructor_ValidDefinition_CopiesStatsWithFullHealth()
        {
            FakeUnitDefinition swordsman = TestBattle.Swordsman();

            var unit = new BattleUnit(swordsman, BattleSide.Attacker, new GridPosition(1, 2), _behaviours);

            Assert.That(unit.Definition, Is.SameAs(swordsman));
            Assert.That(unit.Side, Is.EqualTo(BattleSide.Attacker));
            Assert.That(unit.Position, Is.EqualTo(new GridPosition(1, 2)));
            Assert.That(unit.Behaviours, Is.SameAs(_behaviours));
            Assert.That(unit.Class, Is.EqualTo(UnitClass.HeavyInfantry));
            Assert.That(unit.MaxHealth, Is.EqualTo(120));
            Assert.That(unit.Health, Is.EqualTo(120));
            Assert.That(unit.Damage, Is.EqualTo(12));
            Assert.That(unit.AttackRange, Is.EqualTo(1));
            Assert.That(unit.MoveTicks, Is.EqualTo(2));
            Assert.That(unit.AttackTicks, Is.EqualTo(2));
            Assert.That(unit.IsAlive, Is.True);
        }

        [TestCase(0, 10, 1, 1, 1)]
        [TestCase(100, -1, 1, 1, 1)]
        [TestCase(100, 10, 0, 1, 1)]
        [TestCase(100, 10, 1, 0, 1)]
        [TestCase(100, 10, 1, 1, 0)]
        public void Constructor_StatOutOfRange_ThrowsArgument(int maxHealth, int damage, int attackRange, int moveTicks, int attackTicks)
        {
            FakeUnitDefinition definition = new FakeUnitDefinition()
                .WithCombatStats(maxHealth: maxHealth, damage: damage, attackRange: attackRange, moveTicks: moveTicks, attackTicks: attackTicks);

            Assert.Throws<ArgumentException>(() => new BattleUnit(definition, BattleSide.Attacker, new GridPosition(0, 0), _behaviours));
        }

        [Test]
        public void Constructor_NullDefinition_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleUnit(null, BattleSide.Attacker, new GridPosition(0, 0), _behaviours));
        }

        [Test]
        public void Constructor_NullBehaviours_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleUnit(new FakeUnitDefinition(), BattleSide.Attacker, new GridPosition(0, 0), null));
        }

        [Test]
        public void ReceiveDamage_LessThanHealth_LowersHealth()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Defender, 0, 0, TestBattle.Infantryman());

            unit.ReceiveDamage(12);

            Assert.That(unit.Health, Is.EqualTo(68));
            Assert.That(unit.IsAlive, Is.True);
        }

        [Test]
        public void ReceiveDamage_MoreThanHealth_StopsAtZeroAndDies()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Defender, 0, 0, TestBattle.Infantryman());

            unit.ReceiveDamage(500);

            Assert.That(unit.Health, Is.EqualTo(0));
            Assert.That(unit.IsAlive, Is.False);
        }

        [Test]
        public void ReceiveDamage_Zero_KeepsHealth()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Defender, 0, 0, TestBattle.Infantryman());

            unit.ReceiveDamage(0);

            Assert.That(unit.Health, Is.EqualTo(80));
        }

        [Test]
        public void ReceiveDamage_Negative_ThrowsArgumentOutOfRange()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Defender, 0, 0);

            Assert.Throws<ArgumentOutOfRangeException>(() => unit.ReceiveDamage(-1));
        }

        [Test]
        public void ReceiveDamage_DeadUnit_ThrowsInvalidOperation()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Defender, 0, 0);
            unit.ReceiveDamage(unit.MaxHealth);

            Assert.Throws<InvalidOperationException>(() => unit.ReceiveDamage(1));
        }

        [TestCase(1, 3, 1, true)]
        [TestCase(1, 1, 1, true)]
        [TestCase(4, 2, 1, false)]
        [TestCase(6, 2, 4, true)]
        [TestCase(6, 6, 4, true)]
        [TestCase(7, 2, 4, false)]
        public void IsInAttackRange_TargetAtDistance_UsesChebyshevDistance(int targetX, int targetY, int attackRange, bool expected)
        {
            FakeUnitDefinition definition = new FakeUnitDefinition().WithCombatStats(attackRange: attackRange);
            BattleUnit unit = TestBattle.Unit(BattleSide.Attacker, 2, 2, definition);
            BattleUnit target = TestBattle.Unit(BattleSide.Defender, targetX, targetY);

            Assert.That(unit.IsInAttackRange(target), Is.EqualTo(expected));
        }

        [Test]
        public void IsInAttackRange_NullTarget_ThrowsArgumentNull()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Attacker, 2, 2);

            Assert.Throws<ArgumentNullException>(() => unit.IsInAttackRange(null));
        }
    }
}
