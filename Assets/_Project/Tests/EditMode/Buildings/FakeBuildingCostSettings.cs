using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Buildings;

namespace TheFirstKing.Tests.EditMode.Buildings
{
    /// <summary>
    /// Hand-written fake: pricing rules set by each test. The first multiplier is for the
    /// level after <see cref="Building.FirstLevel"/>, the second for the next one, and so on.
    /// </summary>
    internal sealed class FakeBuildingCostSettings : IBuildingCostSettings
    {
        private readonly IReadOnlyList<int> _upgradeMultipliers;

        public FakeBuildingCostSettings(int copyCostIncreasePercent, params int[] upgradeMultipliers)
        {
            CopyCostIncreasePercent = copyCostIncreasePercent;
            _upgradeMultipliers = upgradeMultipliers ?? throw new ArgumentNullException(nameof(upgradeMultipliers));
        }

        public int CopyCostIncreasePercent { get; }

        public int GetUpgradeCostMultiplier(int targetLevel)
        {
            int index = targetLevel - (Building.FirstLevel + 1);
            if (index < 0 || index >= _upgradeMultipliers.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(targetLevel), targetLevel, "No multiplier configured for this level.");
            }

            return _upgradeMultipliers[index];
        }
    }
}
