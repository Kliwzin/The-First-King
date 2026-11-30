using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// Read-only view of the battle grid, for the behaviours (target, movement, attack),
    /// which may look at the board but never move units on it.
    /// </summary>
    /// <remarks>
    /// Cell (0, 0) is the bottom-left corner; X grows to the right and Y grows upwards.
    /// </remarks>
    public interface IReadOnlyBattleGrid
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
        /// Tells whether the cell exists on this grid.
        /// </summary>
        bool IsInside(GridPosition position);

        /// <summary>
        /// Tells whether a unit stands on the cell.
        /// </summary>
        /// <exception cref="System.ArgumentOutOfRangeException">Thrown when the cell is outside the grid.</exception>
        bool IsOccupied(GridPosition position);

        /// <summary>
        /// Finds the unit standing on the cell.
        /// </summary>
        /// <param name="position">The cell to look at.</param>
        /// <param name="unit">The unit on the cell, or <c>null</c>.</param>
        /// <returns><c>true</c> when a unit stands there.</returns>
        /// <exception cref="System.ArgumentOutOfRangeException">Thrown when the cell is outside the grid.</exception>
        bool TryGetUnitAt(GridPosition position, out BattleUnit unit);

        /// <summary>
        /// Tells whether the unit is on the grid. Dead units are taken off.
        /// </summary>
        /// <exception cref="System.ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        bool Contains(BattleUnit unit);
    }
}
