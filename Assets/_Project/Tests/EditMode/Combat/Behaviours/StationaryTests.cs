using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Tests.EditMode.Combat.Behaviours
{
    public sealed class StationaryTests
    {
        private BattleGrid _grid;

        [SetUp]
        public void SetUp()
        {
            _grid = new BattleGrid(TestBattle.GridWidth, TestBattle.GridHeight);
        }

        [Test]
        public void TryGetNextStep_TargetOutOfRange_StaysOnItsTile()
        {
            BattleUnit mangonel = TestBattle.Unit(BattleSide.Attacker, 0, 2, TestBattle.Mangonel());
            BattleUnit target = TestBattle.Unit(BattleSide.Defender, 9, 2);
            _grid.Place(mangonel);
            _grid.Place(target);

            bool walks = new Stationary().TryGetNextStep(mangonel, target, _grid, out GridPosition nextStep);

            Assert.That(walks, Is.False);
            Assert.That(nextStep, Is.EqualTo(new GridPosition(0, 2)));
        }

        [Test]
        public void TryGetNextStep_NullUnit_ThrowsArgumentNull()
        {
            BattleUnit target = TestBattle.Unit(BattleSide.Defender, 9, 2);

            Assert.Throws<ArgumentNullException>(() => new Stationary().TryGetNextStep(null, target, _grid, out _));
        }
    }
}
