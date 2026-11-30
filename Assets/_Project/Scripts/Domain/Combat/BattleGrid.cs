using System;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// The battle board: which unit stands on which tile, one unit per tile (GDD §11).
    /// It keeps each unit's <see cref="BattleUnit.Position"/> in step with the tile it occupies.
    /// It does not know the rules of the battle.
    /// </summary>
    /// <remarks>
    /// Only the simulation changes the grid; behaviours receive it as <see cref="IReadOnlyBattleGrid"/>.
    /// </remarks>
    public sealed class BattleGrid : IReadOnlyBattleGrid
    {
        private readonly BattleUnit[,] _cells;

        /// <summary>
        /// Creates an empty grid.
        /// </summary>
        /// <param name="width">Number of columns. Must be at least 1.</param>
        /// <param name="height">Number of rows. Must be at least 1.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when a dimension is less than 1.</exception>
        public BattleGrid(int width, int height)
        {
            if (width < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(width), width, "The grid must have at least one column.");
            }

            if (height < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(height), height, "The grid must have at least one row.");
            }

            Width = width;
            Height = height;
            _cells = new BattleUnit[width, height];
        }

        /// <inheritdoc />
        public int Width { get; }

        /// <inheritdoc />
        public int Height { get; }

        /// <inheritdoc />
        public bool IsInside(GridPosition position)
        {
            return position.X >= 0 && position.X < Width
                && position.Y >= 0 && position.Y < Height;
        }

        /// <inheritdoc />
        public bool IsOccupied(GridPosition position)
        {
            EnsureInside(position, nameof(position));
            return _cells[position.X, position.Y] != null;
        }

        /// <inheritdoc />
        public bool TryGetUnitAt(GridPosition position, out BattleUnit unit)
        {
            EnsureInside(position, nameof(position));
            unit = _cells[position.X, position.Y];
            return unit != null;
        }

        /// <inheritdoc />
        public bool Contains(BattleUnit unit)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            return IsInside(unit.Position) && ReferenceEquals(_cells[unit.Position.X, unit.Position.Y], unit);
        }

        /// <summary>
        /// Puts a unit on the tile given by its <see cref="BattleUnit.Position"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the unit's position is outside the grid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the unit is already on the grid or the tile is taken.</exception>
        public void Place(BattleUnit unit)
        {
            if (Contains(unit))
            {
                throw new InvalidOperationException("The unit is already on the grid.");
            }

            EnsureInside(unit.Position, nameof(unit));
            EnsureFree(unit.Position);
            _cells[unit.Position.X, unit.Position.Y] = unit;
        }

        /// <summary>
        /// Moves a unit to another tile and updates its <see cref="BattleUnit.Position"/>.
        /// The grid does not check the distance: walking one tile at a time is a rule of the simulation.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="destination"/> is outside the grid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the unit is not on the grid or the destination is taken.</exception>
        public void Move(BattleUnit unit, GridPosition destination)
        {
            EnsureContains(unit);
            EnsureInside(destination, nameof(destination));
            EnsureFree(destination);

            _cells[unit.Position.X, unit.Position.Y] = null;
            _cells[destination.X, destination.Y] = unit;
            unit.Position = destination;
        }

        /// <summary>
        /// Takes a unit off the grid (when it dies), freeing its tile.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the unit is not on the grid.</exception>
        public void Remove(BattleUnit unit)
        {
            EnsureContains(unit);
            _cells[unit.Position.X, unit.Position.Y] = null;
        }

        private void EnsureContains(BattleUnit unit)
        {
            if (!Contains(unit))
            {
                throw new InvalidOperationException("The unit is not on the grid.");
            }
        }

        private void EnsureInside(GridPosition position, string parameterName)
        {
            if (!IsInside(position))
            {
                throw new ArgumentOutOfRangeException(parameterName, position, "The cell is outside the battle grid.");
            }
        }

        private void EnsureFree(GridPosition position)
        {
            if (_cells[position.X, position.Y] != null)
            {
                throw new InvalidOperationException($"Cell {position} is already taken.");
            }
        }
    }
}
