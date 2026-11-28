using System;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Domain.Buildings
{
    /// <summary>
    /// Works out how much it costs to build a new copy of a building or to upgrade one.
    /// It only calculates prices: it does not check or spend the player's resources.
    /// </summary>
    public sealed class BuildingCostCalculator
    {
        // 100 percent: a unit conversion, not a balance number.
        private const int WholePercent = 100;

        private readonly IBuildingCostSettings _settings;

        /// <summary>
        /// Creates a calculator that follows the given pricing rules.
        /// </summary>
        /// <param name="settings">The pricing rules.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="settings"/> is <c>null</c>.</exception>
        public BuildingCostCalculator(IBuildingCostSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>
        /// Returns the price of a new copy: the base cost plus
        /// <see cref="IBuildingCostSettings.CopyCostIncreasePercent"/> for each copy that already exists.
        /// Every resource is rounded up.
        /// </summary>
        /// <param name="definition">The kind of building to build.</param>
        /// <param name="existingCopies">How many buildings of this kind the village already has.</param>
        /// <returns>The construction cost.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="existingCopies"/> is negative.</exception>
        public ResourceCost GetConstructionCost(IBuildingDefinition definition, int existingCopies)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (existingCopies < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(existingCopies), existingCopies, "The number of existing copies cannot be negative.");
            }

            int percent = WholePercent + (_settings.CopyCostIncreasePercent * existingCopies);
            return ScaleByPercentRoundingUp(definition.BaseCost, percent);
        }

        /// <summary>
        /// Returns the price of upgrading a building to <paramref name="targetLevel"/>:
        /// the base cost times the multiplier configured for that level.
        /// The number of copies does not change the upgrade price.
        /// </summary>
        /// <param name="definition">The kind of building to upgrade.</param>
        /// <param name="targetLevel">The level being reached, from the level after
        /// <see cref="Building.FirstLevel"/> to <see cref="IBuildingDefinition.MaxLevel"/>.</param>
        /// <returns>The upgrade cost.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="targetLevel"/> is outside the valid range.</exception>
        public ResourceCost GetUpgradeCost(IBuildingDefinition definition, int targetLevel)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (targetLevel <= Building.FirstLevel || targetLevel > definition.MaxLevel)
            {
                throw new ArgumentOutOfRangeException(nameof(targetLevel), targetLevel, $"The target level must be between {Building.FirstLevel + 1} and {definition.MaxLevel}.");
            }

            int multiplier = _settings.GetUpgradeCostMultiplier(targetLevel);
            return ScaleByPercentRoundingUp(definition.BaseCost, multiplier * WholePercent);
        }

        private static ResourceCost ScaleByPercentRoundingUp(ResourceCost cost, int percent)
        {
            var scaled = new ResourceAmount[cost.Amounts.Count];
            for (int i = 0; i < scaled.Length; i++)
            {
                ResourceAmount amount = cost.Amounts[i];

                // Integer ceiling division: avoids floating-point error (62.5 must become 63, never 62).
                int value = ((amount.Amount * percent) + WholePercent - 1) / WholePercent;
                scaled[i] = new ResourceAmount(amount.Type, value);
            }

            return new ResourceCost(scaled);
        }
    }
}
