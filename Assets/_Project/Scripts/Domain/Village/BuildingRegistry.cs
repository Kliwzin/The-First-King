using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Village
{
    /// <summary>
    /// Keeps the list of buildings that stand in the village. It only stores and looks them up:
    /// it does not know which tiles are free, prices or the placement rules.
    /// </summary>
    public sealed class BuildingRegistry : IBuildingRegistry
    {
        private readonly List<Building> _buildings = new List<Building>();

        /// <inheritdoc />
        public event Action<Building> BuildingAdded;

        /// <inheritdoc />
        public IReadOnlyList<Building> Buildings => _buildings;

        /// <inheritdoc />
        public bool Contains(Building building)
        {
            if (building == null)
            {
                throw new ArgumentNullException(nameof(building));
            }

            return _buildings.Contains(building);
        }

        /// <inheritdoc />
        public int CountCopies(IBuildingDefinition definition)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            int copies = 0;
            foreach (Building building in _buildings)
            {
                // Same kind = same definition instance (doc 05, T32).
                if (ReferenceEquals(building.Definition, definition))
                {
                    copies++;
                }
            }

            return copies;
        }

        /// <inheritdoc />
        public bool TryGetAt(GridPosition cell, out Building building)
        {
            foreach (Building candidate in _buildings)
            {
                if (candidate.Occupies(cell))
                {
                    building = candidate;
                    return true;
                }
            }

            building = null;
            return false;
        }

        /// <inheritdoc />
        public void Add(Building building)
        {
            if (Contains(building))
            {
                throw new InvalidOperationException("The building is already in the village.");
            }

            _buildings.Add(building);
            BuildingAdded?.Invoke(building);
        }
    }
}
