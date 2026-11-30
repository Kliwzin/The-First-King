using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat.Behaviours
{
    public sealed class CounterDamageCalculatorTests
    {
        private CounterDamageCalculator _calculator;

        [SetUp]
        public void SetUp()
        {
            _calculator = new CounterDamageCalculator();
        }

        [Test]
        public void Calculate_NoCounterAgainstTargetClass_ReturnsBaseDamage()
        {
            BattleUnit swordsman = Unit(BattleSide.Attacker, TestBattle.Swordsman());
            BattleUnit archer = Unit(BattleSide.Defender, TestBattle.Archer());

            Assert.That(_calculator.Calculate(swordsman, archer), Is.EqualTo(12));
        }

        [Test]
        public void Calculate_SwordsmanAgainstLightInfantry_DealsOneAndAQuarter()
        {
            BattleUnit swordsman = Unit(BattleSide.Attacker, TestBattle.Swordsman());
            BattleUnit infantryman = Unit(BattleSide.Defender, TestBattle.Infantryman());

            Assert.That(_calculator.Calculate(swordsman, infantryman), Is.EqualTo(15));
        }

        [Test]
        public void Calculate_LancerAgainstCavalry_DealsDouble()
        {
            BattleUnit lancer = Unit(BattleSide.Attacker, TestBattle.Lancer());
            BattleUnit knight = Unit(BattleSide.Defender, TestBattle.Knight());

            Assert.That(_calculator.Calculate(lancer, knight), Is.EqualTo(20));
        }

        [Test]
        public void Calculate_CounterIsByClass_AppliesToEveryTroopOfThatClass()
        {
            // Infante and Lanceiro are different troops, both light infantry.
            BattleUnit swordsman = Unit(BattleSide.Attacker, TestBattle.Swordsman());
            BattleUnit infantryman = Unit(BattleSide.Defender, TestBattle.Infantryman());
            BattleUnit lancer = Unit(BattleSide.Defender, TestBattle.Lancer());

            Assert.That(_calculator.Calculate(swordsman, infantryman), Is.EqualTo(15));
            Assert.That(_calculator.Calculate(swordsman, lancer), Is.EqualTo(15));
        }

        [TestCase(UnitClass.HeavyInfantry, 24)]
        [TestCase(UnitClass.Cavalry, 24)]
        [TestCase(UnitClass.LightInfantry, 16)]
        public void Calculate_SeveralCounters_UsesTheOneOfTheTargetClass(UnitClass targetClass, int expectedDamage)
        {
            BattleUnit crossbowman = Unit(BattleSide.Attacker, TestBattle.Crossbowman());
            BattleUnit target = Unit(BattleSide.Defender, new FakeUnitDefinition().WithCombatStats(targetClass));

            Assert.That(_calculator.Calculate(crossbowman, target), Is.EqualTo(expectedDamage));
        }

        [Test]
        public void Calculate_HalfPoint_RoundsUp()
        {
            // 9 × 150% = 13,5.
            FakeUnitDefinition attacker = new FakeUnitDefinition()
                .WithCombatStats(damage: 9)
                .WithDamageModifiers(new DamageModifier(UnitClass.LightInfantry, 150));

            int damage = _calculator.Calculate(Unit(BattleSide.Attacker, attacker), Unit(BattleSide.Defender, TestBattle.Infantryman()));

            Assert.That(damage, Is.EqualTo(14));
        }

        [Test]
        public void Calculate_BelowHalfPoint_RoundsDown()
        {
            // 13 × 110% = 14,3.
            FakeUnitDefinition attacker = new FakeUnitDefinition()
                .WithCombatStats(damage: 13)
                .WithDamageModifiers(new DamageModifier(UnitClass.LightInfantry, 110));

            int damage = _calculator.Calculate(Unit(BattleSide.Attacker, attacker), Unit(BattleSide.Defender, TestBattle.Infantryman()));

            Assert.That(damage, Is.EqualTo(14));
        }

        [Test]
        public void Calculate_CounterOfTheTarget_DoesNotChangeTheAttackersDamage()
        {
            // The Lanceiro's ×2 is against cavalry when it attacks, not when it is attacked.
            BattleUnit knight = Unit(BattleSide.Attacker, TestBattle.Knight());
            BattleUnit lancer = Unit(BattleSide.Defender, TestBattle.Lancer());

            Assert.That(_calculator.Calculate(knight, lancer), Is.EqualTo(16));
        }

        [Test]
        public void Calculate_NullAttacker_ThrowsArgumentNull()
        {
            BattleUnit target = Unit(BattleSide.Defender, TestBattle.Infantryman());

            Assert.Throws<ArgumentNullException>(() => _calculator.Calculate(null, target));
        }

        [Test]
        public void Calculate_NullTarget_ThrowsArgumentNull()
        {
            BattleUnit attacker = Unit(BattleSide.Attacker, TestBattle.Swordsman());

            Assert.Throws<ArgumentNullException>(() => _calculator.Calculate(attacker, null));
        }

        private static BattleUnit Unit(BattleSide side, IUnitDefinition definition)
        {
            int x = side == BattleSide.Attacker ? 0 : 1;
            return TestBattle.Unit(side, x, 0, definition);
        }
    }
}
