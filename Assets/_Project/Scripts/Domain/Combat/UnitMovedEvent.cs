using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// A unit walked one tile.
    /// </summary>
    public sealed class UnitMovedEvent : BattleEvent
    {
        /// <summary>
        /// Creates the event.
        /// </summary>
        /// <param name="unit">The unit that walked.</param>
        /// <param name="from">The tile it left.</param>
        /// <param name="to">The tile it entered.</param>
        public UnitMovedEvent(BattleUnit unit, GridPosition from, GridPosition to)
            : base(unit)
        {
            From = from;
            To = to;
        }

        /// <summary>
        /// The tile the unit left.
        /// </summary>
        public GridPosition From { get; }

        /// <summary>
        /// The tile the unit entered.
        /// </summary>
        public GridPosition To { get; }
    }
}
