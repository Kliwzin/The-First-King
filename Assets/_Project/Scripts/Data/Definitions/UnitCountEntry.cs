using System;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// A number of troops of one kind, such as the troops in the reserve at the start (doc 03).
    /// </summary>
    [Serializable]
    public struct UnitCountEntry
    {
        [SerializeField] private UnitDefinitionSO _unit;
        [SerializeField, Min(0)] private int _count;

        public UnitDefinitionSO Unit => _unit;

        public int Count => _count;
    }
}
