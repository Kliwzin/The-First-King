using System;

namespace TheFirstKing.Domain.Common
{
    /// <summary>
    /// An immutable cell coordinate on a tile grid (village or battle).
    /// Replaces Unity's <c>Vector2Int</c> so the domain does not depend on the engine.
    /// </summary>
    /// <remarks>
    /// X grows to the right and Y grows upwards, matching Unity's world axes,
    /// so the presentation layer can convert without flipping.
    /// </remarks>
    public readonly struct GridPosition : IEquatable<GridPosition>
    {
        /// <summary>
        /// Creates a cell coordinate. Any value is accepted; each grid decides which cells exist.
        /// </summary>
        /// <param name="x">The column.</param>
        /// <param name="y">The row.</param>
        public GridPosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// The column. Grows to the right.
        /// </summary>
        public int X { get; }

        /// <summary>
        /// The row. Grows upwards.
        /// </summary>
        public int Y { get; }

        /// <summary>
        /// The number of king moves between two cells: a diagonal step counts as 1 (Chebyshev distance).
        /// It is the distance used for attack ranges (doc 03).
        /// </summary>
        /// <param name="other">The other cell.</param>
        /// <returns>The larger of the column difference and the row difference. 0 for the same cell.</returns>
        public int ChebyshevDistanceTo(GridPosition other)
        {
            return Math.Max(Math.Abs(X - other.X), Math.Abs(Y - other.Y));
        }

        /// <summary>
        /// Returns <c>true</c> when both operands point to the same cell.
        /// </summary>
        public static bool operator ==(GridPosition left, GridPosition right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Returns <c>true</c> when the operands point to different cells.
        /// </summary>
        public static bool operator !=(GridPosition left, GridPosition right)
        {
            return !left.Equals(right);
        }

        /// <inheritdoc />
        public bool Equals(GridPosition other)
        {
            return X == other.X && Y == other.Y;
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is GridPosition other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}
