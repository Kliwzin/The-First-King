using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;

namespace TheFirstKing.Tests.EditMode.Combat.Behaviours
{
    public sealed class BaseDamageCalculatorTests
    {
        [Test]
        public void Calculate_AnyTarget_ReturnsAttackerDamage()
        {
            BattleUnit swordsman = TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman());
            BattleUnit infantryman = TestBattle.Unit(BattleSide.Defender, 1, 0, TestBattle.Infantryman());

            int damage = new BaseDamageCalculator().Calculate(swordsman, infantryman);

            Assert.That(damage, Is.EqualTo(12));
        }

        [Test]
        public void Calculate_NullAttacker_ThrowsArgumentNull()
        {
            BattleUnit target = TestBattle.Unit(BattleSide.Defender, 1, 0);

            Assert.Throws<ArgumentNullException>(() => new BaseDamageCalculator().Calculate(null, target));
        }
    }
}
