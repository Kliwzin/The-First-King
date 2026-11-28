using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Village;

namespace TheFirstKing.Tests.EditMode.Village
{
    public sealed class VillageGridTests
    {
        // Village size from doc 03.
        private const int Width = 14;
        private const int Height = 8;

        [TestCase(0, Height)]
        [TestCase(Width, 0)]
        [TestCase(-3, Height)]
        public void Constructor_DimensionBelowOne_ThrowsArgumentOutOfRange(int width, int height)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new VillageGrid(width, height));
        }

        [TestCase(0, 0)]
        [TestCase(13, 7)]
        [TestCase(13, 0)]
        [TestCase(0, 7)]
        public void IsInside_CornerCells_ReturnsTrue(int x, int y)
        {
            var grid = new VillageGrid(Width, Height);

            Assert.That(grid.IsInside(new GridPosition(x, y)), Is.True);
        }

        [TestCase(-1, 0)]
        [TestCase(0, -1)]
        [TestCase(14, 0)]
        [TestCase(0, 8)]
        public void IsInside_CellsJustOutside_ReturnsFalse(int x, int y)
        {
            var grid = new VillageGrid(Width, Height);

            Assert.That(grid.IsInside(new GridPosition(x, y)), Is.False);
        }

        [Test]
        public void IsOccupied_NewGrid_ReturnsFalse()
        {
            var grid = new VillageGrid(Width, Height);

            Assert.That(grid.IsOccupied(new GridPosition(6, 3)), Is.False);
        }

        [Test]
        public void IsOccupied_CellOutside_ThrowsArgumentOutOfRange()
        {
            var grid = new VillageGrid(Width, Height);

            Assert.Throws<ArgumentOutOfRangeException>(() => grid.IsOccupied(new GridPosition(14, 0)));
        }

        [Test]
        public void Occupy_FreeArea_MarksEveryCellAndNothingAround()
        {
            var grid = new VillageGrid(Width, Height);

            grid.Occupy(new GridPosition(2, 1), new Footprint(3, 3));

            Assert.That(grid.IsOccupied(new GridPosition(2, 1)), Is.True);
            Assert.That(grid.IsOccupied(new GridPosition(4, 3)), Is.True);
            Assert.That(grid.IsOccupied(new GridPosition(5, 1)), Is.False);
            Assert.That(grid.IsOccupied(new GridPosition(2, 4)), Is.False);
        }

        [Test]
        public void Occupy_AreaPartlyOutside_ThrowsAndLeavesGridUntouched()
        {
            var grid = new VillageGrid(Width, Height);

            Assert.Throws<ArgumentOutOfRangeException>(() => grid.Occupy(new GridPosition(13, 0), new Footprint(2, 2)));
            Assert.That(grid.IsOccupied(new GridPosition(13, 0)), Is.False);
            Assert.That(grid.IsOccupied(new GridPosition(13, 1)), Is.False);
        }

        [Test]
        public void Occupy_AreaPartlyTaken_ThrowsAndLeavesFreeCellsFree()
        {
            var grid = new VillageGrid(Width, Height);
            grid.Occupy(new GridPosition(0, 0), new Footprint(2, 2));

            Assert.Throws<InvalidOperationException>(() => grid.Occupy(new GridPosition(1, 1), new Footprint(2, 2)));
            Assert.That(grid.IsOccupied(new GridPosition(2, 1)), Is.False);
            Assert.That(grid.IsOccupied(new GridPosition(2, 2)), Is.False);
        }
    }
}
