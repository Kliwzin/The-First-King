using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;

namespace TheFirstKing.Tests.EditMode.Combat.Behaviours
{
    /// <summary>
    /// Melee and ranged attacks share the same hit; each test runs for both.
    /// </summary>
    public sealed class SingleTargetAttackTests
    {
        private BattleGrid _grid;

        [SetUp]
        public void SetUp()
        {
            _grid = new BattleGrid(TestBattle.GridWidth, TestBattle.GridHeight);
        }

        [TestCase(AttackStyle.Melee)]
        [TestCase(AttackStyle.Ranged)]
        public void Execute_LivingTarget_DealsDamageAndReportsTheHit(AttackStyle style)
        {
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman());
            BattleUnit infantryman = TestBattle.Unit(BattleSide.Defender, 1, 0, TestBattle.Infantryman());

            IReadOnlyList<BattleEvent> events = CreateAttack(style).Execute(swordsman, infantryman, _grid);

            Assert.That(infantryman.Health, Is.EqualTo(68));
            Assert.That(events.Count, Is.EqualTo(1));
            var hit = (UnitAttackedEvent)events[0];
            Assert.That(hit.Unit, Is.SameAs(swordsman));
            Assert.That(hit.Target, Is.SameAs(infantryman));
            Assert.That(hit.Damage, Is.EqualTo(12));
            Assert.That(hit.TargetHealthAfter, Is.EqualTo(68));
            Assert.That(hit.Style, Is.EqualTo(style));
        }

        [TestCase(AttackStyle.Melee)]
        [TestCase(AttackStyle.Ranged)]
        public void Execute_KillingHit_ReportsZeroHealthAndLeavesTheDeathToTheSimulation(AttackStyle style)
        {
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman());
            BattleUnit infantryman = TestBattle.Unit(BattleSide.Defender, 1, 0, TestBattle.Infantryman());
            infantryman.ReceiveDamage(75);

            IReadOnlyList<BattleEvent> events = CreateAttack(style).Execute(swordsman, infantryman, _grid);

            Assert.That(infantryman.IsAlive, Is.False);
            Assert.That(events.Count, Is.EqualTo(1));
            Assert.That(((UnitAttackedEvent)events[0]).TargetHealthAfter, Is.EqualTo(0));
        }

        [Test]
        public void MeleeAttack_NullCalculator_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new MeleeAttack(null));
        }

        [Test]
        public void RangedAttack_NullCalculator_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new RangedAttack(null));
        }

        [TestCase(AttackStyle.Melee)]
        [TestCase(AttackStyle.Ranged)]
        public void Execute_NullTarget_ThrowsArgumentNull(AttackStyle style)
        {
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 0, 0);

            Assert.Throws<ArgumentNullException>(() => CreateAttack(style).Execute(swordsman, null, _grid));
        }

        private static IAttackBehaviour CreateAttack(AttackStyle style)
        {
            var calculator = new BaseDamageCalculator();
            return style == AttackStyle.Melee ? new MeleeAttack(calculator) : (IAttackBehaviour)new RangedAttack(calculator);
        }
    }
}
