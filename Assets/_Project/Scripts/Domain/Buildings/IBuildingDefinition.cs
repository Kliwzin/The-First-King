using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Domain.Buildings
{
    /// <summary>
    /// The fixed data of one kind of building (Quartel, Madeireira, ...).
    /// </summary>
    /// <remarks>
    /// Declared in the Domain and implemented by a ScriptableObject in the Data layer.
    /// The definition itself identifies the kind of building: two buildings are of the same
    /// kind when they share the same definition. A new building is therefore a new asset,
    /// with no enum or code to change.
    /// What a level gives (resources per day, troops trained per day) is data of the definition,
    /// so no code ever needs to ask "is this the barracks?".
    /// </remarks>
    public interface IBuildingDefinition
    {
        /// <summary>
        /// The tiles the building occupies on the village grid.
        /// </summary>
        Footprint Footprint { get; }

        /// <summary>
        /// The price of the first copy at level 1. Further copies and upgrades are derived from it.
        /// </summary>
        ResourceCost BaseCost { get; }

        /// <summary>
        /// <c>true</c> when the village can hold at most one building of this kind.
        /// </summary>
        bool IsUnique { get; }

        /// <summary>
        /// The highest level this building can reach. At least <see cref="Building.FirstLevel"/>.
        /// </summary>
        int MaxLevel { get; }

        /// <summary>
        /// Returns what one building of this kind produces per day at a given level.
        /// </summary>
        /// <param name="level">From <see cref="Building.FirstLevel"/> to <see cref="MaxLevel"/>.</param>
        /// <returns>The resources produced per day. Empty for buildings that produce nothing.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="level"/> is outside the valid range.</exception>
        IReadOnlyList<ResourceAmount> GetDailyProduction(int level);

        /// <summary>
        /// Returns how many troops one building of this kind can finish training per day at a given level.
        /// </summary>
        /// <param name="level">From <see cref="Building.FirstLevel"/> to <see cref="MaxLevel"/>.</param>
        /// <returns>The number of troops per day. Zero for buildings that do not train troops.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="level"/> is outside the valid range.</exception>
        int GetDailyTrainingCapacity(int level);
    }
}
