using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// The game systems a region reward can change: the daily income and the troops the barracks can train.
    /// </summary>
    /// <remarks>
    /// Rewards receive this interface instead of the systems themselves, so a reward never depends
    /// on how the income or the unlocks are stored.
    /// </remarks>
    public interface IRegionRewardTarget
    {
        /// <summary>
        /// Adds a permanent amount of a resource to every following day (e.g. Bragança: +10 Madeira per day).
        /// </summary>
        /// <param name="income">The resource and how much per day.</param>
        void AddDailyIncome(ResourceAmount income);

        /// <summary>
        /// Lets the barracks train a new kind of troop (e.g. Viseu: Machadeiro).
        /// </summary>
        /// <param name="unit">The kind of troop.</param>
        void UnlockUnit(IUnitDefinition unit);
    }
}
