using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Tests.EditMode.Combat
{
    public sealed class BattlePathfinderTests
    {
        private const int MeleeRange = 1;

        private BattleGrid _grid;
        private BattlePathfinder _pathfinder;

        [SetUp]
        public void SetUp()
        {
            _grid = new BattleGrid(TestBattle.GridWidth, TestBattle.GridHeight);
            _pathfinder = new BattlePathfinder();
        }

        [Test]
        public void TryFindNextStep_TargetInSameRow_StepsStraightTowardIt()
        {
            bool found = _pathfinder.TryFindNextStep(_grid, new GridPosition(0, 2), new GridPosition(9, 2), MeleeRange, out GridPosition next);

            Assert.That(found, Is.True);
            Assert.That(next, Is.EqualTo(new GridPosition(1, 2)));
        }

        [Test]
        public void TryFindNextStep_TargetOnDiagonal_StepsDiagonally()
        {
            bool found = _pathfinder.TryFindNextStep(_grid, new GridPosition(0, 0), new GridPosition(5, 5), MeleeRange, out GridPosition next);

            Assert.That(found, Is.True);
            Assert.That(next, Is.EqualTo(new GridPosition(1, 1)));
        }

        [Test]
        public void TryFindNextStep_TileAheadTaken_StepsAroundIt()
        {
            Occupy(1, 2);

            bool found = _pathfinder.TryFindNextStep(_grid, new GridPosition(0, 2), new GridPosition(9, 2), MeleeRange, out GridPosition next);

            // (1, 1) and (1, 3) are equally good; the fixed step order picks (1, 3).
            Assert.That(found, Is.True);
            Assert.That(next, Is.EqualTo(new GridPosition(1, 3)));
        }

        [Test]
        public void TryFindNextStep_WallWithGapAtTheTop_HeadsForTheGap()
        {
            // Column 3 is blocked except for the top row (y = 5).
            for (int y = 0; y < 5; y++)
            {
                Occupy(3, y);
            }

            bool found = _pathfinder.TryFindNextStep(_grid, new GridPosition(0, 0), new GridPosition(9, 0), MeleeRange, out GridPosition next);

            // Going right first along the bottom row is longer: the shortest way climbs towards (3, 5).
            Assert.That(found, Is.True);
            Assert.That(next, Is.EqualTo(new GridPosition(1, 1)));
        }

        [Test]
        public void TryFindNextStep_WholeColumnBlocked_ReturnsFalseAndStays()
        {
            for (int y = 0; y < TestBattle.GridHeight; y++)
            {
                Occupy(1, y);
            }

            bool found = _pathfinder.TryFindNextStep(_grid, new GridPosition(0, 2), new GridPosition(9, 2), MeleeRange, out GridPosition next);

            Assert.That(found, Is.False);
            Assert.That(next, Is.EqualTo(new GridPosition(0, 2)));
        }

        [Test]
        public void TryFindNextStep_EveryTileNextToTargetTaken_ReturnsFalse()
        {
            // Target in the corner (9, 0): its only neighbours are (8, 0), (8, 1) and (9, 1).
            Occupy(8, 0);
            Occupy(8, 1);
            Occupy(9, 1);

            bool found = _pathfinder.TryFindNextStep(_grid, new GridPosition(0, 0), new GridPosition(9, 0), MeleeRange, out _);

            Assert.That(found, Is.False);
        }

        [Test]
        public void TryFindNextStep_TargetAlreadyInRange_ReturnsFalse()
        {
            bool found = _pathfinder.TryFindNextStep(_grid, new GridPosition(4, 2), new GridPosition(5, 3), MeleeRange, out GridPosition next);

            Assert.That(found, Is.False);
            Assert.That(next, Is.EqualTo(new GridPosition(4, 2)));
        }

        [Test]
        public void TryFindNextStep_LongRange_StopsAsSoonAsTargetIsInRange()
        {
            // Archer range from doc 03: 4 tiles. From (2, 2) the target at (6, 2) is in range.
            const int archerRange = 4;

            bool walks = _pathfinder.TryFindNextStep(_grid, new GridPosition(1, 2), new GridPosition(6, 2), archerRange, out GridPosition next);
            bool walksAgain = _pathfinder.TryFindNextStep(_grid, next, new GridPosition(6, 2), archerRange, out _);

            Assert.That(walks, Is.True);
            Assert.That(next, Is.EqualTo(new GridPosition(2, 2)));
            Assert.That(walksAgain, Is.False);
        }

        [Test]
        public void TryFindNextStep_NeverStepsOutsideGrid()
        {
            bool found = _pathfinder.TryFindNextStep(_grid, new GridPosition(0, 5), new GridPosition(9, 5), MeleeRange, out GridPosition next);

            Assert.That(found, Is.True);
            Assert.That(_grid.IsInside(next), Is.True);
            Assert.That(next, Is.EqualTo(new GridPosition(1, 5)));
        }

        [Test]
        public void TryFindNextStep_NullGrid_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _pathfinder.TryFindNextStep(null, new GridPosition(0, 0), new GridPosition(9, 0), MeleeRange, out _));
        }

        [Test]
        public void TryFindNextStep_StartOutsideGrid_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _pathfinder.TryFindNextStep(_grid, new GridPosition(-1, 0), new GridPosition(9, 0), MeleeRange, out _));
        }

        [Test]
        public void TryFindNextStep_RangeBelowOne_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _pathfinder.TryFindNextStep(_grid, new GridPosition(0, 0), new GridPosition(9, 0), 0, out _));
        }

        private void Occupy(int x, int y)
        {
            _grid.Place(TestBattle.Unit(BattleSide.Defender, x, y));
        }
    }
}
