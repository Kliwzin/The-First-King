using System;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// The three strategies that make up how a unit fights. Immutable.
    /// </summary>
    public sealed class UnitBehaviours
    {
        /// <summary>
        /// Groups the strategies of one unit.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when any strategy is null.</exception>
        public UnitBehaviours(ITargetSelector targetSelector, IMovementBehaviour movement, IAttackBehaviour attack)
        {
            TargetSelector = targetSelector ?? throw new ArgumentNullException(nameof(targetSelector));
            Movement = movement ?? throw new ArgumentNullException(nameof(movement));
            Attack = attack ?? throw new ArgumentNullException(nameof(attack));
        }

        /// <summary>
        /// How the unit chooses its target.
        /// </summary>
        public ITargetSelector TargetSelector { get; }

        /// <summary>
        /// How the unit walks.
        /// </summary>
        public IMovementBehaviour Movement { get; }

        /// <summary>
        /// What the unit's attack does.
        /// </summary>
        public IAttackBehaviour Attack { get; }
    }
}
