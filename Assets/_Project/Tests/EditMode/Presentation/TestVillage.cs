using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Tests.EditMode.Buildings;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Test helper: a real village (wallet, 14×8 grid, registry, construction service) with two
    /// fake building kinds and a fake catalog. Numbers from doc 03 are used as examples.
    /// </summary>
    internal sealed class TestVillage
    {
        public static readonly Color FarmColor = new Color(0.9f, 0.8f, 0.2f);
        public static readonly Color BarracksColor = new Color(0.7f, 0.2f, 0.2f);

        public TestVillage(int wood = 150, int stone = 100, int food = 120, int gold = 80)
        {
            Wallet = new ResourceWallet(new[]
            {
                new ResourceAmount(ResourceType.Wood, wood),
                new ResourceAmount(ResourceType.Stone, stone),
                new ResourceAmount(ResourceType.Food, food),
                new ResourceAmount(ResourceType.Gold, gold)
            });
            Grid = new VillageGrid(14, 8);
            Registry = new BuildingRegistry();
            ConstructionService = new ConstructionService(
                Grid,
                Registry,
                Wallet,
                new PlacementValidator(Grid),
                new BuildingCostCalculator(new FakeBuildingCostSettings(25, 2, 4)));

            Farm = new FakeBuildingDefinition(
                    new Footprint(2, 2),
                    new ResourceCost(new ResourceAmount(ResourceType.Wood, 40), new ResourceAmount(ResourceType.Stone, 10)))
                .WithDailyProduction(1, new ResourceAmount(ResourceType.Food, 25))
                .WithDailyProduction(2, new ResourceAmount(ResourceType.Food, 40))
                .WithDailyProduction(3, new ResourceAmount(ResourceType.Food, 60));

            Barracks = new FakeBuildingDefinition(
                    new Footprint(3, 3),
                    new ResourceCost(new ResourceAmount(ResourceType.Wood, 50), new ResourceAmount(ResourceType.Stone, 40)),
                    isUnique: true)
                .WithDailyTrainingCapacity(1, 3)
                .WithDailyTrainingCapacity(2, 5)
                .WithDailyTrainingCapacity(3, 8);

            Catalog = new FakeBuildingCatalog()
                .Add(Farm, "Fazenda", FarmColor)
                .Add(Barracks, "Quartel", BarracksColor);
        }

        public ResourceWallet Wallet { get; }

        public VillageGrid Grid { get; }

        public BuildingRegistry Registry { get; }

        public ConstructionService ConstructionService { get; }

        public FakeBuildingDefinition Farm { get; }

        public FakeBuildingDefinition Barracks { get; }

        public FakeBuildingCatalog Catalog { get; }
    }
}
