using System;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// A region reward that adds a permanent amount of a resource to every following day
    /// (GDD §5: Bragança +10 Madeira, Porto +5 Ouro, Évora +15 Pedra, Alcácer do Sal +10 Ouro).
    /// </summary>
    /// <remarks>
    /// Only holds the resource and the amount; the target decides how the income is kept.
    /// </remarks>
    public sealed class DailyIncomeReward : IRegionReward
    {
        /// <summary>
        /// Creates the reward.
        /// </summary>
        /// <param name="income">The resource and how much per day. At least 1.</param>
        /// <exception cref="ArgumentException">Thrown when the amount is 0 (a reward that gives nothing is a typo).</exception>
        public DailyIncomeReward(ResourceAmount income)
        {
            if (income.Amount < 1)
            {
                throw new ArgumentException($"A daily income reward needs at least 1 {income.Type} per day.", nameof(income));
            }

            Income = income;
        }

        /// <summary>
        /// The resource and how much per day.
        /// </summary>
        public ResourceAmount Income { get; }

        /// <inheritdoc />
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="target"/> is null.</exception>
        public void Grant(IRegionRewardTarget target)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            target.AddDailyIncome(Income);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return $"+{Income.Amount} {Income.Type} per day";
        }
    }
}
