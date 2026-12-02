using TheFirstKing.Domain.Game;

namespace TheFirstKing.Tests.EditMode.Game
{
    /// <summary>
    /// Hand-written fake: enemy growth settings that each test sets directly. Starts with the doc 03 numbers
    /// (every 10 days, +10%, at most 5 times).
    /// </summary>
    internal sealed class FakeEnemyGrowthSettings : IEnemyGrowthSettings
    {
        public int EnemyGrowthIntervalDays { get; set; } = 10;

        public int EnemyGrowthPercent { get; set; } = 10;

        public int EnemyGrowthMaxCount { get; set; } = 5;
    }
}
