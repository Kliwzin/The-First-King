using System;
using System.Collections.Generic;
using System.Linq;

namespace TheFirstKing.Domain.Calendar
{
    /// <summary>
    /// Counts the days of the game and resolves "Passar o dia" by running the registered
    /// systems in <see cref="DayPhase"/> order.
    /// </summary>
    /// <remarks>
    /// The calendar does not know what each system does. New day logic is a new
    /// <see cref="IDayTickable"/> registered in the Composition Root; this class does not change.
    /// </remarks>
    public sealed class GameCalendar : IGameCalendar
    {
        /// <summary>
        /// The day the game starts on.
        /// </summary>
        public const int FirstDay = 1;

        private readonly IReadOnlyList<IDayTickable> _tickables;
        private bool _isAdvancing;

        /// <summary>
        /// Creates a calendar on <see cref="FirstDay"/>.
        /// </summary>
        /// <param name="tickables">The systems that run when a day passes. Systems with the
        /// same phase run in the order they were given.</param>
        /// <param name="totalDays">How many days the game lasts. Must be at least 1.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="tickables"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="tickables"/> contains <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="totalDays"/> is less than 1.</exception>
        public GameCalendar(IEnumerable<IDayTickable> tickables, int totalDays)
        {
            if (tickables == null)
            {
                throw new ArgumentNullException(nameof(tickables));
            }

            if (totalDays < FirstDay)
            {
                throw new ArgumentOutOfRangeException(nameof(totalDays), totalDays, "The game must last at least one day.");
            }

            IDayTickable[] registered = tickables.ToArray();
            if (registered.Any(tickable => tickable == null))
            {
                throw new ArgumentException("The list of day tickables cannot contain null.", nameof(tickables));
            }

            // OrderBy is a stable sort: systems with the same phase keep their registration order.
            _tickables = Array.AsReadOnly(registered.OrderBy(tickable => tickable.Phase).ToArray());
            TotalDays = totalDays;
            CurrentDay = FirstDay;
        }

        /// <inheritdoc />
        public event Action<int> DayAdvanced;

        /// <inheritdoc />
        public int CurrentDay { get; private set; }

        /// <inheritdoc />
        public int TotalDays { get; }

        /// <inheritdoc />
        public bool IsTimeUp => CurrentDay > TotalDays;

        /// <inheritdoc />
        public bool TryAdvanceDay()
        {
            if (_isAdvancing)
            {
                throw new InvalidOperationException("A day is already being passed. Day tickables must not advance the calendar.");
            }

            if (IsTimeUp)
            {
                return false;
            }

            int newDay = CurrentDay + 1;

            _isAdvancing = true;
            try
            {
                foreach (IDayTickable tickable in _tickables)
                {
                    tickable.OnDayAdvanced(newDay);
                }
            }
            finally
            {
                _isAdvancing = false;
            }

            CurrentDay = newDay;
            DayAdvanced?.Invoke(newDay);
            return true;
        }
    }
}
