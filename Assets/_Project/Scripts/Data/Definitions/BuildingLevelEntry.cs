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
    /// Each level also has its look on the village grid: the frames of its standing loop.
    /// </summary>
    [Serializable]
    public struct BuildingLevelEntry
    {
        [Tooltip("Resources produced per day at this level. Leave empty for a building that produces nothing.")]
        [SerializeField] private ResourceAmountEntry[] _dailyProduction;

        [Tooltip("Troops trained per day at this level. 0 for a building that does not train.")]
        [SerializeField, Min(0)] private int _dailyTrainingCapacity;

        // Filled by The First King → Art → Import Art Tables (Content/Tables/BuildingArt.csv).
        [Tooltip("The building at this level: its standing loop, element 0 first (one element = it stands still). " +
                 "Empty = the frames of the level below (or the placeholder). The speed is in the Village Board Art.")]
        [SerializeField] private Sprite[] _frames;

        public IReadOnlyList<ResourceAmount> DailyProduction => ResourceAmountEntry.ToDomain(_dailyProduction);

        public int DailyTrainingCapacity => _dailyTrainingCapacity;

        /// <summary>The frames of this level (element 0 = its picture); may be empty or have empty slots.</summary>
        public IReadOnlyList<Sprite> Frames => _frames ?? Array.Empty<Sprite>();
    }
}
