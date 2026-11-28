using System;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// Read-only view of the village grid. Used by whoever only needs to check tiles,
    /// such as the placement validator and the placement ghost.
    /// </summary>
    public interface IReadOnlyVillageGrid
    {
        /// <summary>
        /// Number of columns.
        /// </summary>
        int Width { get; }

        /// <summary>
        /// Number of rows.
        /// </summary>
        int Height { get; }

        /// <summary>
        /// Checks whether a cell exists on the grid.
        /// </summary>
        /// <param name="position">The cell to check.</param>
        /// <returns><c>true</c> when the cell is inside the grid.</returns>
        bool IsInside(GridPosition position);

        /// <summary>
        /// Checks whether a building already covers a cell.
        /// </summary>
        /// <param name="position">The cell to check. Must be inside the grid.</param>
        /// <returns><c>true</c> when the cell is taken.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="position"/> is outside the grid.</exception>
        bool IsOccupied(GridPosition position);
    }
}
