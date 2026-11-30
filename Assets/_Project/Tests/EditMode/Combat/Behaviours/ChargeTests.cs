using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat.Behaviours
{
    public sealed class ChargeTests
    {
        private BattleGrid _grid;

        [SetUp]
        public void SetUp()
        {
            _grid = new BattleGrid(TestBattle.GridWidth, TestBattle.GridHeight);
        }

        [Test]
        public void Execute_FirstAttack_DealsTheChargeDamage()
        {
            BattleUnit knight = TestBattle.Unit(BattleSide.Attacker, 1, 0, TestBattle.Knight());
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Defender, 2, 0, TestBattle.Swordsman());

            IReadOnlyList<BattleEvent> events = new Charge(new BaseDamageCalculator(), AttackStyle.Melee).Execute(knight, swordsman, _grid);

            var hit = (UnitAttackedEvent)events[0];
            Assert.That(events.Count, Is.EqualTo(1));
            Assert.That(hit.Damage, Is.EqualTo(32));
            Assert.That(swordsman.Health, Is.EqualTo(88));
        }

        [Test]
        public void Execute_FirstAttackWithCounter_MultipliesBoth()
        {
            // 16 × 150% (vs ranged) = 24, × 200% (charge) = 48.
            BattleUnit knight = TestBattle.Unit(BattleSide.Attacker, 1, 0, TestBattle.Knight());
            BattleUnit archer = TestBattle.Unit(BattleSide.Defender, 2, 0, TestBattle.Archer());

            new Charge(new CounterDamageCalculator(), AttackStyle.Melee).Execute(knight, archer, _grid);

            Assert.That(archer.Health, Is.EqualTo(12));
        }

        [TestCase(AttackStyle.Melee)]
        [TestCase(AttackStyle.Ranged)]
        public void Execute_AnyStyle_ReportsTheStyleGivenAtCreation(AttackStyle style)
        {
            BattleUnit knight = TestBattle.Unit(BattleSide.Attacker, 1, 0, TestBattle.Knight());
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Defender, 2, 0, TestBattle.Swordsman());

            var hit = (UnitAttackedEvent)new Charge(new BaseDamageCalculator(), style).Execute(knight, swordsman, _grid)[0];

            Assert.That(hit.Style, Is.EqualTo(style));
        }

        [Test]
        public void Execute_InABattle_OnlyTheFirstHitIsBoosted()
        {
            BattleUnit knight = TestBattle.StandingUnit(BattleSide.Attacker, 1, 0, TestBattle.Knight());
            FakeUnitDefinition dummy = new FakeUnitDefinition().WithCombatStats(maxHealth: 500, damage: 0);
            BattleUnit target = TestBattle.StandingUnit(BattleSide.Defender, 2, 0, dummy);
            var simulation = new BattleSimulation(new FakeBattleSettings(), new[] { knight, target });

            List<int> damages = DamagesDealtBy(knight, simulation, 3);

            Assert.That(damages, Is.EqualTo(new[] { 32, 16, 16 }));
        }

        [Test]
        public void Constructor_NullCalculator_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new Charge(null, AttackStyle.Melee));
        }

        [Test]
        public void Execute_NullTarget_ThrowsArgumentNull()
        {
            BattleUnit knight = TestBattle.Unit(BattleSide.Attacker, 1, 0, TestBattle.Knight());

            Assert.Throws<ArgumentNullException>(() => new Charge(new BaseDamageCalculator(), AttackStyle.Melee).Execute(knight, null, _grid));
        }

        private static List<int> DamagesDealtBy(BattleUnit attacker, BattleSimulation simulation, int hits)
        {
            var damages = new List<int>();
            while (damages.Count < hits && !simulation.IsOver)
            {
                foreach (BattleEvent battleEvent in simulation.Tick())
                {
                    if (battleEvent is UnitAttackedEvent attacked && attacked.Unit == attacker)
                    {
                        damages.Add(attacked.Damage);
                    }
                }
            }

            return damages;
        }
    }
}
