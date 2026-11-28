using System;
using TheFirstKing.Domain.Buildings;

namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// The village's building list with permission to add buildings. Used only by the
    /// service that places buildings.
    /// </summary>
    public interface IBuildingRegistry : IReadOnlyBuildingRegistry
    {
        /// <summary>
        /// Adds a building to the village and raises <see cref="IReadOnlyBuildingRegistry.BuildingAdded"/>.
        /// </summary>
        /// <param name="building">The building to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="building"/> is <c>null</c>.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the building was already added.</exception>
        void Add(Building building);
    }
}
