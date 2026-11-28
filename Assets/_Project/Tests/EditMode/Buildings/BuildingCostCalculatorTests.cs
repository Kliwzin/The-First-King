using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Tests.EditMode.Buildings
{
    /// <summary>
    /// Uses the building costs and pricing rules of doc 03 (+25% per copy, level 2 = ×2, level 3 = ×4).
    /// </summary>
    public sealed class BuildingCostCalculatorTests
    {
        private const int CopyCostIncreasePercent = 25;
        private const int LevelTwoMultiplier = 2;
        private const int LevelThreeMultiplier = 4;

        private BuildingCostCalculator _calculator;

        [SetUp]
        public void SetUp()
        {
            var settings = new FakeBuildingCostSettings(CopyCostIncreasePercent, LevelTwoMultiplier, LevelThreeMultiplier);
            _calculator = new BuildingCostCalculator(settings);
        }

        [Test]
        public void Constructor_NullSettings_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BuildingCostCalculator(null));
        }

        [Test]
        public void GetConstructionCost_NullDefinition_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _calculator.GetConstructionCost(null, 0));
        }

        [Test]
        public void GetConstructionCost_NegativeCopies_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.GetConstructionCost(CreateLumberMill(), -1));
        }

        [Test]
        public void GetConstructionCost_NoExistingCopies_ReturnsBaseCost()
        {
            ResourceCost cost = _calculator.GetConstructionCost(CreateLumberMill(), 0);

            Assert.That(cost.Get(ResourceType.Wood), Is.EqualTo(40));
            Assert.That(cost.Get(ResourceType.Stone), Is.EqualTo(20));
        }

        [Test]
        public void GetConstructionCost_OneExistingCopy_AddsTwentyFivePercent()
        {
            ResourceCost cost = _calculator.GetConstructionCost(CreateLumberMill(), 1);

            Assert.That(cost.Get(ResourceType.Wood), Is.EqualTo(50));
            Assert.That(cost.Get(ResourceType.Stone), Is.EqualTo(25));
        }

        [Test]
        public void GetConstructionCost_ThirdMine_CostsOneHundredFiftyPercent()
        {
            // Doc 03 example: the third Mine has two existing copies, so it costs 150% of the base.
            ResourceCost cost = _calculator.GetConstructionCost(CreateMine(), 2);

            Assert.That(cost.Get(ResourceType.Wood), Is.EqualTo(90));
            Assert.That(cost.Get(ResourceType.Stone), Is.EqualTo(60));
        }

        [Test]
        public void GetConstructionCost_FractionalResult_RoundsUp()
        {
            // Quarry: 50 Wood × 125% = 62.5. Farm: 10 Stone × 125% = 12.5.
            ResourceCost quarryCost = _calculator.GetConstructionCost(CreateQuarry(), 1);
            ResourceCost farmCost = _calculator.GetConstructionCost(CreateFarm(), 1);

            Assert.That(quarryCost.Get(ResourceType.Wood), Is.EqualTo(63));
            Assert.That(farmCost.Get(ResourceType.Stone), Is.EqualTo(13));
        }

        [Test]
        public void GetUpgradeCost_NullDefinition_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => _calculator.GetUpgradeCost(null, 2));
        }

        [TestCase(1)]
        [TestCase(0)]
        [TestCase(4)]
        public void GetUpgradeCost_TargetLevelOutsideRange_ThrowsArgumentOutOfRange(int targetLevel)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.GetUpgradeCost(CreateMine(), targetLevel));
        }

        [Test]
        public void GetUpgradeCost_LevelTwo_DoublesBaseCost()
        {
            ResourceCost cost = _calculator.GetUpgradeCost(CreateMine(), 2);

            Assert.That(cost.Get(ResourceType.Wood), Is.EqualTo(120));
            Assert.That(cost.Get(ResourceType.Stone), Is.EqualTo(80));
        }

        [Test]
        public void GetUpgradeCost_LevelThree_QuadruplesBaseCost()
        {
            ResourceCost cost = _calculator.GetUpgradeCost(CreateMine(), 3);

            Assert.That(cost.Get(ResourceType.Wood), Is.EqualTo(240));
            Assert.That(cost.Get(ResourceType.Stone), Is.EqualTo(160));
        }

        private static FakeBuildingDefinition CreateLumberMill()
        {
            return CreateTwoByTwo(woodCost: 40, stoneCost: 20);
        }

        private static FakeBuildingDefinition CreateQuarry()
        {
            return CreateTwoByTwo(woodCost: 50, stoneCost: 0);
        }

        private static FakeBuildingDefinition CreateFarm()
        {
            return CreateTwoByTwo(woodCost: 40, stoneCost: 10);
        }

        private static FakeBuildingDefinition CreateMine()
        {
            return CreateTwoByTwo(woodCost: 60, stoneCost: 40);
        }

        private static FakeBuildingDefinition CreateTwoByTwo(int woodCost, int stoneCost)
        {
            var baseCost = new ResourceCost(
                new ResourceAmount(ResourceType.Wood, woodCost),
                new ResourceAmount(ResourceType.Stone, stoneCost));

            return new FakeBuildingDefinition(new Footprint(2, 2), baseCost);
        }
    }
}
