using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// Gives the rewards of each conquered region (GDD §5, T65): listens to
    /// <see cref="IReadOnlyConquest.RegionConquered"/> and grants every reward of that region, in the order of its list.
    /// </summary>
    /// <remarks>
    /// The conquest rules never change for the rewards: <see cref="ConquestService"/> only raises the event,
    /// and a new kind of reward is a new <see cref="IRegionReward"/>. Each region falls once, so each reward is
    /// granted once. Call <see cref="Dispose"/> to stop listening.
    /// </remarks>
    public sealed class ConquestRewards : IDisposable
    {
        private readonly IReadOnlyConquest _conquest;
        private readonly IRegionRewardTarget _target;
        private bool _isDisposed;

        /// <summary>
        /// Starts giving the rewards of the regions conquered from now on.
        /// </summary>
        /// <param name="conquest">Who owns each region.</param>
        /// <param name="target">The game systems the rewards change.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public ConquestRewards(IReadOnlyConquest conquest, IRegionRewardTarget target)
        {
            _conquest = conquest ?? throw new ArgumentNullException(nameof(conquest));
            _target = target ?? throw new ArgumentNullException(nameof(target));
            _conquest.RegionConquered += OnRegionConquered;
        }

        /// <summary>
        /// Stops listening to the conquest. Calling it again does nothing.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _conquest.RegionConquered -= OnRegionConquered;
        }

        private void OnRegionConquered(IRegionDefinition region)
        {
            IReadOnlyList<IRegionReward> rewards = region.Rewards;
            if (rewards == null)
            {
                throw new InvalidOperationException($"Region '{region}' has no reward list (use an empty one).");
            }

            // Checked before granting anything, so a broken list never gives half of its rewards.
            foreach (IRegionReward reward in rewards)
            {
                if (reward == null)
                {
                    throw new InvalidOperationException($"Region '{region}' has an empty reward.");
                }
            }

            foreach (IRegionReward reward in rewards)
            {
                reward.Grant(_target);
            }
        }
    }
}
