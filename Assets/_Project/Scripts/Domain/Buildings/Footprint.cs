using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Buildings
{
    /// <summary>
    /// The rectangular area a building occupies on the village grid, in tiles.
    /// Buildings have a fixed size and are never rotated.
    /// </summary>
    public readonly struct Footprint : IEquatable<Footprint>
    {
        /// <summary>
        /// Creates a footprint.
        /// </summary>
        /// <param name="width">Number of columns. Must be at least 1.</param>
        /// <param name="height">Number of rows. Must be at least 1.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when a dimension is less than 1.</exception>
        public Footprint(int width, int height)
        {
            if (width < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(width), width, "A footprint must be at least one tile wide.");
            }

            if (height < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(height), height, "A footprint must be at least one tile high.");
            }

            Width = width;
            Height = height;
        }

        /// <summary>
        /// Number of columns the building occupies.
        /// </summary>
        public int Width { get; }

        /// <summary>
        /// Number of rows the building occupies.
        /// </summary>
        public int Height { get; }

        /// <summary>
        /// Lists every cell covered when the building is placed at <paramref name="origin"/>.
        /// </summary>
        /// <param name="origin">The bottom-left cell of the building (lowest X and lowest Y).</param>
        /// <returns><see cref="Width"/> × <see cref="Height"/> cells, row by row from the bottom.</returns>
        /// <exception cref="InvalidOperationException">Thrown when called on a default-constructed footprint.</exception>
        public IEnumerable<GridPosition> GetCells(GridPosition origin)
        {
            EnsureCreatedWithSize();
            return EnumerateCells(origin, Width, Height);
        }

        /// <summary>
        /// Tells whether a building placed at <paramref name="origin"/> covers <paramref name="cell"/>.
        /// </summary>
        /// <param name="origin">The bottom-left cell of the building (lowest X and lowest Y).</param>
        /// <param name="cell">The cell to check.</param>
        /// <returns><c>true</c> when the cell is inside the area.</returns>
        /// <exception cref="InvalidOperationException">Thrown when called on a default-constructed footprint.</exception>
        public bool Covers(GridPosition origin, GridPosition cell)
        {
            EnsureCreatedWithSize();
            return cell.X >= origin.X && cell.X < origin.X + Width
                && cell.Y >= origin.Y && cell.Y < origin.Y + Height;
        }

        /// <summary>
        /// Returns <c>true</c> when both operands have the same size.
        /// </summary>
        public static bool operator ==(Footprint left, Footprint right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Returns <c>true</c> when the operands differ in size.
        /// </summary>
        public static bool operator !=(Footprint left, Footprint right)
        {
            return !left.Equals(right);
        }

        /// <inheritdoc />
        public bool Equals(Footprint other)
        {
            return Width == other.Width && Height == other.Height;
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is Footprint other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(Width, Height);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return $"{Width}x{Height}";
        }

        private void EnsureCreatedWithSize()
        {
            // default(Footprint) skips the constructor and has a 0×0 size, which would silently cover nothing.
            if (Width < 1 || Height < 1)
            {
                throw new InvalidOperationException("This footprint was not created with a size.");
            }
        }

        // Separate iterator so the guard in GetCells runs immediately, not on the first MoveNext.
        private static IEnumerable<GridPosition> EnumerateCells(GridPosition origin, int width, int height)
        {
            for (int row = 0; row < height; row++)
            {
                for (int column = 0; column < width; column++)
                {
                    yield return new GridPosition(origin.X + column, origin.Y + row);
                }
            }
        }
    }
}
