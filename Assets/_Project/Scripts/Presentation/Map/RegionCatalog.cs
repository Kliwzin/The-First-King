using System;
using System.Collections.Generic;
using System.Linq;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Map;
using UnityEngine;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// Region catalog made from the region assets listed in the Composition Root.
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
            return Find(region).RewardText ?? string.Empty;
        }

        public Vector2 GetMapPosition(IRegionDefinition region)
        {
            return Find(region).MapPosition;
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
