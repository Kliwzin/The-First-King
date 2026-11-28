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
    }
}
