using System;
using System.Collections.Generic;
using TheFirstKing.Data.Common;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Map;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// One of the 11 regions of the map (GDD §5). The asset itself is the region.
    /// The name and the position on the map are for the screen and stay outside <see cref="IRegionDefinition"/>.
    /// The rewards are two lists (daily income and unlocked troops), turned into <see cref="IRegionReward"/> for the domain (T75).
    /// </summary>
    [CreateAssetMenu(fileName = "RegionDefinition", menuName = "The First King/Region Definition")]
    public sealed class RegionDefinitionSO : ScriptableObject, IRegionDefinition
    {
        [Header("Display")]
        [Tooltip("Name shown to the player.")]
        [SerializeField] private string _displayName;

        [Tooltip("Centre of the region's placeholder button (used only while the map has no picture) on the map, in pixels of the 640×360 reference screen, " +
                 "from the centre of the map area. X grows to the right, Y grows up.")]
        [SerializeField] private Vector2 _mapPosition;

        [Tooltip("Where the region's marker stands on the map picture (Map Art): the pixel, counted from the top-left corner " +
                 "of the picture, as an image editor shows it. Written by The First King → Art → Import Art Tables (RegionArt.csv).")]
        [SerializeField] private Vector2Int _mapPixel;

        [Header("Map")]
        [Tooltip("Regions that share a border with this one (GDD §5). Each neighbour must list this region back.")]
        [SerializeField] private RegionDefinitionSO[] _neighbours = Array.Empty<RegionDefinitionSO>();

        [Header("Garrison")]
        [Tooltip("The Moors that defend the region, each on a tile of columns 7 to 9. Empty only for the starting region.")]
        [SerializeField] private GarrisonEntry[] _garrison = Array.Empty<GarrisonEntry>();

        [Header("Rewards")]
        [Tooltip("Resources added to every day once the region is conquered (GDD §5: Bragança +10 Wood). " +
                 "Each amount must be at least 1. Empty = none.")]
        [SerializeField] private ResourceAmountEntry[] _dailyIncome = Array.Empty<ResourceAmountEntry>();

        [Tooltip("Troops the barracks can train once the region is conquered (GDD §5: Coimbra → Cavaleiro). Empty = none.")]
        [SerializeField] private UnitDefinitionSO[] _unlockedUnits = Array.Empty<UnitDefinitionSO>();

        public string DisplayName => _displayName;

        public Vector2 MapPosition => _mapPosition;

        /// <summary>Pixel of the map picture where the region's marker stands, from the top-left corner of the picture.</summary>
        public Vector2Int MapPixel => _mapPixel;

        /// <inheritdoc />
        public IReadOnlyList<IRegionDefinition> Neighbours
        {
            get
            {
                var neighbours = new IRegionDefinition[_neighbours.Length];
                for (int i = 0; i < _neighbours.Length; i++)
                {
                    // Unity's own null check: an empty Inspector slot is not a plain C# null.
                    if (_neighbours[i] == null)
                    {
                        throw new InvalidOperationException($"{name}: Neighbours element {i} is empty.");
                    }

                    neighbours[i] = _neighbours[i];
                }

                return neighbours;
            }
        }

        /// <inheritdoc />
        public IReadOnlyList<UnitPlacement> Garrison
        {
            get
            {
                // Built on every read: each battle starts from the garrison as it is in the asset.
                var garrison = new UnitPlacement[_garrison.Length];
                for (int i = 0; i < _garrison.Length; i++)
                {
                    if (_garrison[i].Unit == null)
                    {
                        throw new InvalidOperationException($"{name}: Garrison element {i} has no unit.");
                    }

                    garrison[i] = _garrison[i].ToDomain();
                }

                return garrison;
            }
        }

        /// <summary>
        /// The kinds of troop of the garrison, so the battle can show their names.
        /// </summary>
        public IEnumerable<UnitDefinitionSO> GarrisonUnits
        {
            get
            {
                foreach (GarrisonEntry entry in _garrison)
                {
                    if (entry.Unit != null)
                    {
                        yield return entry.Unit;
                    }
                }
            }
        }

        /// <summary>
        /// The daily income of the rewards, checked (at least 1 of each resource).
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when an amount is 0, with the name of the asset.</exception>
        public IReadOnlyList<ResourceAmount> DailyIncome
        {
            get
            {
                ResourceAmount[] incomes = ResourceAmountEntry.ToDomain(_dailyIncome);
                for (int i = 0; i < incomes.Length; i++)
                {
                    if (incomes[i].Amount < 1)
                    {
                        throw new InvalidOperationException($"{name}: Daily Income element {i} gives 0 {incomes[i].Type}.");
                    }
                }

                return incomes;
            }
        }

        /// <summary>
        /// The troops unlocked by the rewards, checked (no empty slot).
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when a slot is empty, with the name of the asset.</exception>
        public IReadOnlyList<UnitDefinitionSO> UnlockedUnits
        {
            get
            {
                if (_unlockedUnits == null)
                {
                    return Array.Empty<UnitDefinitionSO>();
                }

                for (int i = 0; i < _unlockedUnits.Length; i++)
                {
                    // Unity's own null check: an empty Inspector slot is not a plain C# null.
                    if (_unlockedUnits[i] == null)
                    {
                        throw new InvalidOperationException($"{name}: Unlocked Units element {i} is empty.");
                    }
                }

                return _unlockedUnits;
            }
        }

        /// <inheritdoc />
        /// <remarks>The daily incomes first, then the unlocked troops, each in the order of its list.</remarks>
        public IReadOnlyList<IRegionReward> Rewards
        {
            get
            {
                var rewards = new List<IRegionReward>();
                foreach (ResourceAmount income in DailyIncome)
                {
                    rewards.Add(new DailyIncomeReward(income));
                }

                foreach (UnitDefinitionSO unit in UnlockedUnits)
                {
                    rewards.Add(new UnitUnlockReward(unit));
                }

                return rewards;
            }
        }
    }
}
