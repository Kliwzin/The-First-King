using System;

namespace TheFirstKing.Domain.Game
{
    /// <summary>
    /// Read-only view of how the campaign stands. Used by whoever only shows the end of the game.
    /// </summary>
    public interface IReadOnlyGameSession
    {
        /// <summary>
        /// Raised once, when the campaign ends. The argument is <see cref="GameOutcome.Victory"/> or <see cref="GameOutcome.Defeat"/>.
        /// </summary>
        event Action<GameOutcome> Ended;

        /// <summary>
        /// <see cref="GameOutcome.InProgress"/> until the campaign ends; then how it ended.
        /// </summary>
        GameOutcome Outcome { get; }

        /// <summary>
        /// <c>true</c> once the campaign has ended. It never goes back to <c>false</c>.
        /// </summary>
        bool IsOver { get; }
    }
}
