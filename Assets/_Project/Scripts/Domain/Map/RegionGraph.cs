using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// The map as a graph: which regions exist and which ones share a border (GDD §5).
    /// It only knows the borders; who owns each region is kept by <see cref="ConquestService"/>.
    /// </summary>
    /// <remarks>
    /// The neighbours come from the region definitions and are checked once, when the graph is built:
    /// every neighbour must be on the map, borders must be listed on both sides and the map must be
    /// in one piece, otherwise some region could never be reached. A mistake in the Inspector fails
    /// at startup instead of in the middle of a game.
    /// The neighbour lists are copied, so the graph never changes after it is built.
    /// </remarks>
    public sealed class RegionGraph
    {
        // The constructor parameter, named in the exceptions thrown by the checks.
        private const string RegionsParameter = "regions";

        private readonly IRegionDefinition[] _regions;
        private readonly Dictionary<IRegionDefinition, IReadOnlyList<IRegionDefinition>> _neighbours =
            new Dictionary<IRegionDefinition, IReadOnlyList<IRegionDefinition>>();

        /// <summary>
        /// Builds the graph and checks the borders.
        /// </summary>
        /// <param name="regions">Every region of the map, in display order.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="regions"/> or one of its items is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when there are no regions, a region is repeated, a neighbour list is null or holds a null,
        /// a region is its own neighbour, a neighbour is repeated or not on the map, a border is listed
        /// on one side only, or some region cannot be reached from the others.
        /// </exception>
        public RegionGraph(IEnumerable<IRegionDefinition> regions)
        {
            if (regions == null)
            {
                throw new ArgumentNullException(nameof(regions));
            }

            var regionList = new List<IRegionDefinition>();
            foreach (IRegionDefinition region in regions)
            {
                if (region == null)
                {
                    throw new ArgumentNullException(nameof(regions), "A region in the list is null.");
                }

                if (_neighbours.ContainsKey(region))
                {
                    throw new ArgumentException($"Region '{region}' is on the map twice.", nameof(regions));
                }

                _neighbours.Add(region, null);
                regionList.Add(region);
            }

            if (regionList.Count == 0)
            {
                throw new ArgumentException("The map needs at least one region.", nameof(regions));
            }

            _regions = regionList.ToArray();
            Regions = Array.AsReadOnly(_regions);

            foreach (IRegionDefinition region in _regions)
            {
                _neighbours[region] = CopyNeighbours(region);
            }

            foreach (IRegionDefinition region in _regions)
            {
                EnsureBordersAreMutual(region);
            }

            EnsureConnected();
        }

        /// <summary>
        /// Every region of the map, in the order given.
        /// </summary>
        public IReadOnlyList<IRegionDefinition> Regions { get; }

        /// <summary>
        /// Tells whether a region is on this map.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="region"/> is null.</exception>
        public bool Contains(IRegionDefinition region)
        {
            if (region == null)
            {
                throw new ArgumentNullException(nameof(region));
            }

            return _neighbours.ContainsKey(region);
        }

        /// <summary>
        /// Returns the regions that share a border with a region, in the order of its definition.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="region"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the region is not on this map.</exception>
        public IReadOnlyList<IRegionDefinition> GetNeighbours(IRegionDefinition region)
        {
            EnsureOnMap(region, nameof(region));
            return _neighbours[region];
        }

        /// <summary>
        /// Tells whether two regions share a border. A region is not its own neighbour.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when a region is null.</exception>
        /// <exception cref="ArgumentException">Thrown when a region is not on this map.</exception>
        public bool AreNeighbours(IRegionDefinition first, IRegionDefinition second)
        {
            EnsureOnMap(first, nameof(first));
            EnsureOnMap(second, nameof(second));
            return Lists(_neighbours[first], second);
        }

        private IReadOnlyList<IRegionDefinition> CopyNeighbours(IRegionDefinition region)
        {
            IReadOnlyList<IRegionDefinition> neighbours = region.Neighbours;
            if (neighbours == null)
            {
                throw new ArgumentException($"Region '{region}' has no neighbour list.", RegionsParameter);
            }

            var copy = new List<IRegionDefinition>(neighbours.Count);
            foreach (IRegionDefinition neighbour in neighbours)
            {
                if (neighbour == null)
                {
                    throw new ArgumentException($"Region '{region}' has an empty neighbour.", RegionsParameter);
                }

                if (neighbour == region)
                {
                    throw new ArgumentException($"Region '{region}' lists itself as a neighbour.", RegionsParameter);
                }

                if (!_neighbours.ContainsKey(neighbour))
                {
                    throw new ArgumentException($"Region '{region}' lists '{neighbour}', which is not on the map.", RegionsParameter);
                }

                if (copy.Contains(neighbour))
                {
                    throw new ArgumentException($"Region '{region}' lists '{neighbour}' twice.", RegionsParameter);
                }

                copy.Add(neighbour);
            }

            return copy.AsReadOnly();
        }

        private void EnsureBordersAreMutual(IRegionDefinition region)
        {
            foreach (IRegionDefinition neighbour in _neighbours[region])
            {
                if (!Lists(_neighbours[neighbour], region))
                {
                    throw new ArgumentException(
                        $"Region '{region}' lists '{neighbour}' as a neighbour, but '{neighbour}' does not list '{region}'.",
                        RegionsParameter);
                }
            }
        }

        private void EnsureConnected()
        {
            // Breadth-first walk from the first region: every region must be reached.
            var reached = new HashSet<IRegionDefinition> { _regions[0] };
            var frontier = new Queue<IRegionDefinition>();
            frontier.Enqueue(_regions[0]);

            while (frontier.Count > 0)
            {
                foreach (IRegionDefinition neighbour in _neighbours[frontier.Dequeue()])
                {
                    if (reached.Add(neighbour))
                    {
                        frontier.Enqueue(neighbour);
                    }
                }
            }

            foreach (IRegionDefinition region in _regions)
            {
                if (!reached.Contains(region))
                {
                    throw new ArgumentException($"Region '{region}' cannot be reached from '{_regions[0]}': the map must be in one piece.", RegionsParameter);
                }
            }
        }

        private void EnsureOnMap(IRegionDefinition region, string parameterName)
        {
            if (region == null)
            {
                throw new ArgumentNullException(parameterName);
            }

            if (!_neighbours.ContainsKey(region))
            {
                throw new ArgumentException($"Region '{region}' is not on this map.", parameterName);
            }
        }

        private static bool Lists(IReadOnlyList<IRegionDefinition> neighbours, IRegionDefinition region)
        {
            foreach (IRegionDefinition neighbour in neighbours)
            {
                if (neighbour == region)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
