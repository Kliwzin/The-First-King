using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Tests.EditMode.Buildings;

namespace TheFirstKing.Tests.EditMode.Village
{
    public sealed class ConstructionServiceTests
    {
        // Village size, prices and pricing rules from doc 03.
        private const int Width = 14;
        private const int Height = 8;
        private const int CopyCostIncreasePercent = 25;
        private const int Level2Multiplier = 2;
        private const int Level3Multiplier = 4;

        private VillageGrid _grid;
        private BuildingRegistry _registry;
        private ResourceWallet _wallet;
        private ConstructionService _service;

        private FakeBuildingDefinition _barracks;
        private FakeBuildingDefinition _mine;

        [SetUp]
        public void SetUp()
        {
            _grid = new VillageGrid(Width, Height);
            _registry = new BuildingRegistry();
            _wallet = CreateWallet(wood: 1000, stone: 1000);
            _service = CreateService(_wallet);

            _barracks = new FakeBuildingDefinition(new Footprint(3, 3), Cost(wood: 50, stone: 40), isUnique: true);
            _mine = new FakeBuildingDefinition(new Footprint(2, 2), Cost(wood: 60, stone: 40));
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            var validator = new PlacementValidator(_grid);
            BuildingCostCalculator calculator = CreateCalculator();

            Assert.Throws<ArgumentNullException>(() => new ConstructionService(null, _registry, _wallet, validator, calculator));
            Assert.Throws<ArgumentNullException>(() => new ConstructionService(_grid, null, _wallet, validator, calculator));
            Assert.Throws<ArgumentNullException>(() => new ConstructionService(_grid, _registry, null, validator, calculator));
            Assert.Throws<ArgumentNullException>(() => new ConstructionService(_grid, _registry, _wallet, null, calculator));
            Assert.Throws<ArgumentNullException>(() => new ConstructionService(_grid, _registry, _wallet, validator, null));
        }

        [Test]
        public void ValidatePlacement_EmptyVillage_ReturnsValid()
        {
            Assert.That(_service.ValidatePlacement(_mine, new GridPosition(0, 0)), Is.EqualTo(PlacementStatus.Valid));
        }

        [Test]
        public void ValidatePlacement_UniqueBuildingAlreadyPlaced_ReturnsUniqueAlreadyBuilt()
        {
            _service.PlaceReady(_barracks, new GridPosition(0, 0));

            Assert.That(_service.ValidatePlacement(_barracks, new GridPosition(6, 4)), Is.EqualTo(PlacementStatus.UniqueAlreadyBuilt));
        }

        [Test]
        public void ValidatePlacement_OverAPlacedBuilding_ReturnsOverlapping()
        {
            _service.TryPlace(_mine, new GridPosition(4, 4));

            Assert.That(_service.ValidatePlacement(_mine, new GridPosition(5, 5)), Is.EqualTo(PlacementStatus.Overlapping));
        }

        [Test]
        public void GetConstructionCost_FirstCopy_ReturnsBaseCost()
        {
            ResourceCost cost = _service.GetConstructionCost(_mine);

            Assert.That(cost.Get(ResourceType.Wood), Is.EqualTo(60));
            Assert.That(cost.Get(ResourceType.Stone), Is.EqualTo(40));
        }

        [Test]
        public void GetConstructionCost_ThirdCopyWithOneStillUnderConstruction_Returns150Percent()
        {
            // Doc 03: the third Mina costs 150% of the base cost. A copy under construction still counts.
            _service.PlaceReady(_mine, new GridPosition(0, 0));
            _service.TryPlace(_mine, new GridPosition(2, 0));

            ResourceCost cost = _service.GetConstructionCost(_mine);

            Assert.That(cost.Get(ResourceType.Wood), Is.EqualTo(90));
            Assert.That(cost.Get(ResourceType.Stone), Is.EqualTo(60));
        }

        [Test]
        public void TryPlace_Affordable_ChargesCostOccupiesGridAndAddsBuildingUnderConstruction()
        {
            var origin = new GridPosition(3, 2);

            bool placed = _service.TryPlace(_mine, origin);

            Assert.That(placed, Is.True);
            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(940));
            Assert.That(_wallet.Get(ResourceType.Stone), Is.EqualTo(960));
            Assert.That(_grid.IsOccupied(new GridPosition(3, 2)), Is.True);
            Assert.That(_grid.IsOccupied(new GridPosition(4, 3)), Is.True);
            Assert.That(_registry.Buildings.Count, Is.EqualTo(1));

