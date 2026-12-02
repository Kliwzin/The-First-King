using System.Collections.Generic;
using TheFirstKing.Domain.Map;

namespace TheFirstKing.Tests.EditMode.Map
{
    /// <summary>
    /// Hand-written fake: a reward that records each grant in a log shared by the test,
    /// so the test can check which rewards were granted, to which target and in which order.
    /// </summary>
    internal sealed class FakeRegionReward : IRegionReward
    {
        private readonly List<(FakeRegionReward Reward, IRegionRewardTarget Target)> _log;

        public FakeRegionReward(List<(FakeRegionReward Reward, IRegionRewardTarget Target)> log)
        {
            _log = log;
        }

        public void Grant(IRegionRewardTarget target)
        {
            _log.Add((this, target));
        }
    }
}
