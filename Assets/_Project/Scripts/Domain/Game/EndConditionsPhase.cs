using System;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Map;

namespace TheFirstKing.Domain.Game
{
    /// <summary>
    /// The rules that end the campaign (GDD §12, T10): victory as soon as every region is the player's,
    /// defeat when the last day ends without that (the <see cref="DayPhase.EndConditions"/> phase — T28).
    /// The result goes to a <see cref="GameSession"/>.
    /// </summary>
    /// <remarks>
    /// Victory is checked when a region falls, through <see cref="IReadOnlyConquest.RegionConquered"/>, so the
    /// conquest rules never change for it. Defeat is checked when the day after the last one is entered:
    /// with 60 days, passing day 60 enters day 61, the calendar reports time up and this phase declares the defeat.
    /// Once the campaign has ended, nothing here changes it again.
    /// Call <see cref="Dispose"/> to stop listening to the conquest.
    /// </remarks>
    public sealed class EndConditionsPhase : IDayTickable, IDisposable
    {
        private readonly IReadOnlyConquest _conquest;
        private readonly GameSession _session;
        private readonly int _totalDays;
        private bool _isDisposed;

        /// <summary>
        /// Starts watching the campaign.
        /// </summary>
        /// <param name="conquest">Who owns each region.</param>
        /// <param name="session">Where the end of the campaign is recorded.</param>
        /// <param name="totalDays">How many days the campaign lasts (the same number the calendar uses).</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="totalDays"/> is less than 1.</exception>
        public EndConditionsPhase(IReadOnlyConquest conquest, GameSession session, int totalDays)
        {
            _conquest = conquest ?? throw new ArgumentNullException(nameof(conquest));
            _session = session ?? throw new ArgumentNullException(nameof(session));
            if (totalDays < GameCalendar.FirstDay)
            {
                throw new ArgumentOutOfRangeException(nameof(totalDays), totalDays, "The campaign must last at least one day.");
            }

            _totalDays = totalDays;
            _conquest.RegionConquered += OnRegionConquered;
        }

        /// <inheritdoc />
        public DayPhase Phase => DayPhase.EndConditions;

        /// <inheritdoc />
        public void OnDayAdvanced(int newDay)
        {
            if (_session.IsOver || newDay <= _totalDays || _conquest.AreAllOwned)
            {
                return;
            }

            _session.End(GameOutcome.Defeat);
        }

        /// <summary>
        /// Stops listening to the conquest. Calling it again does nothing.
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _conquest.RegionConquered -= OnRegionConquered;
        }

        private void OnRegionConquered(IRegionDefinition region)
        {
            if (_session.IsOver || !_conquest.AreAllOwned)
            {
                return;
            }

            _session.End(GameOutcome.Victory);
        }
    }
}
