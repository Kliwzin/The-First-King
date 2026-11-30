using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Tests.EditMode.Combat
{
    public sealed class BattleGridTests
    {
        private BattleGrid _grid;

        [SetUp]
        public void SetUp()
        {
            _grid = new BattleGrid(TestBattle.GridWidth, TestBattle.GridHeight);
        }

        [TestCase(0, TestBattle.GridHeight)]
        [TestCase(TestBattle.GridWidth, 0)]
        [TestCase(-1, TestBattle.GridHeight)]
        public void Constructor_DimensionBelowOne_ThrowsArgumentOutOfRange(int width, int height)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new BattleGrid(width, height));
        }

        [TestCase(0, 0, true)]
        [TestCase(9, 5, true)]
        [TestCase(10, 0, false)]
        [TestCase(0, 6, false)]
        [TestCase(-1, 2, false)]
        public void IsInside_Cell_ReturnsWhetherItExists(int x, int y, bool expected)
        {
            Assert.That(_grid.IsInside(new GridPosition(x, y)), Is.EqualTo(expected));
        }

        [Test]
        public void Place_FreeCell_UnitStandsThere()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Attacker, 2, 3);

            _grid.Place(unit);

            Assert.That(_grid.IsOccupied(new GridPosition(2, 3)), Is.True);
            Assert.That(_grid.TryGetUnitAt(new GridPosition(2, 3), out BattleUnit found), Is.True);
            Assert.That(found, Is.SameAs(unit));
            Assert.That(_grid.Contains(unit), Is.True);
        }

        [Test]
        public void Place_CellTaken_ThrowsInvalidOperationAndKeepsFirstUnit()
        {
            BattleUnit first = TestBattle.Unit(BattleSide.Attacker, 2, 3);
            BattleUnit second = TestBattle.Unit(BattleSide.Defender, 2, 3);
            _grid.Place(first);

            Assert.Throws<InvalidOperationException>(() => _grid.Place(second));

            Assert.That(_grid.TryGetUnitAt(new GridPosition(2, 3), out BattleUnit found), Is.True);
            Assert.That(found, Is.SameAs(first));
            Assert.That(_grid.Contains(second), Is.False);
        }

        [Test]
        public void Place_PositionOutsideGrid_ThrowsArgumentOutOfRange()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Attacker, 10, 0);

            Assert.Throws<ArgumentOutOfRangeException>(() => _grid.Place(unit));
        }

        [Test]
        public void Place_SameUnitTwice_ThrowsInvalidOperation()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Attacker, 2, 3);
            _grid.Place(unit);

            Assert.Throws<InvalidOperationException>(() => _grid.Place(unit));
        }

        [Test]
        public void Place_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _grid.Place(null));
        }

        [Test]
        public void Move_FreeCell_UpdatesPositionAndBothTiles()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Attacker, 2, 3);
            _grid.Place(unit);

            _grid.Move(unit, new GridPosition(3, 4));

            Assert.That(unit.Position, Is.EqualTo(new GridPosition(3, 4)));
            Assert.That(_grid.IsOccupied(new GridPosition(2, 3)), Is.False);
            Assert.That(_grid.TryGetUnitAt(new GridPosition(3, 4), out BattleUnit found), Is.True);
            Assert.That(found, Is.SameAs(unit));
        }

        [Test]
        public void Move_CellTaken_ThrowsInvalidOperationAndUnitStays()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Attacker, 2, 3);
            BattleUnit blocker = TestBattle.Unit(BattleSide.Defender, 3, 3);
            _grid.Place(unit);
            _grid.Place(blocker);

            Assert.Throws<InvalidOperationException>(() => _grid.Move(unit, new GridPosition(3, 3)));

            Assert.That(unit.Position, Is.EqualTo(new GridPosition(2, 3)));
            Assert.That(_grid.Contains(unit), Is.True);
        }

        [Test]
        public void Move_DestinationOutsideGrid_ThrowsArgumentOutOfRange()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Attacker, 0, 0);
            _grid.Place(unit);

            Assert.Throws<ArgumentOutOfRangeException>(() => _grid.Move(unit, new GridPosition(-1, 0)));
        }

        [Test]
        public void Move_UnitNotOnGrid_ThrowsInvalidOperation()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Attacker, 2, 3);

            Assert.Throws<InvalidOperationException>(() => _grid.Move(unit, new GridPosition(3, 3)));
        }

        [Test]
        public void Remove_UnitOnGrid_FreesItsTile()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Attacker, 2, 3);
            _grid.Place(unit);

            _grid.Remove(unit);

            Assert.That(_grid.IsOccupied(new GridPosition(2, 3)), Is.False);
            Assert.That(_grid.Contains(unit), Is.False);
        }

        [Test]
        public void Remove_UnitNotOnGrid_ThrowsInvalidOperation()
        {
            BattleUnit unit = TestBattle.Unit(BattleSide.Attacker, 2, 3);

            Assert.Throws<InvalidOperationException>(() => _grid.Remove(unit));
        }

        [Test]
        public void TryGetUnitAt_EmptyCell_ReturnsFalseAndNull()
        {
            Assert.That(_grid.TryGetUnitAt(new GridPosition(5, 5), out BattleUnit found), Is.False);
            Assert.That(found, Is.Null);
        }

        [Test]
        public void IsOccupied_CellOutsideGrid_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _grid.IsOccupied(new GridPosition(0, 6)));
        }

        [Test]
        public void TryGetUnitAt_CellOutsideGrid_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _grid.TryGetUnitAt(new GridPosition(10, 0), out _));
        }

        [Test]
        public void Contains_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _grid.Contains(null));
        }
    }
}
