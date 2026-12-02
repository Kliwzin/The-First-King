using System;

namespace TheFirstKing.Domain.Game
{
    /// <summary>
    /// Keeps how the campaign stands: in progress, won or lost. It only keeps the state;
    /// the rules that end the campaign are in <see cref="EndConditionsPhase"/>.
    /// </summary>
    /// <remarks>
    /// The campaign ends once: the first ending is final, so a defeat can never turn into a victory or the other way round.
    /// </remarks>
    public sealed class GameSession : IReadOnlyGameSession
    {
        /// <inheritdoc />
        public event Action<GameOutcome> Ended;

        /// <inheritdoc />
        public GameOutcome Outcome { get; private set; } = GameOutcome.InProgress;

        /// <inheritdoc />
        public bool IsOver => Outcome != GameOutcome.InProgress;

        /// <summary>
        /// Ends the campaign and raises <see cref="Ended"/>.
        /// </summary>
        /// <param name="outcome"><see cref="GameOutcome.Victory"/> or <see cref="GameOutcome.Defeat"/>.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="outcome"/> is <see cref="GameOutcome.InProgress"/>.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the campaign has already ended; nothing changes.</exception>
        public void End(GameOutcome outcome)
        {
            if (outcome == GameOutcome.InProgress)
            {
                throw new ArgumentException("A campaign cannot end \"in progress\".", nameof(outcome));
            }

            if (IsOver)
            {
                throw new InvalidOperationException($"The campaign has already ended ({Outcome}).");
            }

            Outcome = outcome;
            Ended?.Invoke(outcome);
        }
    }
}