            Building building = _registry.Buildings[0];
            Assert.That(building.Definition, Is.SameAs(_mine));
            Assert.That(building.Origin, Is.EqualTo(origin));
            Assert.That(building.Status, Is.EqualTo(BuildingStatus.UnderConstruction));
        }

        [Test]
        public void TryPlace_SecondCopy_ChargesTheIncreasedCost()
        {
            _service.TryPlace(_mine, new GridPosition(0, 0));

            _service.TryPlace(_mine, new GridPosition(2, 0));

            // 60 + 75 wood and 40 + 50 stone.
            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(1000 - 60 - 75));
            Assert.That(_wallet.Get(ResourceType.Stone), Is.EqualTo(1000 - 40 - 50));
        }

        [Test]
        public void TryPlace_NotAffordable_ReturnsFalseAndChangesNothing()
        {
            ResourceWallet poorWallet = CreateWallet(wood: 59, stone: 1000);
            ConstructionService service = CreateService(poorWallet);

            bool placed = service.TryPlace(_mine, new GridPosition(0, 0));

            Assert.That(placed, Is.False);
            Assert.That(poorWallet.Get(ResourceType.Wood), Is.EqualTo(59));
            Assert.That(poorWallet.Get(ResourceType.Stone), Is.EqualTo(1000));
            Assert.That(_grid.IsOccupied(new GridPosition(0, 0)), Is.False);
            Assert.That(_registry.Buildings, Is.Empty);
        }

        [Test]
        public void TryPlace_InvalidPosition_ThrowsInvalidOperationAndChangesNothing()
        {
            Assert.Throws<InvalidOperationException>(() => _service.TryPlace(_mine, new GridPosition(13, 0)));
            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(1000));
            Assert.That(_registry.Buildings, Is.Empty);
        }

        [Test]
        public void TryPlace_NullDefinition_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _service.TryPlace(null, new GridPosition(0, 0)));
        }

        [Test]
        public void PlaceReady_ValidPosition_AddsReadyBuildingForFree()
        {
            Building building = _service.PlaceReady(_barracks, new GridPosition(0, 0));

            Assert.That(building.IsReady, Is.True);
            Assert.That(building.Level, Is.EqualTo(Building.FirstLevel));
            Assert.That(_registry.Contains(building), Is.True);
            Assert.That(_grid.IsOccupied(new GridPosition(2, 2)), Is.True);
            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(1000));
        }

        [Test]
        public void PlaceReady_InvalidPosition_ThrowsInvalidOperation()
        {
            _service.PlaceReady(_mine, new GridPosition(0, 0));

            Assert.Throws<InvalidOperationException>(() => _service.PlaceReady(_mine, new GridPosition(1, 1)));
            Assert.That(_registry.Buildings.Count, Is.EqualTo(1));
        }

        [Test]
        public void GetUpgradeCost_ToLevelTwo_ReturnsBaseTimesTwo()
        {
            // Doc 05, T36: the barracks follows the general rule (50 + 40 → 100 + 80).
            Building barracks = _service.PlaceReady(_barracks, new GridPosition(0, 0));

            ResourceCost cost = _service.GetUpgradeCost(barracks);

            Assert.That(cost.Get(ResourceType.Wood), Is.EqualTo(100));
            Assert.That(cost.Get(ResourceType.Stone), Is.EqualTo(80));
        }

        [Test]
        public void GetUpgradeCost_WithSeveralCopies_HasNoCopyIncrease()
        {
            Building first = _service.PlaceReady(_mine, new GridPosition(0, 0));
            _service.PlaceReady(_mine, new GridPosition(2, 0));

            ResourceCost cost = _service.GetUpgradeCost(first);

            Assert.That(cost.Get(ResourceType.Wood), Is.EqualTo(120));
            Assert.That(cost.Get(ResourceType.Stone), Is.EqualTo(80));
        }

        [Test]
        public void GetUpgradeCost_AtMaxLevel_ThrowsInvalidOperation()
        {
            Building building = _service.PlaceReady(_mine, new GridPosition(0, 0));
            CompleteUpgrade(building);
            CompleteUpgrade(building);

            Assert.Throws<InvalidOperationException>(() => _service.GetUpgradeCost(building));
        }

        [Test]
        public void TryUpgrade_Affordable_ChargesCostAndStartsUpgrade()
        {
            Building barracks = _service.PlaceReady(_barracks, new GridPosition(0, 0));

            bool started = _service.TryUpgrade(barracks);

            Assert.That(started, Is.True);
            Assert.That(barracks.Status, Is.EqualTo(BuildingStatus.Upgrading));
            Assert.That(barracks.Level, Is.EqualTo(Building.FirstLevel));
            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(900));
            Assert.That(_wallet.Get(ResourceType.Stone), Is.EqualTo(920));
        }

        [Test]
        public void TryUpgrade_ToLevelThree_ChargesBaseTimesFour()
        {
            // Doc 05, T36: barracks level 3 costs 200 wood + 160 stone.
            Building barracks = _service.PlaceReady(_barracks, new GridPosition(0, 0));
            _service.TryUpgrade(barracks);
            barracks.CompleteWork();

            _service.TryUpgrade(barracks);

            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(1000 - 100 - 200));
            Assert.That(_wallet.Get(ResourceType.Stone), Is.EqualTo(1000 - 80 - 160));
        }

        [Test]
        public void TryUpgrade_NotAffordable_ReturnsFalseAndKeepsBuildingReady()
        {
            ResourceWallet poorWallet = CreateWallet(wood: 100, stone: 79);
            ConstructionService service = CreateService(poorWallet);
            Building barracks = service.PlaceReady(_barracks, new GridPosition(0, 0));

            bool started = service.TryUpgrade(barracks);

            Assert.That(started, Is.False);
            Assert.That(barracks.IsReady, Is.True);
            Assert.That(poorWallet.Get(ResourceType.Wood), Is.EqualTo(100));
        }

        [Test]
        public void TryUpgrade_UnderConstruction_ThrowsInvalidOperationAndChargesNothing()
        {
            _service.TryPlace(_mine, new GridPosition(0, 0));
            Building building = _registry.Buildings[0];
            int woodBefore = _wallet.Get(ResourceType.Wood);

            Assert.Throws<InvalidOperationException>(() => _service.TryUpgrade(building));
            Assert.That(_wallet.Get(ResourceType.Wood), Is.EqualTo(woodBefore));
        }

        [Test]
        public void TryUpgrade_AtMaxLevel_ThrowsInvalidOperation()
        {
            Building building = _service.PlaceReady(_mine, new GridPosition(0, 0));
            CompleteUpgrade(building);
            CompleteUpgrade(building);

            Assert.Throws<InvalidOperationException>(() => _service.TryUpgrade(building));
        }

        [Test]
        public void TryUpgrade_BuildingFromAnotherVillage_ThrowsInvalidOperation()
        {
            Building stranger = Building.CreateReady(_mine, new GridPosition(0, 0));

            Assert.Throws<InvalidOperationException>(() => _service.TryUpgrade(stranger));
        }

        [Test]
        public void TryUpgrade_Null_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _service.TryUpgrade(null));
        }

        private ConstructionService CreateService(IResourceWallet wallet)
        {
            return new ConstructionService(_grid, _registry, wallet, new PlacementValidator(_grid), CreateCalculator());
        }

        private static BuildingCostCalculator CreateCalculator()
        {
            return new BuildingCostCalculator(new FakeBuildingCostSettings(CopyCostIncreasePercent, Level2Multiplier, Level3Multiplier));
        }

        // Simulates the construction phase without the calendar.
        private static void CompleteUpgrade(Building building)
        {
            building.StartUpgrade();
            building.CompleteWork();
        }

        private static ResourceWallet CreateWallet(int wood, int stone)
        {
            return new ResourceWallet(new[]
            {
                new ResourceAmount(ResourceType.Wood, wood),
                new ResourceAmount(ResourceType.Stone, stone)
            });
        }

        private static ResourceCost Cost(int wood, int stone)
        {
            return new ResourceCost(new ResourceAmount(ResourceType.Wood, wood), new ResourceAmount(ResourceType.Stone, stone));
        }
    }
}
