using System.Collections.Generic;
using TheFirstKing.Domain.Map;
using TheFirstKing.Presentation.Map;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: names each region after its <c>ToString()</c> (the name of a <c>FakeRegionDefinition</c>),
    /// with rewards and positions set by each test (empty text and the centre by default).
    /// </summary>
    internal sealed class FakeRegionCatalog : IRegionCatalog
    {
        private readonly Dictionary<IRegionDefinition, string> _rewards = new Dictionary<IRegionDefinition, string>();
        private readonly Dictionary<IRegionDefinition, Vector2> _positions = new Dictionary<IRegionDefinition, Vector2>();

        public FakeRegionCatalog WithReward(IRegionDefinition region, string rewardText)
        {
            _rewards[region] = rewardText;
            return this;
        }

        public FakeRegionCatalog WithPosition(IRegionDefinition region, Vector2 position)
        {
            _positions[region] = position;
            return this;
        }

        public string GetDisplayName(IRegionDefinition region)
        {
            return region.ToString();
        }

        public string GetRewardText(IRegionDefinition region)
        {
            return _rewards.TryGetValue(region, out string reward) ? reward : string.Empty;
        }

        public Vector2 GetMapPosition(IRegionDefinition region)
        {
            return _positions.TryGetValue(region, out Vector2 position) ? position : Vector2.zero;
        }
    }
}
