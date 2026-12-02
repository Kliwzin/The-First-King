using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat.Behaviours
{
    /// <summary>
    /// The enemy growth in battle (GDD §8): the factory of a battle creates the garrison with the strength of the day,
    /// and the player's troops as defined.
    /// </summary>
    public sealed class DefenderStrengthTests
    {
        [Test]
        public void Constructor_NoStrength_DefendersAsDefined()
        {
            var factory = new BattleUnitFactory(new BaseDamageCalculator());

            BattleUnit defender = factory.Create(TestBattle.Infantryman(), BattleSide.Defender, new GridPosition(9, 0));

            Assert.That(factory.DefenderStrengthPercent, Is.EqualTo(100));
            Assert.That(defender.StrengthPercent, Is.EqualTo(100));
            Assert.That(defender.MaxHealth, Is.EqualTo(80));
        }

        [Test]
        public void Constructor_StrengthBelowHundred_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new BattleUnitFactory(new BaseDamageCalculator(), 90));
        }

        [Test]
        public void Constructor_NullCalculatorWithStrength_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleUnitFactory(null, 110));
        }

        [Test]
        public void Create_Defender_GetsTheStrengthOfTheDay()
        {
            var factory = new BattleUnitFactory(new BaseDamageCalculator(), 110);

            BattleUnit defender = factory.Create(TestBattle.Infantryman(), BattleSide.Defender, new GridPosition(9, 0));

            Assert.That(defender.StrengthPercent, Is.EqualTo(110));
            Assert.That(defender.MaxHealth, Is.EqualTo(88));
            Assert.That(defender.Damage, Is.EqualTo(10));
        }

        [Test]
        public void Create_Attacker_NeverGrows()
        {
            var factory = new BattleUnitFactory(new BaseDamageCalculator(), 150);

            BattleUnit attacker = factory.Create(TestBattle.Swordsman(), BattleSide.Attacker, new GridPosition(0, 0));

            Assert.That(attacker.StrengthPercent, Is.EqualTo(100));
            Assert.That(attacker.MaxHealth, Is.EqualTo(120));
            Assert.That(attacker.Damage, Is.EqualTo(12));
        }

        [Test]
        public void Create_StrengthenedDefender_KeepsItsBehaviours()
        {
            var factory = new BattleUnitFactory(new BaseDamageCalculator(), 150);

            BattleUnit archer = factory.Create(TestBattle.Archer(), BattleSide.Defender, new GridPosition(9, 0));

            Assert.That(archer.Behaviours.Attack, Is.InstanceOf<RangedAttack>());
        }

        [Test]
        public void Confirm_StrengthenedFactory_ScalesOnlyTheGarrison()
        {
            FakeUnitDefinition swordsman = TestBattle.Swordsman();
            FakeUnitDefinition infantryman = TestBattle.Infantryman();
            var reserve = new Reserve();
            reserve.Add(swordsman, 1);
            var deployment = new BattleDeployment(
                new FakeBattleSettings(),
                reserve,
                new[] { new UnitPlacement(infantryman, new GridPosition(7, 2)) });
            deployment.TryDeploy(swordsman, new GridPosition(0, 2));

            IReadOnlyList<BattleUnit> units = deployment.Confirm(new BattleUnitFactory(new CounterDamageCalculator(), 150));

            Assert.That(units[0].MaxHealth, Is.EqualTo(120));
            Assert.That(units[1].MaxHealth, Is.EqualTo(120));
            Assert.That(units[1].Damage, Is.EqualTo(14));
        }

        [Test]
        public void Calculate_StrengthenedAttackerWithCounter_AppliesTheCounterOverTheGrownDamage()
        {
            // Moorish archer (doc 03): 8 damage, ×1,5 against light infantry. At +50%: 8 → 12, then ×1,5 → 18.
            FakeUnitDefinition moorishArcher = TestBattle.Archer()
                .WithDamageModifiers(new DamageModifier(UnitClass.LightInfantry, 150));
            var factory = new BattleUnitFactory(new CounterDamageCalculator(), 150);
            BattleUnit archer = factory.Create(moorishArcher, BattleSide.Defender, new GridPosition(9, 0));
            BattleUnit lancer = factory.Create(TestBattle.Lancer(), BattleSide.Attacker, new GridPosition(5, 0));

            int damage = new CounterDamageCalculator().Calculate(archer, lancer);

            Assert.That(archer.Damage, Is.EqualTo(12));
            Assert.That(damage, Is.EqualTo(18));
        }
    }
}
