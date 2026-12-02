using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// Production phase of "Passar o dia" for the conquered regions (GDD §8, step 2): the daily income given
    /// by region rewards is added to the player's resources, together with the village production.
    /// </summary>
    /// <remarks>
    /// A separate day tickable from the village's <c>ProductionPhase</c>, so the village never needs to know
    /// about regions. Incomes of the same resource add up (Porto +5 Ouro and Alcácer do Sal +10 Ouro = +15 Ouro).
    /// An income added during a day is paid from the next day on.
    /// </remarks>
    public sealed class RegionIncomePhase : IDayTickable
    {
        private readonly IResourceWallet _wallet;
        private readonly Dictionary<ResourceType, int> _income = new Dictionary<ResourceType, int>();

        /// <summary>
        /// Creates the phase with no income yet.
        /// </summary>
        /// <param name="wallet">Where the income goes.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="wallet"/> is null.</exception>
        public RegionIncomePhase(IResourceWallet wallet)
        {
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        }

        /// <inheritdoc />
        public DayPhase Phase => DayPhase.Production;

        /// <summary>
        /// Adds a permanent amount of a resource to every following day.
        /// </summary>
        /// <param name="income">The resource and how much per day.</param>
        public void Add(ResourceAmount income)
        {
            _income[income.Type] = GetDailyIncome(income.Type) + income.Amount;
        }

        /// <summary>
        /// How much of a resource the conquered regions give per day (0 when none).
        /// </summary>
        public int GetDailyIncome(ResourceType type)
        {
            return _income.TryGetValue(type, out int amount) ? amount : 0;
        }

        /// <inheritdoc />
        public void OnDayAdvanced(int newDay)
        {
            // Fixed order (Wood, Stone, Food, Gold), so the wallet changes in the same order every day.
            foreach (ResourceType type in (ResourceType[])Enum.GetValues(typeof(ResourceType)))
            {
                int amount = GetDailyIncome(type);
                if (amount > 0)
                {
                    _wallet.Add(type, amount);
                }
            }
        }
    }
}
