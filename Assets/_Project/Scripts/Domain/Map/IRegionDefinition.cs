using System.Collections.Generic;
using TheFirstKing.Domain.Combat;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// The fixed data of one of the 11 regions of the map (GDD §5): its neighbours, its garrison
    /// and what it gives once conquered.
    /// </summary>
    /// <remarks>
    /// Declared in the Domain and implemented by a ScriptableObject in the Data layer.
    /// As with buildings and troops, the definition itself identifies the region: there is no
    /// region enum, so the map can change without touching code. The name, the art and the reward
    /// text are for the screen and stay outside this interface.
    /// </remarks>
    public interface IRegionDefinition
    {
        /// <summary>
        /// The regions that share a border with this one (GDD §5). Neighbours must list each other;
        /// <see cref="RegionGraph"/> checks it.
        /// </summary>
        IReadOnlyList<IRegionDefinition> Neighbours { get; }

        /// <summary>
        /// The soldiers that defend the region, each on a tile of the defender zone of the battle grid.
        /// Every battle against the region starts from this list, so a region that wins a battle
        /// is back at full strength for the next one. Empty only for the starting region, which is never attacked.
        /// </summary>
        IReadOnlyList<UnitPlacement> Garrison { get; }

        /// <summary>
        /// What the player gets when the region is conquered. Empty when it gives nothing (Guimarães, Beja). Never null.
        /// </summary>
        IReadOnlyList<IRegionReward> Rewards { get; }
    }
}
