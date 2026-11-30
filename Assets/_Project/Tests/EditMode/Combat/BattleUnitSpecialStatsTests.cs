using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat
{
    /// <summary>
    /// The stats of Combat II on <see cref="BattleUnit"/>: minimum range, area, stationary, charge and counters.
    /// </summary>
    public sealed class BattleUnitSpecialStatsTests
    {
        private UnitBehaviours _behaviours;

        [SetUp]
        public void SetUp()
        {
            _behaviours = new UnitBehaviours(new NearestTargetSelector(), new FakeMovementBehaviour(), new FakeAttackBehaviour());
        }

        [Test]
        public void Constructor_PlainTroop_HasNoMinimumNoAreaNoChargeAndNoCounters()
        {
            var unit = new BattleUnit(new FakeUnitDefinition(), BattleSide.Attacker, new GridPosition(0, 0), _behaviours);

            Assert.That(unit.MinAttackRange, Is.EqualTo(1));
            Assert.That(unit.AreaRadius, Is.EqualTo(0));
            Assert.That(unit.IsStationary, Is.False);
            Assert.That(unit.ChargeDamagePercent, Is.EqualTo(DamageModifier.NeutralPercent));
            Assert.That(unit.DamageModifiers, Is.Empty);
            Assert.That(unit.HasAttacked, Is.False);
        }

        [Test]
        public void Constructor_Mangonel_CopiesMinimumRangeAreaAndStationary()
        {
            var unit = new BattleUnit(TestBattle.Mangonel(), BattleSide.Attacker, new GridPosition(0, 0), _behaviours);

            Assert.That(unit.MinAttackRange, Is.EqualTo(2));
            Assert.That(unit.AreaRadius, Is.EqualTo(1));
            Assert.That(unit.IsStationary, Is.True);
        }

        [Test]
        public void Constructor_Knight_CopiesChargeAndCounters()
        {
            var unit = new BattleUnit(TestBattle.Knight(), BattleSide.Attacker, new GridPosition(0, 0), _behaviours);

            Assert.That(unit.ChargeDamagePercent, Is.EqualTo(200));
            Assert.That(unit.DamageModifiers, Is.EqualTo(new[] { new DamageModifier(UnitClass.Ranged, 150) }));
        }

        [Test]
        public void Constructor_DefinitionListChangedLater_KeepsTheCopiedCounters()
        {
            var modifiers = new[] { new DamageModifier(UnitClass.Cavalry, 200) };
            FakeUnitDefinition definition = new FakeUnitDefinition().WithDamageModifiers(modifiers);
            var unit = new BattleUnit(definition, BattleSide.Attacker, new GridPosition(0, 0), _behaviours);

            modifiers[0] = new DamageModifier(UnitClass.Ranged, 300);

            Assert.That(unit.DamageModifiers[0], Is.EqualTo(new DamageModifier(UnitClass.Cavalry, 200)));
        }

        [Test]
        public void Constructor_MinimumRangeAboveRange_ThrowsArgument()
        {
            FakeUnitDefinition definition = new FakeUnitDefinition().WithCombatStats(attackRange: 3).WithMinAttackRange(4);

            Assert.Throws<ArgumentException>(() => new BattleUnit(definition, BattleSide.Attacker, new GridPosition(0, 0), _behaviours));
        }

        [Test]
        public void Constructor_MinimumRangeBelowOne_ThrowsArgument()
        {
            FakeUnitDefinition definition = new FakeUnitDefinition().WithMinAttackRange(0);

            Assert.Throws<ArgumentException>(() => new BattleUnit(definition, BattleSide.Attacker, new GridPosition(0, 0), _behaviours));
        }

        [Test]
        public void Constructor_NegativeAreaRadius_ThrowsArgument()
        {
            FakeUnitDefinition definition = new FakeUnitDefinition().WithAreaRadius(-1);

            Assert.Throws<ArgumentException>(() => new BattleUnit(definition, BattleSide.Attacker, new GridPosition(0, 0), _behaviours));
        }

        [Test]
        public void Constructor_ChargeBelowHundredPercent_ThrowsArgument()
        {
            FakeUnitDefinition definition = new FakeUnitDefinition().WithChargeDamagePercent(99);

            Assert.Throws<ArgumentException>(() => new BattleUnit(definition, BattleSide.Attacker, new GridPosition(0, 0), _behaviours));
        }

        [Test]
        public void Constructor_TwoCountersAgainstTheSameClass_ThrowsArgument()
        {
            FakeUnitDefinition definition = new FakeUnitDefinition()
                .WithDamageModifiers(new DamageModifier(UnitClass.Cavalry, 200), new DamageModifier(UnitClass.Cavalry, 150));

            Assert.Throws<ArgumentException>(() => new BattleUnit(definition, BattleSide.Attacker, new GridPosition(0, 0), _behaviours));
        }

        [Test]
        public void Constructor_NullCounterList_ThrowsArgument()
        {
            FakeUnitDefinition definition = new FakeUnitDefinition().WithDamageModifiers(null);

            Assert.Throws<ArgumentException>(() => new BattleUnit(definition, BattleSide.Attacker, new GridPosition(0, 0), _behaviours));
        }

        // Manganela at (2, 2): range 6, minimum 2.
        [TestCase(3, 2, false)]
        [TestCase(3, 3, false)]
        [TestCase(4, 2, true)]
        [TestCase(4, 4, true)]
        [TestCase(8, 2, true)]
        [TestCase(9, 2, false)]
        public void IsInAttackRange_MinimumRange_SkipsTargetsTooClose(int targetX, int targetY, bool expected)
        {
            BattleUnit mangonel = TestBattle.Unit(BattleSide.Attacker, 2, 2, TestBattle.Mangonel());
            BattleUnit target = TestBattle.Unit(BattleSide.Defender, targetX, targetY);

            Assert.That(mangonel.IsInAttackRange(target), Is.EqualTo(expected));
        }

        [Test]
        public void HasAttacked_AfterTheFirstAttackOfTheBattle_IsTrue()
        {
            BattleUnit swordsman = TestBattle.StandingUnit(BattleSide.Attacker, 1, 0, TestBattle.Swordsman());
            BattleUnit infantryman = TestBattle.StandingUnit(BattleSide.Defender, 2, 0, TestBattle.Infantryman());
            var simulation = new BattleSimulation(new FakeBattleSettings(), new[] { swordsman, infantryman });

            simulation.Tick();

            Assert.That(swordsman.HasAttacked, Is.True);
        }
    }
}
