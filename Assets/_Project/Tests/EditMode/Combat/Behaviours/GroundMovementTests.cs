using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Tests.EditMode.Combat.Behaviours
{
    public sealed class GroundMovementTests
    {
        private BattleGrid _grid;
        private GroundMovement _movement;

        [SetUp]
        public void SetUp()
        {
            _grid = new BattleGrid(TestBattle.GridWidth, TestBattle.GridHeight);
            _movement = new GroundMovement(new BattlePathfinder());
        }

        [Test]
        public void TryGetNextStep_TargetOutOfRange_StepsOneTileCloser()
        {
            BattleUnit swordsman = Place(TestBattle.Unit(BattleSide.Attacker, 0, 2, TestBattle.Swordsman()));
            BattleUnit target = Place(TestBattle.Unit(BattleSide.Defender, 9, 2));

            bool walks = _movement.TryGetNextStep(swordsman, target, _grid, out GridPosition next);

            Assert.That(walks, Is.True);
            Assert.That(next, Is.EqualTo(new GridPosition(1, 2)));
        }

        [Test]
        public void TryGetNextStep_UsesTheUnitsRange()
        {
            // Archer (range 4) at (2, 2): the target at (6, 2) is already in range.
            BattleUnit archer = Place(TestBattle.Unit(BattleSide.Attacker, 2, 2, TestBattle.Archer()));
            BattleUnit target = Place(TestBattle.Unit(BattleSide.Defender, 6, 2));

            bool walks = _movement.TryGetNextStep(archer, target, _grid, out _);

            Assert.That(walks, Is.False);
        }

        [Test]
        public void Constructor_NullPathfinder_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new GroundMovement(null));
        }

        [Test]
        public void TryGetNextStep_NullTarget_ThrowsArgumentNull()
        {
            BattleUnit swordsman = Place(TestBattle.Unit(BattleSide.Attacker, 0, 2));

            Assert.Throws<ArgumentNullException>(() => _movement.TryGetNextStep(swordsman, null, _grid, out _));
        }

        private BattleUnit Place(BattleUnit unit)
        {
            _grid.Place(unit);
            return unit;
        }
    }
}
