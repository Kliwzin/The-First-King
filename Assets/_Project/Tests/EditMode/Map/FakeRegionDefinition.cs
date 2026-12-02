using System.Collections.Generic;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Map;

namespace TheFirstKing.Tests.EditMode.Map
{
    /// <summary>
    /// Hand-written fake: a region definition whose neighbours, garrison and rewards each test sets directly.
    /// The name is only used in messages (like the asset name of a real definition).
    /// </summary>
    internal sealed class FakeRegionDefinition : IRegionDefinition
    {
        private readonly string _name;
        private readonly List<IRegionDefinition> _neighbours = new List<IRegionDefinition>();
        private readonly List<UnitPlacement> _garrison = new List<UnitPlacement>();
        private readonly List<IRegionReward> _rewards = new List<IRegionReward>();
        private bool _hasNoNeighbourList;

        public FakeRegionDefinition(string name = "Fake region")
        {
            _name = name;
        }

        public IReadOnlyList<IRegionDefinition> Neighbours => _hasNoNeighbourList ? null : _neighbours;

        public IReadOnlyList<UnitPlacement> Garrison => _garrison;

        public IReadOnlyList<IRegionReward> Rewards => _rewards;

        public FakeRegionDefinition WithNeighbours(params IRegionDefinition[] neighbours)
        {
            _neighbours.AddRange(neighbours);
            return this;
        }

        public FakeRegionDefinition WithGarrison(params UnitPlacement[] garrison)
        {
            _garrison.AddRange(garrison);
            return this;
        }

        public FakeRegionDefinition WithRewards(params IRegionReward[] rewards)
        {
            _rewards.AddRange(rewards);
            return this;
        }

        public FakeRegionDefinition WithoutNeighbourList()
        {
            _hasNoNeighbourList = true;
            return this;
        }

        /// <summary>
        /// Makes two regions list each other.
        /// </summary>
        public static void Link(FakeRegionDefinition first, FakeRegionDefinition second)
        {
            first.WithNeighbours(second);
            second.WithNeighbours(first);
        }

        public override string ToString()
        {
            return _name;
        }
    }
}
