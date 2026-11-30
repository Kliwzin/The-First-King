using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Map;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// One of the 11 regions of the map (GDD §5). The asset itself is the region.
    /// The name, the reward text and the position on the map are for the screen and stay outside <see cref="IRegionDefinition"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "RegionDefinition", menuName = "The First King/Region Definition")]
    public sealed class RegionDefinitionSO : ScriptableObject, IRegionDefinition
    {
        [Header("Display")]
        [Tooltip("Name shown to the player.")]
        [SerializeField] private string _displayName;

        [Tooltip("What the region gives, as shown to the player (e.g. \"+10 Madeira/dia\"). Empty = nothing. " +
                 "The rewards themselves are applied from Day 5 (02/12).")]
        [SerializeField] private string _rewardText;

        [Tooltip("Centre of the region's placeholder on the map, in pixels of the 640×360 reference screen, " +
                 "from the centre of the map area. X grows to the right, Y grows up.")]
        [SerializeField] private Vector2 _mapPosition;

        [Header("Map")]
        [Tooltip("Regions that share a border with this one (GDD §5). Each neighbour must list this region back.")]
        [SerializeField] private RegionDefinitionSO[] _neighbours = Array.Empty<RegionDefinitionSO>();

        [Header("Garrison")]
        [Tooltip("The Moors that defend the region, each on a tile of columns 7 to 9. Empty only for the starting region.")]
        [SerializeField] private GarrisonEntry[] _garrison = Array.Empty<GarrisonEntry>();

        public string DisplayName => _displayName;

        public string RewardText => _rewardText;

        public Vector2 MapPosition => _mapPosition;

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

        /// <inheritdoc />
        /// <remarks>Empty until the concrete rewards arrive (Day 5, 02/12); <see cref="RewardText"/> already shows them.</remarks>
        public IReadOnlyList<IRegionReward> Rewards => Array.Empty<IRegionReward>();
    }
}
