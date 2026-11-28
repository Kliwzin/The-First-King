using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Tests.EditMode.Buildings
{
    /// <summary>
    /// Hand-written fake: a building definition whose data each test sets directly.
    /// Production and training capacity start empty and are set per level.
    /// Also used by the Village and Army tests.
    /// </summary>
    internal sealed class FakeBuildingDefinition : IBuildingDefinition
    {
        private const int DefaultMaxLevel = 3;

        private readonly Dictionary<int, IReadOnlyList<ResourceAmount>> _productionByLevel = new Dictionary<int, IReadOnlyList<ResourceAmount>>();
        private readonly Dictionary<int, int> _trainingCapacityByLevel = new Dictionary<int, int>();

        public FakeBuildingDefinition(Footprint footprint, ResourceCost baseCost, bool isUnique = false, int maxLevel = DefaultMaxLevel)
        {
            Footprint = footprint;
            BaseCost = baseCost ?? throw new ArgumentNullException(nameof(baseCost));
            IsUnique = isUnique;
            MaxLevel = maxLevel;
        }

        public Footprint Footprint { get; }

        public ResourceCost BaseCost { get; }

        public bool IsUnique { get; }

        public int MaxLevel { get; }

        public FakeBuildingDefinition WithDailyProduction(int level, params ResourceAmount[] amounts)
        {
            EnsureValidLevel(level);
            _productionByLevel[level] = amounts;
            return this;
        }

        public FakeBuildingDefinition WithDailyTrainingCapacity(int level, int capacity)
        {
            EnsureValidLevel(level);
            _trainingCapacityByLevel[level] = capacity;
            return this;
        }

        public IReadOnlyList<ResourceAmount> GetDailyProduction(int level)
        {
            EnsureValidLevel(level);
            return _productionByLevel.TryGetValue(level, out IReadOnlyList<ResourceAmount> amounts) ? amounts : Array.Empty<ResourceAmount>();
        }

        public int GetDailyTrainingCapacity(int level)
        {
            EnsureValidLevel(level);
            return _trainingCapacityByLevel.TryGetValue(level, out int capacity) ? capacity : 0;
        }

        private void EnsureValidLevel(int level)
        {
            if (level < Building.FirstLevel || level > MaxLevel)
            {
                throw new ArgumentOutOfRangeException(nameof(level), level, "Level outside the valid range.");
            }
        }
    }
}
