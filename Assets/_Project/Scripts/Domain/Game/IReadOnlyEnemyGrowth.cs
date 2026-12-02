using System;

namespace TheFirstKing.Domain.Game
{
    /// <summary>
    /// Read-only view of how strong the enemy garrisons are today. Used by whoever opens a battle
    /// and by the screen (countdown to the next growth).
    /// </summary>
    public interface IReadOnlyEnemyGrowth
    {
        /// <summary>
        /// Raised when the enemies grow stronger. The argument is the new <see cref="StrengthPercent"/>.
        /// </summary>
        event Action<int> Grew;

        /// <summary>
        /// How many times the enemies have grown so far.
        /// </summary>
        int GrowthCount { get; }

        /// <summary>
        /// Health and damage of the garrisons in percent of their base (100 = base, 110 = +10%).
        /// </summary>
        int StrengthPercent { get; }

        /// <summary>
        /// Finds the day on which the enemies grow next.
        /// </summary>
        /// <param name="day">The day that, when entered, makes the enemies grow; 0 when they never grow again.</param>
        /// <returns><c>false</c> when the enemies have reached their limit.</returns>
        bool TryGetNextGrowthDay(out int day);
    }
}
