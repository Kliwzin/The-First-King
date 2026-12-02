using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// One row of the rewards table: what a region gives once conquered (GDD §5).
    /// </summary>
    /// <remarks>
    /// Immutable. The same two lists as the region asset (T78): daily income and unlocked troops.
    /// A row with both lists empty is a region that gives nothing (Beja).
    /// </remarks>
    public sealed class RewardRow
    {
        /// <summary>
        /// Creates a row.
        /// </summary>
        /// <param name="region">The asset name of the region.</param>
        /// <param name="dailyIncome">Resources added every day, each at least 1.</param>
        /// <param name="unlockedUnits">Asset names of the troops the barracks can train from then on.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public RewardRow(string region, IEnumerable<ResourceAmount> dailyIncome, IEnumerable<string> unlockedUnits)
        {
            Region = region ?? throw new ArgumentNullException(nameof(region));
            DailyIncome = new List<ResourceAmount>(dailyIncome ?? throw new ArgumentNullException(nameof(dailyIncome))).AsReadOnly();
            UnlockedUnits = new List<string>(unlockedUnits ?? throw new ArgumentNullException(nameof(unlockedUnits))).AsReadOnly();
        }

        /// <summary>The asset name of the region.</summary>
        public string Region { get; }

        /// <summary>Resources added every day, in the order of <see cref="ResourceType"/>.</summary>
        public IReadOnlyList<ResourceAmount> DailyIncome { get; }

        /// <summary>Asset names of the troops unlocked, in the order of the cell.</summary>
        public IReadOnlyList<string> UnlockedUnits { get; }
    }
}
