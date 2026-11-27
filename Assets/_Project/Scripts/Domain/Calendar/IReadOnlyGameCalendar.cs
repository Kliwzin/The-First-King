using System;

namespace TheFirstKing.Domain.Calendar
{
    /// <summary>
    /// Read-only view of the game calendar. Used by whoever only displays the day, such as the HUD.
    /// </summary>
    public interface IReadOnlyGameCalendar
    {
        /// <summary>
        /// Raised after a day has fully passed: every phase has run and
        /// <see cref="CurrentDay"/> is already updated. The argument is the new current day.
        /// </summary>
        event Action<int> DayAdvanced;

        /// <summary>
        /// The current day. Starts at 1. Becomes greater than <see cref="TotalDays"/>
        /// once the last day has passed.
        /// </summary>
        int CurrentDay { get; }

        /// <summary>
        /// How many days the game lasts.
        /// </summary>
        int TotalDays { get; }

        /// <summary>
        /// <c>true</c> once the last day has passed. From then on, days no longer advance.
        /// </summary>
        bool IsTimeUp { get; }
    }
}
