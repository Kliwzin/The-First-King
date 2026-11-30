using System;
using System.Collections.Generic;
using TheFirstKing.Data.Common;
using TheFirstKing.Domain.Economy;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// What a building gives at one of its levels (doc 03): daily production and
    /// daily training capacity. A building that does not train keeps the capacity at 0 (T37).
    /// </summary>
    [Serializable]
    public struct BuildingLevelEntry
    {
        [Tooltip("Resources produced per day at this level. Leave empty for a building that produces nothing.")]
        [SerializeField] private ResourceAmountEntry[] _dailyProduction;

        [Tooltip("Troops trained per day at this level. 0 for a building that does not train.")]
        [SerializeField, Min(0)] private int _dailyTrainingCapacity;

        public IReadOnlyList<ResourceAmount> DailyProduction => ResourceAmountEntry.ToDomain(_dailyProduction);

        public int DailyTrainingCapacity => _dailyTrainingCapacity;
    }
}
