using System;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// A kind of troop on a tile of the battle grid, before the battle starts:
    /// a troop the player deployed, or a soldier of a region's garrison.
    /// </summary>
    /// <remarks>
    /// Immutable. Moving a deployed troop replaces its placement with a new one.
    /// </remarks>
    public readonly struct UnitPlacement
    {
        /// <summary>
        /// Creates a placement.
        /// </summary>
        /// <param name="unit">The kind of troop.</param>
        /// <param name="position">The tile.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        public UnitPlacement(IUnitDefinition unit, GridPosition position)
        {
            Unit = unit ?? throw new ArgumentNullException(nameof(unit));
            Position = position;
        }

        /// <summary>
        /// The kind of troop.
        /// </summary>
        public IUnitDefinition Unit { get; }

        /// <summary>
        /// The tile.
        /// </summary>
        public GridPosition Position { get; }

        /// <inheritdoc />
        public override string ToString()
        {
            return $"{Unit} at {Position}";
        }
    }
}
