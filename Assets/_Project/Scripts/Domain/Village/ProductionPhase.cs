using System;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// Production phase of "Passar o dia": every ready building adds its daily production,
    /// at its current level, to the player's resources, and <see cref="BuildingProduced"/> tells who produced.
    /// </summary>
    /// <remarks>
    /// Region bonuses also belong to this phase, but they are a separate day tickable,
    /// so this class only knows the village buildings.
    /// </remarks>
    public sealed class ProductionPhase : IDayTickable, IVillageProduction
    {
        private readonly IReadOnlyBuildingRegistry _registry;
        private readonly IResourceWallet _wallet;

        /// <summary>
        /// Creates the phase for a village.
        /// </summary>
        /// <param name="registry">The buildings of the village.</param>
        /// <param name="wallet">Where the produced resources go.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is <c>null</c>.</exception>
        public ProductionPhase(IReadOnlyBuildingRegistry registry, IResourceWallet wallet)
        {
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        }

        /// <inheritdoc />
        public event Action<Building> BuildingProduced;

        /// <inheritdoc />
        public DayPhase Phase => DayPhase.Production;

        /// <inheritdoc />
        public void OnDayAdvanced(int newDay)
        {
            foreach (Building building in _registry.Buildings)
            {
                if (!building.IsReady)
                {
                    continue;
                }

                bool produced = false;
                foreach (ResourceAmount amount in building.DailyProduction)
                {
                    _wallet.Add(amount.Type, amount.Amount);
                    produced |= amount.Amount > 0;
                }

                // Buildings that give nothing (the barracks) are left out: there is nothing to collect.
                if (produced)
                {
                    BuildingProduced?.Invoke(building);
                }
            }
        }
    }
}
