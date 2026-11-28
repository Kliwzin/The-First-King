using System;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// Places new buildings in the village and starts upgrades, charging their price.
    /// It puts together the placement rules, the price rules, the player's resources,
    /// the grid and the building list, and is the only class that counts copies per kind.
    /// </summary>
    /// <remarks>
    /// The expected failure (not enough resources) is reported by the <c>TryX</c> methods
    /// returning <c>false</c>. An invalid position or upgrade is a programming error, because
    /// the UI checks <see cref="ValidatePlacement"/> and <see cref="Building.CanStartUpgrade"/> first.
    /// </remarks>
    public sealed class ConstructionService
    {
        private readonly IVillageGrid _grid;
        private readonly IBuildingRegistry _registry;
        private readonly IResourceWallet _wallet;
        private readonly PlacementValidator _validator;
        private readonly BuildingCostCalculator _costCalculator;

        /// <summary>
        /// Creates the service for a village.
        /// </summary>
        /// <param name="grid">The village grid. Must be the same grid the validator reads.</param>
        /// <param name="registry">The buildings of the village.</param>
        /// <param name="wallet">The player's resources, used to pay.</param>
        /// <param name="validator">The placement rules.</param>
        /// <param name="costCalculator">The price rules.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is <c>null</c>.</exception>
        public ConstructionService(
            IVillageGrid grid,
            IBuildingRegistry registry,
            IResourceWallet wallet,
            PlacementValidator validator,
            BuildingCostCalculator costCalculator)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _costCalculator = costCalculator ?? throw new ArgumentNullException(nameof(costCalculator));
        }

        /// <summary>
        /// Checks whether a new building of a given kind fits at a position, counting the
        /// copies the village already has. Does not look at the price.
        /// </summary>
        /// <param name="definition">The kind of building to place.</param>
        /// <param name="origin">The bottom-left cell where the building would stand.</param>
        /// <returns><see cref="PlacementStatus.Valid"/>, or the first rule that is broken.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
        public PlacementStatus ValidatePlacement(IBuildingDefinition definition, GridPosition origin)
        {
            return _validator.Validate(definition, origin, _registry.CountCopies(definition));
        }

        /// <summary>
        /// Returns the price of the next copy of a kind of building.
        /// </summary>
        /// <param name="definition">The kind of building.</param>
        /// <returns>The base cost plus the increase for every copy that already exists.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
        public ResourceCost GetConstructionCost(IBuildingDefinition definition)
        {
            return _costCalculator.GetConstructionCost(definition, _registry.CountCopies(definition));
        }

        /// <summary>
        /// Returns the price of upgrading a building to its next level.
        /// </summary>
        /// <param name="building">The building to upgrade. Must be below its maximum level.</param>
        /// <returns>The upgrade cost.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="building"/> is <c>null</c>.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the building is at its maximum level.</exception>
        public ResourceCost GetUpgradeCost(Building building)
        {
            if (building == null)
            {
                throw new ArgumentNullException(nameof(building));
            }

            if (building.IsMaxLevel)
            {
                throw new InvalidOperationException("A building at its maximum level has no upgrade cost.");
            }

            return _costCalculator.GetUpgradeCost(building.Definition, building.Level + 1);
        }

        /// <summary>
        /// Pays for a new building and starts its construction. It will be ready when the next day starts.
        /// </summary>
        /// <param name="definition">The kind of building to place.</param>
        /// <param name="origin">The bottom-left cell where the building will stand.
        /// Must pass <see cref="ValidatePlacement"/>.</param>
        /// <returns><c>true</c> when the building was placed; <c>false</c> when the player cannot
        /// afford it, in which case nothing changes.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the position is not valid.</exception>
        public bool TryPlace(IBuildingDefinition definition, GridPosition origin)
        {
            EnsureValidPlacement(definition, origin);

            // Paying first: if the player cannot afford it, the grid and the list stay untouched.
            if (!_wallet.TrySpend(GetConstructionCost(definition)))
            {
                return false;
            }

            AddToVillage(Building.CreateUnderConstruction(definition, origin));
            return true;
        }

        /// <summary>
        /// Adds a finished building for free, such as the buildings the village starts with.
        /// </summary>
        /// <param name="definition">The kind of building.</param>
        /// <param name="origin">The bottom-left cell where the building stands.
        /// Must pass <see cref="ValidatePlacement"/>.</param>
        /// <returns>The new building, already ready at level 1.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the position is not valid.</exception>
        public Building PlaceReady(IBuildingDefinition definition, GridPosition origin)
        {
            EnsureValidPlacement(definition, origin);

            Building building = Building.CreateReady(definition, origin);
            AddToVillage(building);
            return building;
        }

        /// <summary>
        /// Pays for an upgrade and starts it. The level rises when the next day starts.
        /// </summary>
        /// <param name="building">A building of this village whose
        /// <see cref="Building.CanStartUpgrade"/> is <c>true</c>.</param>
        /// <returns><c>true</c> when the upgrade started; <c>false</c> when the player cannot
        /// afford it, in which case nothing changes.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="building"/> is <c>null</c>.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the building is not in this village
        /// or cannot start an upgrade now.</exception>
        public bool TryUpgrade(Building building)
        {
            if (building == null)
            {
                throw new ArgumentNullException(nameof(building));
            }

            if (!_registry.Contains(building))
            {
                throw new InvalidOperationException("The building does not belong to this village.");
            }

            if (!building.CanStartUpgrade)
            {
                throw new InvalidOperationException($"The building cannot start an upgrade (status {building.Status}, level {building.Level} of {building.Definition.MaxLevel}).");
            }

            if (!_wallet.TrySpend(GetUpgradeCost(building)))
            {
                return false;
            }

            building.StartUpgrade();
            return true;
        }

        private void EnsureValidPlacement(IBuildingDefinition definition, GridPosition origin)
        {
            PlacementStatus status = ValidatePlacement(definition, origin);
            if (status != PlacementStatus.Valid)
            {
                throw new InvalidOperationException($"A building cannot be placed at {origin}: {status}. Check {nameof(ValidatePlacement)} first.");
            }
        }

        private void AddToVillage(Building building)
        {
            _grid.Occupy(building.Origin, building.Definition.Footprint);
            _registry.Add(building);
        }
    }
}
