using System;
using System.Linq;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Tests.EditMode.Buildings
{
    public sealed class FootprintTests
    {
        [TestCase(0, 2)]
        [TestCase(2, 0)]
        [TestCase(-1, 2)]
        public void Constructor_DimensionBelowOne_ThrowsArgumentOutOfRange(int width, int height)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Footprint(width, height));
        }

        [Test]
        public void GetCells_TwoByTwo_ReturnsFourCellsFromOrigin()
        {
            var footprint = new Footprint(2, 2);

            GridPosition[] cells = footprint.GetCells(new GridPosition(3, 1)).ToArray();

            Assert.That(cells, Is.EqualTo(new[]
            {
                new GridPosition(3, 1),
                new GridPosition(4, 1),
                new GridPosition(3, 2),
                new GridPosition(4, 2)
            }));
        }

        [Test]
        public void GetCells_ThreeByThree_ReturnsNineDistinctCells()
        {
            var footprint = new Footprint(3, 3);

            GridPosition[] cells = footprint.GetCells(new GridPosition(0, 0)).ToArray();

            Assert.That(cells.Length, Is.EqualTo(9));
            Assert.That(cells.Distinct().Count(), Is.EqualTo(9));
            Assert.That(cells, Has.Member(new GridPosition(2, 2)));
        }

        [Test]
        public void GetCells_DefaultFootprint_ThrowsInvalidOperation()
        {
            Footprint footprint = default;

            Assert.Throws<InvalidOperationException>(() => footprint.GetCells(new GridPosition(0, 0)));
        }
    

        [TestCase(3, 1)]
        [TestCase(4, 2)]
        [TestCase(3, 2)]
        public void Covers_CellInsideArea_ReturnsTrue(int x, int y)
        {
            var footprint = new Footprint(2, 2);

            Assert.That(footprint.Covers(new GridPosition(3, 1), new GridPosition(x, y)), Is.True);
        }

        [TestCase(2, 1)]
        [TestCase(5, 1)]
        [TestCase(3, 0)]
        [TestCase(3, 3)]
        public void Covers_CellJustOutsideArea_ReturnsFalse(int x, int y)
        {
            var footprint = new Footprint(2, 2);

            Assert.That(footprint.Covers(new GridPosition(3, 1), new GridPosition(x, y)), Is.False);
        }

        [Test]
        public void Covers_DefaultFootprint_ThrowsInvalidOperation()
        {
            Footprint footprint = default;

            Assert.Throws<InvalidOperationException>(() => footprint.Covers(new GridPosition(0, 0), new GridPosition(0, 0)));
        }
    }
}
