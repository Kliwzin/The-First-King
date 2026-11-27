namespace TheFirstKing.Domain.Calendar
{
    /// <summary>
    /// The phases of "Passar o dia", in resolution order.
    /// The calendar runs the phases from the lowest value to the highest.
    /// </summary>
    /// <remarks>
    /// The values are spaced by 10 so a new phase can be inserted between two existing ones
    /// without renumbering. They are explicit because Unity serializes enums as integers.
    /// </remarks>
    public enum DayPhase
    {
        /// <summary>Buildings under construction or upgrade are completed.</summary>
        Construction = 0,

        /// <summary>Finished buildings and region bonuses produce resources.</summary>
        Production = 10,

        /// <summary>The barracks training queue advances; finished troops join the reserve.</summary>
        Training = 20,

        /// <summary>Unconquered regions grow stronger on the configured days.</summary>
        EnemyGrowth = 30,

        /// <summary>The end of the game is checked (time limit).</summary>
        EndConditions = 40
    }
}
