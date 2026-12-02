using System;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// The game systems a region reward changes (T65): the daily income goes to the <see cref="RegionIncomePhase"/>
    /// (paid with the day's production) and the unlocked troops to the <see cref="UnitUnlocks"/> (read by the barracks
    /// and the reserve).
    /// </summary>
    /// <remarks>
    /// Only passes each request on. Rewards see this through <see cref="IRegionRewardTarget"/>, so they never
    /// depend on how the income or the unlocks are kept.
    /// </remarks>
    public sealed class RegionRewardTarget : IRegionRewardTarget
    {
        private readonly RegionIncomePhase _income;
        private readonly UnitUnlocks _unlocks;

        /// <summary>
        /// Creates the target.
        /// </summary>
        /// <param name="income">Where the daily income of the regions is kept.</param>
        /// <param name="unlocks">Where the unlocked troops are kept.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public RegionRewardTarget(RegionIncomePhase income, UnitUnlocks unlocks)
        {
            _income = income ?? throw new ArgumentNullException(nameof(income));
            _unlocks = unlocks ?? throw new ArgumentNullException(nameof(unlocks));
        }

        /// <inheritdoc />
        public void AddDailyIncome(ResourceAmount income)
        {
            _income.Add(income);
        }

        /// <inheritdoc />
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        public void UnlockUnit(IUnitDefinition unit)
        {
            _unlocks.Unlock(unit);
        }
    }
}
