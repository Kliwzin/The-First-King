using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// Keeps which regions are the player's and decides which ones can be attacked (GDD §5, T13):
    /// only an enemy region that shares a border with one of the player's.
    /// </summary>
    /// <remarks>
    /// A region only changes owner through a won battle; the enemy never takes regions back
    /// (no counter-attacks, GDD §14). Rewards are not given here: whoever gives them listens to
    /// <see cref="RegionConquered"/>, so a new kind of reward never changes this class.
    /// </remarks>
    public sealed class ConquestService : IReadOnlyConquest
    {
        private readonly RegionGraph _graph;
        private readonly HashSet<IRegionDefinition> _owned = new HashSet<IRegionDefinition>();
        private readonly List<IRegionDefinition> _ownedInOrder = new List<IRegionDefinition>();

        /// <summary>
        /// Starts a campaign where the player owns only the starting region.
        /// </summary>
        /// <param name="graph">The map.</param>
        /// <param name="startingRegion">The region the player owns on day 1 (Guimarães).</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the starting region is not on the map.</exception>
        public ConquestService(RegionGraph graph, IRegionDefinition startingRegion)
        {
            _graph = graph ?? throw new ArgumentNullException(nameof(graph));
            if (startingRegion == null)
            {
                throw new ArgumentNullException(nameof(startingRegion));
            }

            if (!graph.Contains(startingRegion))
            {
                throw new ArgumentException($"The starting region '{startingRegion}' is not on the map.", nameof(startingRegion));
            }

            _owned.Add(startingRegion);
            _ownedInOrder.Add(startingRegion);
            OwnedRegions = _ownedInOrder.AsReadOnly();
        }

        /// <inheritdoc />
        public event Action<IRegionDefinition> RegionConquered;

        /// <inheritdoc />
        public IReadOnlyList<IRegionDefinition> Regions => _graph.Regions;

        /// <inheritdoc />
        public IReadOnlyList<IRegionDefinition> OwnedRegions { get; }

        /// <inheritdoc />
        public bool AreAllOwned => _owned.Count == _graph.Regions.Count;

        /// <inheritdoc />
        public bool IsOwned(IRegionDefinition region)
        {
            EnsureOnMap(region);
            return _owned.Contains(region);
        }

        /// <inheritdoc />
        public bool CanAttack(IRegionDefinition region)
        {
            return GetStatus(region) == RegionStatus.Attackable;
        }

        /// <inheritdoc />
        public RegionStatus GetStatus(IRegionDefinition region)
        {
            if (IsOwned(region))
            {
                return RegionStatus.Owned;
            }

            foreach (IRegionDefinition neighbour in _graph.GetNeighbours(region))
            {
                if (_owned.Contains(neighbour))
                {
                    return RegionStatus.Attackable;
                }
            }

            return RegionStatus.Locked;
        }

        /// <summary>
        /// Makes an attackable region the player's, after a won battle, and raises <see cref="RegionConquered"/>.
        /// The regions next to it become attackable.
        /// </summary>
        /// <param name="region">A region where <see cref="CanAttack"/> is <c>true</c>.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="region"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the region is not on the map.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the region is already the player's or is locked.</exception>
        public void Conquer(IRegionDefinition region)
        {
            RegionStatus status = GetStatus(region);
            if (status != RegionStatus.Attackable)
            {
                throw new InvalidOperationException($"Region '{region}' cannot be conquered: it is {status}.");
            }

            _owned.Add(region);
            _ownedInOrder.Add(region);
            RegionConquered?.Invoke(region);
        }

        private void EnsureOnMap(IRegionDefinition region)
        {
            if (!_graph.Contains(region))
            {
                throw new ArgumentException($"Region '{region}' is not on the map.", nameof(region));
            }
        }
    }
}
