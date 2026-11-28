using System;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// The village grid with permission to mark tiles as taken. Used only by the service
    /// that places buildings.
    /// </summary>
    public interface IVillageGrid : IReadOnlyVillageGrid
    {
        /// <summary>
        /// Marks every cell of an area as taken. All or nothing: on failure no cell changes.
        /// Check the area with a placement validator first; a failure here is a programming error.
        /// </summary>
        /// <param name="origin">The bottom-left cell of the area.</param>
        /// <param name="footprint">The size of the area.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when part of the area is outside the grid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when part of the area is already taken.</exception>
        void Occupy(GridPosition origin, Footprint footprint);
    }
}
