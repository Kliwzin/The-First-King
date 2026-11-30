using System;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// One soldier of a garrison and its tile on the battle grid (doc 03: "posições definidas à mão").
    /// Used by the test battle now and by the region definitions later.
    /// </summary>
    [Serializable]
    public struct GarrisonEntry
    {
        [SerializeField] private UnitDefinitionSO _unit;

        [Tooltip("Tile on the battle grid. X grows to the right, Y grows up; the garrison stands on the rightmost columns (7 to 9).")]
        [SerializeField] private Vector2Int _position;

        public UnitDefinitionSO Unit => _unit;

        public GridPosition Position => new GridPosition(_position.x, _position.y);

        /// <summary>
        /// The domain version of this entry. Check <see cref="Unit"/> with Unity's <c>==</c> first:
        /// an empty Inspector slot is not a plain C# null and would slip through.
        /// </summary>
        public UnitPlacement ToDomain()
        {
            return new UnitPlacement(_unit, Position);
        }
    }
}
