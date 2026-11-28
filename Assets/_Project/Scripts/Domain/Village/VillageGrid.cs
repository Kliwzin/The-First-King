using System;
using System.Linq;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// Tracks which tiles of the village are taken. It only knows tile occupation:
    /// it does not know which building stands where, what it costs or whether it is unique.
    /// </summary>
    /// <remarks>
    /// Cell (0, 0) is the bottom-left corner; X grows to the right and Y grows upwards.
    /// </remarks>
    public sealed class VillageGrid : IVillageGrid
    {
        private readonly bool[,] _occupied;

        /// <summary>
        /// Creates an empty grid.
        /// </summary>
        /// <param name="width">Number of columns. Must be at least 1.</param>
        /// <param name="height">Number of rows. Must be at least 1.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when a dimension is less than 1.</exception>
        public VillageGrid(int width, int height)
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
            _occupied = new bool[width, height];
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
            if (!IsInside(position))
            {
                throw new ArgumentOutOfRangeException(nameof(position), position, "The cell is outside the village grid.");
            }

            return _occupied[position.X, position.Y];
        }

        /// <inheritdoc />
        public void Occupy(GridPosition origin, Footprint footprint)
        {
            GridPosition[] cells = footprint.GetCells(origin).ToArray();

            // Check every cell before changing any, so a failed call leaves the grid untouched.
            foreach (GridPosition cell in cells)
            {
                if (!IsInside(cell))
                {
                    throw new ArgumentOutOfRangeException(nameof(origin), origin, $"A {footprint} area at {origin} does not fit in the village grid.");
                }

                if (_occupied[cell.X, cell.Y])
                {
                    throw new InvalidOperationException($"Cell {cell} is already taken.");
                }
            }

            foreach (GridPosition cell in cells)
            {
                _occupied[cell.X, cell.Y] = true;
            }
        }
    }
}
