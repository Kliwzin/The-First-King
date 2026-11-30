namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// A unit's health reached 0 and it was taken off the grid.
    /// It always comes right after the hit that killed it.
    /// </summary>
    public sealed class UnitDiedEvent : BattleEvent
    {
        /// <summary>
        /// Creates the event.
        /// </summary>
        /// <param name="unit">The unit that died.</param>
        public UnitDiedEvent(BattleUnit unit)
            : base(unit)
        {
        }
    }
}
