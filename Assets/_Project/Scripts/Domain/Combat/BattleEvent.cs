using System;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// Something that happened during a tick, for the battle view to replay.
    /// The view switches on the concrete type (<see cref="UnitMovedEvent"/>,
    /// <see cref="UnitAttackedEvent"/>, <see cref="UnitDiedEvent"/>).
    /// </summary>
    /// <remarks>
    /// Events carry the values of the moment they happened (e.g. health after a hit),
    /// because the units keep changing during the rest of the tick.
    /// </remarks>
    public abstract class BattleEvent
    {
        /// <summary>
        /// Creates an event about <paramref name="unit"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        protected BattleEvent(BattleUnit unit)
        {
            Unit = unit ?? throw new ArgumentNullException(nameof(unit));
        }

        /// <summary>
        /// The unit that acted (or died).
        /// </summary>
        public BattleUnit Unit { get; }
    }
}
