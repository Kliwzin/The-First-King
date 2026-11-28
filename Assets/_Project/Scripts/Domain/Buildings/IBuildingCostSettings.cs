using System;

namespace TheFirstKing.Domain.Buildings
{
    /// <summary>
    /// The pricing rules shared by every building: how much more each new copy costs
    /// and how much each upgrade costs compared to the base cost.
    /// </summary>
    /// <remarks>
    /// Declared in the Domain and implemented by the balance config in the Data layer,
    /// so the percentages and multipliers stay tunable without recompiling.
    /// </remarks>
    public interface IBuildingCostSettings
    {
        /// <summary>
        /// How many percent of the base cost are added for each copy of the same kind
        /// that already exists. Zero or greater.
        /// </summary>
        int CopyCostIncreasePercent { get; }

        /// <summary>
        /// Returns the factor applied to the base cost to upgrade a building to a given level.
        /// </summary>
        /// <param name="targetLevel">The level being reached. Starts at the level after
        /// <see cref="Building.FirstLevel"/>.</param>
        /// <returns>The multiplier. At least 1.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when no multiplier is configured
        /// for <paramref name="targetLevel"/>.</exception>
        int GetUpgradeCostMultiplier(int targetLevel);
    }
}
