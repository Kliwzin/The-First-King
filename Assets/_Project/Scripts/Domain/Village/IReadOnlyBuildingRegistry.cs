using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// Read-only view of the buildings that stand in the village. Used by the day phases
    /// and by whoever only displays the village.
    /// </summary>
    public interface IReadOnlyBuildingRegistry
    {
        /// <summary>
        /// Raised after a building is added. The argument is the new building.
        /// </summary>
        event Action<Building> BuildingAdded;

        /// <summary>
        /// Every building in the village, in the order they were added,
        /// including the ones still under construction.
        /// </summary>
        IReadOnlyList<Building> Buildings { get; }

        /// <summary>
        /// Checks whether a building belongs to this village.
        /// </summary>
        /// <param name="building">The building to look for.</param>
        /// <returns><c>true</c> when the building was added to this registry.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="building"/> is <c>null</c>.</exception>
        bool Contains(Building building);

        /// <summary>
        /// Counts the buildings of a given kind, including the ones still under construction.
        /// </summary>
        /// <param name="definition">The kind of building.</param>
        /// <returns>How many buildings share this definition.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is <c>null</c>.</exception>
        int CountCopies(IBuildingDefinition definition);

        /// <summary>
        /// Finds the building that stands on a cell, such as the one the player clicked.
        /// </summary>
        /// <param name="cell">The cell of the village grid.</param>
        /// <param name="building">The building on that cell, or <c>null</c> when the cell is free.</param>
        /// <returns><c>true</c> when a building stands on the cell.</returns>
        bool TryGetAt(GridPosition cell, out Building building);
    }
}
