namespace TheFirstKing.Domain.Calendar
{
    /// <summary>
    /// A system that reacts when a day passes. Each new system that acts on
    /// "Passar o dia" implements this interface and is registered in the Composition Root,
    /// without changing the calendar.
    /// </summary>
    public interface IDayTickable
    {
        /// <summary>
        /// The phase in which this system runs. Defines its order relative to the other systems.
        /// </summary>
        DayPhase Phase { get; }

        /// <summary>
        /// Runs this system's work for the day that is starting.
        /// </summary>
        /// <param name="newDay">The day being entered. During this call the calendar
        /// still reports the previous day as its current day.</param>
        void OnDayAdvanced(int newDay);
    }
}
