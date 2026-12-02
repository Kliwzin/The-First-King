using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;
using TheFirstKing.Editor.Content;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class GarrisonCompositionTests
    {
        private FakeUnitDefinition _infantry;
        private FakeUnitDefinition _archer;

        [SetUp]
        public void SetUp()
        {
            _infantry = new FakeUnitDefinition();
            _archer = new FakeUnitDefinition();
        }

        private UnitPlacement[] TwoInfantryAndOneArcher()
        {
            return new[]
            {
                new UnitPlacement(_infantry, new GridPosition(7, 2)),
                new UnitPlacement(_archer, new GridPosition(9, 2)),
                new UnitPlacement(_infantry, new GridPosition(7, 3))
            };
        }

        [Test]
        public void IsSame_NullList_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => GarrisonComposition.IsSame(null, Array.Empty<UnitCount>()));
            Assert.Throws<ArgumentNullException>(() => GarrisonComposition.IsSame(Array.Empty<UnitPlacement>(), null));
        }

        [Test]
        public void IsSame_SameTroopsInAnotherOrder_IsTrue()
        {
            var wanted = new[] { new UnitCount(_archer, 1), new UnitCount(_infantry, 2) };

            Assert.That(GarrisonComposition.IsSame(TwoInfantryAndOneArcher(), wanted), Is.True);
        }

        [Test]
        public void IsSame_TilesMovedByHand_IsStillTrue()
        {
            var moved = new[]
            {
                new UnitPlacement(_infantry, new GridPosition(8, 0)),
                new UnitPlacement(_archer, new GridPosition(9, 5)),
                new UnitPlacement(_infantry, new GridPosition(7, 4))
            };

            Assert.That(GarrisonComposition.IsSame(moved, new[] { new UnitCount(_infantry, 2), new UnitCount(_archer, 1) }), Is.True);
        }

        [Test]
        public void IsSame_DifferentCount_IsFalse()
        {
            Assert.That(GarrisonComposition.IsSame(TwoInfantryAndOneArcher(), new[] { new UnitCount(_infantry, 3), new UnitCount(_archer, 1) }), Is.False);
        }

        [Test]
        public void IsSame_TroopMissingFromTheWanted_IsFalse()
        {
            Assert.That(GarrisonComposition.IsSame(TwoInfantryAndOneArcher(), new[] { new UnitCount(_infantry, 2) }), Is.False);
        }

        [Test]
        public void IsSame_TroopMissingFromTheGarrison_IsFalse()
        {
            var wanted = new[] { new UnitCount(_infantry, 2), new UnitCount(_archer, 1), new UnitCount(new FakeUnitDefinition(), 1) };

            Assert.That(GarrisonComposition.IsSame(TwoInfantryAndOneArcher(), wanted), Is.False);
        }

        [Test]
        public void IsSame_WantedWithZeroCountsAndARepeatedTroop_CountsTheSum()
        {
            var wanted = new[] { new UnitCount(_infantry, 1), new UnitCount(_archer, 1), new UnitCount(new FakeUnitDefinition(), 0), new UnitCount(_infantry, 1) };

            Assert.That(GarrisonComposition.IsSame(TwoInfantryAndOneArcher(), wanted), Is.True);
        }

        [Test]
        public void IsSame_EmptyGarrisonAndNothingWanted_IsTrue()
        {
            Assert.That(GarrisonComposition.IsSame(Array.Empty<UnitPlacement>(), Array.Empty<UnitCount>()), Is.True);
        }
    }
}
