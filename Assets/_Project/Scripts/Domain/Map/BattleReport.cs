using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// What came out of a battle against a region, for the result screen (GDD §4):
    /// who won, which of the player's troops came back and which were lost.
    /// </summary>
    /// <remarks>
    /// Immutable. Created by <see cref="BattleResultService"/> after it has applied the result.
    /// </remarks>
    public sealed class BattleReport
    {
        /// <summary>
        /// Creates a report.
        /// </summary>
        /// <param name="region">The region that was attacked.</param>
        /// <param name="outcome">How the battle ended. Must not be <see cref="BattleOutcome.InProgress"/>.</param>
        /// <param name="survivors">The player's troops that came back, by kind.</param>
        /// <param name="losses">The player's troops that died, by kind.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the battle is still in progress.</exception>
        public BattleReport(IRegionDefinition region, BattleOutcome outcome, IEnumerable<UnitCount> survivors, IEnumerable<UnitCount> losses)
        {
            if (outcome == BattleOutcome.InProgress)
            {
                throw new ArgumentException("A report needs a finished battle.", nameof(outcome));
            }

            if (survivors == null)
            {
                throw new ArgumentNullException(nameof(survivors));
            }

            if (losses == null)
            {
                throw new ArgumentNullException(nameof(losses));
            }

            Region = region ?? throw new ArgumentNullException(nameof(region));
            Outcome = outcome;
            Survivors = new List<UnitCount>(survivors).AsReadOnly();
            Losses = new List<UnitCount>(losses).AsReadOnly();
        }

        /// <summary>
        /// The region that was attacked.
        /// </summary>
        public IRegionDefinition Region { get; }

        /// <summary>
        /// How the battle ended.
        /// </summary>
        public BattleOutcome Outcome { get; }

        /// <summary>
        /// <c>true</c> when the player won and the region was conquered.
        /// </summary>
        public bool IsVictory => Outcome == BattleOutcome.AttackerVictory;

        /// <summary>
        /// The player's troops that came back to the reserve, by kind, in deploy order.
        /// </summary>
        public IReadOnlyList<UnitCount> Survivors { get; }

        /// <summary>
        /// The player's troops that died, by kind, in deploy order.
        /// </summary>
        public IReadOnlyList<UnitCount> Losses { get; }
    }
}
