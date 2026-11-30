using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat
{
    public sealed class UnitPlacementTests
    {
        [Test]
        public void Constructor_ValidArguments_KeepsUnitAndPosition()
        {
            var unit = new FakeUnitDefinition();

            var placement = new UnitPlacement(unit, new GridPosition(7, 2));

            Assert.That(placement.Unit, Is.SameAs(unit));
            Assert.That(placement.Position, Is.EqualTo(new GridPosition(7, 2)));
        }

        [Test]
        public void Constructor_NullUnit_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new UnitPlacement(null, new GridPosition(0, 0)));
        }
    }
}
