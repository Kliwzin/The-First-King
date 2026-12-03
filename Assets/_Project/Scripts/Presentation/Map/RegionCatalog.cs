using System;
using System.Collections.Generic;
using System.Linq;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Map;
using TheFirstKing.Presentation.Common;
using UnityEngine;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// Region catalog made from the region assets listed in the Composition Root.
    /// The reward text is written from the rewards of the asset, so the screen never contradicts what is granted.
    /// </summary>
    public sealed class RegionCatalog : IRegionCatalog
    {
        private readonly RegionDefinitionSO[] _regions;

        public RegionCatalog(IEnumerable<RegionDefinitionSO> regions)
        {
            if (regions == null)
            {
                throw new ArgumentNullException(nameof(regions));
            }

            _regions = regions.ToArray();
            for (int i = 0; i < _regions.Length; i++)
            {
                // Unity's own null check: an empty Inspector slot is not a plain C# null.
                if (_regions[i] == null)
                {
                    throw new ArgumentException($"Region catalog element {i} is empty.", nameof(regions));
                }
            }
        }

        public string GetDisplayName(IRegionDefinition region)
        {
            return Find(region).DisplayName;
        }

        public string GetRewardText(IRegionDefinition region)
        {
            RegionDefinitionSO asset = Find(region);
            var parts = new List<string>();
            foreach (ResourceAmount income in asset.DailyIncome)
            {
                parts.Add(UiText.DailyIncomeReward(income.Type, income.Amount));
            }

            foreach (UnitDefinitionSO unit in asset.UnlockedUnits)
            {
                parts.Add(UiText.UnitUnlockReward(unit.DisplayName));
            }

            return UiText.RewardList(parts);
        }

        public Vector2 GetMapPosition(IRegionDefinition region)
        {
            return Find(region).MapPosition;
        }

        public Vector2Int GetMapPixel(IRegionDefinition region)
        {
            return Find(region).MapPixel;
        }

        private RegionDefinitionSO Find(IRegionDefinition region)
        {
            if (region == null)
            {
                throw new ArgumentNullException(nameof(region));
            }

            foreach (RegionDefinitionSO candidate in _regions)
            {
                if (ReferenceEquals(candidate, region))
                {
                    return candidate;
                }
            }

            throw new ArgumentException($"Region '{region}' is not in the region catalog (GameInstaller → Regions).", nameof(region));
        }
    }
}
