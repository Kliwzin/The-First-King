using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Tests.EditMode.Buildings;

namespace TheFirstKing.Tests.EditMode.Village
{
    public sealed class PlacementValidatorTests
    {
        // Village size and building sizes from doc 03.
        private const int Width = 14;
        private const int Height = 8;

        private VillageGrid _grid;
        private PlacementValidator _validator;

        [SetUp]
        public void SetUp()
        {
            _grid = new VillageGrid(Width, Height);
            _validator = new PlacementValidator(_grid);
        }

        [Test]
        public void Constructor_NullGrid_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new PlacementValidator(null));
        }

        [Test]
        public void Validate_NullDefinition_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _validator.Validate(null, new GridPosition(0, 0), 0));
        }

        [Test]
        public void Validate_NegativeCopies_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _validator.Validate(CreateFarm(), new GridPosition(0, 0), -1));
        }

        [Test]
        public void Validate_EmptyGrid_ReturnsValid()
        {
            PlacementStatus status = _validator.Validate(CreateFarm(), new GridPosition(5, 3), 0);

            Assert.That(status, Is.EqualTo(PlacementStatus.Valid));
        }

        [Test]
        public void Validate_BarracksTouchingTopRightCorner_ReturnsValid()
        {
            // A 3×3 building at (11, 5) covers columns 11–13 and rows 5–7: the last cells of the grid.
            PlacementStatus status = _validator.Validate(CreateBarracks(), new GridPosition(11, 5), 0);

            Assert.That(status, Is.EqualTo(PlacementStatus.Valid));
        }

        [TestCase(12, 5)]
        [TestCase(11, 6)]
        [TestCase(-1, 0)]
        [TestCase(0, -1)]
        public void Validate_BarracksPartlyOutside_ReturnsOutOfBounds(int x, int y)
        {
            PlacementStatus status = _validator.Validate(CreateBarracks(), new GridPosition(x, y), 0);

            Assert.That(status, Is.EqualTo(PlacementStatus.OutOfBounds));
        }

        [Test]
        public void Validate_AreaPartlyTaken_ReturnsOverlapping()
        {
            _grid.Occupy(new GridPosition(4, 4), new Footprint(2, 2));

            PlacementStatus status = _validator.Validate(CreateFarm(), new GridPosition(5, 5), 0);

            Assert.That(status, Is.EqualTo(PlacementStatus.Overlapping));
        }

        [Test]
        public void Validate_AreaRightNextToBuilding_ReturnsValid()
        {
            _grid.Occupy(new GridPosition(4, 4), new Footprint(2, 2));

            PlacementStatus status = _validator.Validate(CreateFarm(), new GridPosition(6, 4), 0);

            Assert.That(status, Is.EqualTo(PlacementStatus.Valid));
        }

        [Test]
        public void Validate_PartlyTakenAndPartlyOutside_ReturnsOutOfBounds()
        {
            _grid.Occupy(new GridPosition(12, 6), new Footprint(2, 2));

            PlacementStatus status = _validator.Validate(CreateFarm(), new GridPosition(13, 6), 0);

            Assert.That(status, Is.EqualTo(PlacementStatus.OutOfBounds));
        }

        [Test]
        public void Validate_UniqueBuildingAlreadyBuilt_ReturnsUniqueAlreadyBuilt()
        {
            PlacementStatus status = _validator.Validate(CreateBarracks(), new GridPosition(0, 0), 1);

            Assert.That(status, Is.EqualTo(PlacementStatus.UniqueAlreadyBuilt));
        }

        [Test]
        public void Validate_UniqueBuildingAlreadyBuiltAndOutside_ReturnsUniqueAlreadyBuilt()
        {
            PlacementStatus status = _validator.Validate(CreateBarracks(), new GridPosition(13, 7), 1);

            Assert.That(status, Is.EqualTo(PlacementStatus.UniqueAlreadyBuilt));
        }

        [Test]
        public void Validate_NonUniqueBuildingWithCopies_ReturnsValid()
        {
            PlacementStatus status = _validator.Validate(CreateFarm(), new GridPosition(0, 0), 3);

            Assert.That(status, Is.EqualTo(PlacementStatus.Valid));
        }

        private static FakeBuildingDefinition CreateBarracks()
        {
            return new FakeBuildingDefinition(new Footprint(3, 3), ResourceCost.Empty, isUnique: true);
        }

        private static FakeBuildingDefinition CreateFarm()
        {
            var baseCost = new ResourceCost(
                new ResourceAmount(ResourceType.Wood, 40),
                new ResourceAmount(ResourceType.Stone, 10));

            return new FakeBuildingDefinition(new Footprint(2, 2), baseCost);
        }
    }
}
