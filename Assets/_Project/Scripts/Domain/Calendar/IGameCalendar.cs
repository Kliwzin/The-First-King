using System;

namespace TheFirstKing.Domain.Calendar
{
    /// <summary>
    /// The game calendar with permission to advance time. Used by whoever handles "Passar o dia".
    /// </summary>
    public interface IGameCalendar : IReadOnlyGameCalendar
    {
        /// <summary>
        /// Passes one day: runs every registered system in phase order, then advances
        /// <see cref="IReadOnlyGameCalendar.CurrentDay"/> and raises
        /// <see cref="IReadOnlyGameCalendar.DayAdvanced"/>.
        /// </summary>
        /// <returns><c>true</c> when the day passed; <c>false</c> when time is already up,
        /// in which case nothing happens.</returns>
        /// <exception cref="InvalidOperationException">Thrown when called while a day is
        /// already being passed (for example, by a system during its own phase).</exception>
        bool TryAdvanceDay();
    }
}
