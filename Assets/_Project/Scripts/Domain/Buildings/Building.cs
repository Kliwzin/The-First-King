using System;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Buildings
{
    /// <summary>
    /// A building placed in the village: its kind, where it stands and its current level.
    /// </summary>
    public sealed class Building
    {
        /// <summary>
        /// The level of a newly built building.
        /// </summary>
        public const int FirstLevel = 1;

        /// <summary>
        /// Creates a building at <see cref="FirstLevel"/>.
        /// </summary>
        /// <param name="definition">The kind of building.</param>
        /// <param name="origin">The bottom-left cell it occupies on the village grid.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
        public Building(IBuildingDefinition definition, GridPosition origin)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Origin = origin;
            Level = FirstLevel;
        }

        /// <summary>
        /// The kind of building.
        /// </summary>
        public IBuildingDefinition Definition { get; }

        /// <summary>
        /// The bottom-left cell the building occupies on the village grid.
        /// </summary>
        public GridPosition Origin { get; }

        /// <summary>
        /// The current level, from <see cref="FirstLevel"/> to the definition's maximum level.
        /// </summary>
        public int Level { get; private set; }

        /// <summary>
        /// <c>true</c> when the building cannot be upgraded any further.
        /// </summary>
        public bool IsMaxLevel => Level >= Definition.MaxLevel;

        /// <summary>
        /// Raises the level by one. Paying for the upgrade is the caller's responsibility.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when the building is already at its maximum level.</exception>
        public void IncreaseLevel()
        {
            if (IsMaxLevel)
            {
                throw new InvalidOperationException($"The building is already at its maximum level ({Definition.MaxLevel}).");
            }

            Level++;
        }
    }
}
