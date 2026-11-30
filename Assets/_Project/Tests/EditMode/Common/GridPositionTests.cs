using NUnit.Framework;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Tests.EditMode.Common
{
    public sealed class GridPositionTests
    {
        [Test]
        public void Constructor_AnyValues_StoresColumnAndRow()
        {
            var position = new GridPosition(5, -2);

            Assert.That(position.X, Is.EqualTo(5));
            Assert.That(position.Y, Is.EqualTo(-2));
        }

        [Test]
        public void Equality_SameCoordinates_AreEqual()
        {
            var first = new GridPosition(3, 4);
            var second = new GridPosition(3, 4);

            Assert.That(first == second, Is.True);
            Assert.That(first.Equals(second), Is.True);
            Assert.That(first.GetHashCode(), Is.EqualTo(second.GetHashCode()));
        }

        [Test]
        public void Equality_SwappedCoordinates_AreNotEqual()
        {
            var first = new GridPosition(3, 4);
            var second = new GridPosition(4, 3);

            Assert.That(first != second, Is.True);
            Assert.That(first.Equals(second), Is.False);
        }

        [Test]
        public void ChebyshevDistanceTo_SameCell_ReturnsZero()
        {
            var cell = new GridPosition(3, 4);

            Assert.That(cell.ChebyshevDistanceTo(cell), Is.EqualTo(0));
        }

        [TestCase(1, 1)]
        [TestCase(-1, 1)]
        [TestCase(1, 0)]
        [TestCase(0, -1)]
        public void ChebyshevDistanceTo_AnyNeighbourIncludingDiagonals_ReturnsOne(int dx, int dy)
        {
            var cell = new GridPosition(3, 3);

            Assert.That(cell.ChebyshevDistanceTo(new GridPosition(3 + dx, 3 + dy)), Is.EqualTo(1));
        }

        [TestCase(0, 0, 4, 2, 4)]
        [TestCase(2, 1, -1, 5, 4)]
        [TestCase(9, 5, 0, 0, 9)]
        public void ChebyshevDistanceTo_FarCell_ReturnsLargerAxisDifference(int fromX, int fromY, int toX, int toY, int expected)
        {
            var from = new GridPosition(fromX, fromY);
            var to = new GridPosition(toX, toY);

            Assert.That(from.ChebyshevDistanceTo(to), Is.EqualTo(expected));
            Assert.That(to.ChebyshevDistanceTo(from), Is.EqualTo(expected));
        }
    }
}
