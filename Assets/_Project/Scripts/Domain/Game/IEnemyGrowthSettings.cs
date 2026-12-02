namespace TheFirstKing.Domain.Game
{
    /// <summary>
    /// How the enemy regions grow stronger over time (GDD §8, doc 03): every so many days, the garrisons
    /// gain a percentage of health and damage over their base, up to a limit.
    /// </summary>
    /// <remarks>
    /// Declared in the Domain and implemented by the balance config in the Data layer.
    /// With the doc 03 numbers (10 days, 10%, 5 times) the enemies grow on entering days 11, 21, 31, 41 and 51,
    /// up to +50%.
    /// </remarks>
    public interface IEnemyGrowthSettings
    {
        /// <summary>
        /// Days between two growths, counted from the first day (10 → days 11, 21, 31...). Must be at least 1.
        /// </summary>
        int EnemyGrowthIntervalDays { get; }

        /// <summary>
        /// Health and damage gained at each growth, in percent of the base (10 = +10%). Cumulative over the base,
        /// not compounded. Must not be negative.
        /// </summary>
        int EnemyGrowthPercent { get; }

        /// <summary>
        /// How many times the enemies can grow (5 → at most +50% with 10%). Must not be negative; 0 = never.
        /// </summary>
        int EnemyGrowthMaxCount { get; }
    }
}
