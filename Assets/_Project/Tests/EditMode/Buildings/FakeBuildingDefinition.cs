using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Tests.EditMode.Buildings
{
    /// <summary>
    /// Hand-written fake: a building definition whose data each test sets directly.
    /// Also used by the Village tests.
    /// </summary>
    internal sealed class FakeBuildingDefinition : IBuildingDefinition
    {
        private const int DefaultMaxLevel = 3;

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

        public IReadOnlyList<ResourceAmount> GetDailyProduction(int level)
        {
            if (level < Building.FirstLevel || level > MaxLevel)
            {
                throw new ArgumentOutOfRangeException(nameof(level), level, "Level outside the valid range.");
            }

            return Array.Empty<ResourceAmount>();
        }
    }
}
