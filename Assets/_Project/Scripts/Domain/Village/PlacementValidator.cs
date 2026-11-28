using System;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// Applies the village placement rules: a building must fit inside the grid, must not
    /// cover a taken tile, and a unique building cannot be built twice.
    /// It does not check the price; affordability is the wallet's concern.
    /// </summary>
    public sealed class PlacementValidator
    {
        private readonly IReadOnlyVillageGrid _grid;

        /// <summary>
        /// Creates a validator for a village grid.
        /// </summary>
        /// <param name="grid">The grid to check against. Only read, never changed.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="grid"/> is <c>null</c>.</exception>
        public PlacementValidator(IReadOnlyVillageGrid grid)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
        }

        /// <summary>
        /// Checks whether a new building of a given kind can be placed with its bottom-left
        /// cell at <paramref name="origin"/>.
        /// </summary>
        /// <remarks>
        /// The rules are checked in the order of <see cref="PlacementStatus"/> and the first
        /// broken rule is returned. Uniqueness comes first because no position can fix it.
        /// </remarks>
        /// <param name="definition">The kind of building to place.</param>
        /// <param name="origin">The bottom-left cell where the building would stand.</param>
        /// <param name="existingCopies">How many buildings of this kind the village already has.</param>
        /// <returns><see cref="PlacementStatus.Valid"/>, or the first rule that is broken.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="existingCopies"/> is negative.</exception>
        public PlacementStatus Validate(IBuildingDefinition definition, GridPosition origin, int existingCopies)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (existingCopies < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(existingCopies), existingCopies, "The number of existing copies cannot be negative.");
            }

            if (definition.IsUnique && existingCopies > 0)
            {
                return PlacementStatus.UniqueAlreadyBuilt;
            }

            bool overlaps = false;
            foreach (GridPosition cell in definition.Footprint.GetCells(origin))
            {
                // Out of bounds wins over overlapping, so keep scanning after finding a taken cell.
                if (!_grid.IsInside(cell))
                {
                    return PlacementStatus.OutOfBounds;
                }

                overlaps |= _grid.IsOccupied(cell);
            }

            return overlaps ? PlacementStatus.Overlapping : PlacementStatus.Valid;
        }
    }
}
