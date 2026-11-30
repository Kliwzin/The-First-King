using System;
using TheFirstKing.Domain.Common;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// A building the village starts with, already finished, at level 1 (doc 03).
    /// </summary>
    [Serializable]
    public struct StartingBuildingEntry
    {
        [SerializeField] private BuildingDefinitionSO _definition;

        [Tooltip("Bottom-left cell on the village grid. X grows to the right, Y grows up; (0, 0) is the bottom-left tile.")]
        [SerializeField] private Vector2Int _origin;

        public BuildingDefinitionSO Definition => _definition;

        public GridPosition Origin => new GridPosition(_origin.x, _origin.y);
    }
}
