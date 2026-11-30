using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;

namespace TheFirstKing.Tests.EditMode.Combat.Behaviours
{
    public sealed class NearestTargetSelectorTests
    {
        private NearestTargetSelector _selector;
        private BattleUnit _unit;

        [SetUp]
        public void SetUp()
        {
            _selector = new NearestTargetSelector();
            _unit = TestBattle.Unit(BattleSide.Attacker, 0, 0);
        }

        [Test]
        public void TrySelectTarget_EnemiesAtDifferentDistances_PicksTheNearest()
        {
            BattleUnit far = TestBattle.Unit(BattleSide.Defender, 8, 0);
            BattleUnit near = TestBattle.Unit(BattleSide.Defender, 3, 1);

            bool found = _selector.TrySelectTarget(_unit, new[] { far, near }, out BattleUnit target);

            Assert.That(found, Is.True);
            Assert.That(target, Is.SameAs(near));
        }

        [Test]
        public void TrySelectTarget_DiagonalEnemy_CountsDiagonalStepsAsOne()
        {
            // Chebyshev: (3, 3) is 3 tiles away, (0, 4) is 4. Counting each axis separately would pick (0, 4).
            BattleUnit straight = TestBattle.Unit(BattleSide.Defender, 0, 4);
            BattleUnit diagonal = TestBattle.Unit(BattleSide.Defender, 3, 3);

            _selector.TrySelectTarget(_unit, new[] { straight, diagonal }, out BattleUnit target);

            Assert.That(target, Is.SameAs(diagonal));
        }

        [Test]
        public void TrySelectTarget_SameDistance_PicksTheOneWithLessHealth()
        {
            BattleUnit healthy = TestBattle.Unit(BattleSide.Defender, 3, 0);
            BattleUnit wounded = TestBattle.Unit(BattleSide.Defender, 0, 3);
            wounded.ReceiveDamage(30);

            _selector.TrySelectTarget(_unit, new[] { healthy, wounded }, out BattleUnit target);

            Assert.That(target, Is.SameAs(wounded));
        }

        [Test]
        public void TrySelectTarget_SameDistanceAndHealth_PicksTheFirstInOrder()
        {
            BattleUnit first = TestBattle.Unit(BattleSide.Defender, 3, 0);
            BattleUnit second = TestBattle.Unit(BattleSide.Defender, 0, 3);

            _selector.TrySelectTarget(_unit, new[] { first, second }, out BattleUnit target);

            Assert.That(target, Is.SameAs(first));
        }

        [Test]
        public void TrySelectTarget_NoEnemies_ReturnsFalseAndNull()
        {
            bool found = _selector.TrySelectTarget(_unit, Array.Empty<BattleUnit>(), out BattleUnit target);

            Assert.That(found, Is.False);
            Assert.That(target, Is.Null);
        }

        [Test]
        public void TrySelectTarget_EnemyCloserThanMinimumRange_SkipsIt()
        {
            BattleUnit mangonel = TestBattle.Unit(BattleSide.Attacker, 2, 2, TestBattle.Mangonel());
            BattleUnit atItsFeet = TestBattle.Unit(BattleSide.Defender, 3, 2);
            BattleUnit fartherAway = TestBattle.Unit(BattleSide.Defender, 6, 2);

            bool found = _selector.TrySelectTarget(mangonel, new[] { atItsFeet, fartherAway }, out BattleUnit target);

            Assert.That(found, Is.True);
            Assert.That(target, Is.SameAs(fartherAway));
        }

        [Test]
        public void TrySelectTarget_EnemyExactlyAtMinimumRange_PicksIt()
        {
            BattleUnit mangonel = TestBattle.Unit(BattleSide.Attacker, 2, 2, TestBattle.Mangonel());
            BattleUnit twoTilesAway = TestBattle.Unit(BattleSide.Defender, 4, 3);
            BattleUnit fartherAway = TestBattle.Unit(BattleSide.Defender, 6, 2);

            _selector.TrySelectTarget(mangonel, new[] { fartherAway, twoTilesAway }, out BattleUnit target);

            Assert.That(target, Is.SameAs(twoTilesAway));
        }

        [Test]
        public void TrySelectTarget_EveryEnemyTooClose_ReturnsFalseAndNull()
        {
            BattleUnit mangonel = TestBattle.Unit(BattleSide.Attacker, 2, 2, TestBattle.Mangonel());
            BattleUnit right = TestBattle.Unit(BattleSide.Defender, 3, 2);
            BattleUnit diagonal = TestBattle.Unit(BattleSide.Defender, 3, 3);

            bool found = _selector.TrySelectTarget(mangonel, new[] { right, diagonal }, out BattleUnit target);

            Assert.That(found, Is.False);
            Assert.That(target, Is.Null);
        }

        [Test]
        public void TrySelectTarget_NullUnit_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _selector.TrySelectTarget(null, Array.Empty<BattleUnit>(), out _));
        }

        [Test]
        public void TrySelectTarget_NullEnemies_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _selector.TrySelectTarget(_unit, null, out _));
        }
    }
}
