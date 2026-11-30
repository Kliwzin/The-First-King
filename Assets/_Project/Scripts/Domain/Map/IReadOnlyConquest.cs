using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// Read-only view of who owns each region. Used by whoever only displays the map or checks for victory.
    /// </summary>
    public interface IReadOnlyConquest
    {
        /// <summary>
        /// Raised after a region becomes the player's. The argument is the conquered region.
        /// </summary>
        event Action<IRegionDefinition> RegionConquered;

        /// <summary>
        /// Every region of the map, in display order.
        /// </summary>
        IReadOnlyList<IRegionDefinition> Regions { get; }

        /// <summary>
        /// The player's regions: the starting region first, then the conquered ones in the order they fell.
        /// </summary>
        IReadOnlyList<IRegionDefinition> OwnedRegions { get; }

        /// <summary>
        /// <c>true</c> when every region of the map is the player's (the campaign is won — T10).
        /// </summary>
        bool AreAllOwned { get; }

        /// <summary>
        /// Tells whether a region is the player's.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="region"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the region is not on the map.</exception>
        bool IsOwned(IRegionDefinition region);

        /// <summary>
        /// Tells whether a region can be attacked: an enemy region next to one of the player's (T13).
        /// Check this before starting a battle or calling <see cref="ConquestService.Conquer"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="region"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the region is not on the map.</exception>
        bool CanAttack(IRegionDefinition region);

        /// <summary>
        /// Tells how a region stands for the player: owned, attackable or locked.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="region"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the region is not on the map.</exception>
        RegionStatus GetStatus(IRegionDefinition region);
    }
}
