using System;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// A unit hit an enemy. <see cref="BattleEvent.Unit"/> is the attacker.
    /// </summary>
    public sealed class UnitAttackedEvent : BattleEvent
    {
        /// <summary>
        /// Creates the event.
        /// </summary>
        /// <param name="attacker">The unit that attacked.</param>
        /// <param name="target">The unit that was hit.</param>
        /// <param name="damage">The damage dealt. Must not be negative.</param>
        /// <param name="targetHealthAfter">The target's health right after the hit.</param>
        /// <param name="style">How the attack looks.</param>
        /// <exception cref="ArgumentNullException">Thrown when a unit is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when a number is negative.</exception>
        public UnitAttackedEvent(BattleUnit attacker, BattleUnit target, int damage, int targetHealthAfter, AttackStyle style)
            : base(attacker)
        {
            if (damage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damage), damage, "Damage cannot be negative.");
            }

            if (targetHealthAfter < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(targetHealthAfter), targetHealthAfter, "Health cannot be negative.");
            }

            Target = target ?? throw new ArgumentNullException(nameof(target));
            Damage = damage;
            TargetHealthAfter = targetHealthAfter;
            Style = style;
        }

        /// <summary>
        /// The unit that was hit.
        /// </summary>
        public BattleUnit Target { get; }

        /// <summary>
        /// The damage dealt by the hit.
        /// </summary>
        public int Damage { get; }

        /// <summary>
        /// The target's health right after the hit (0 when it died).
        /// </summary>
        public int TargetHealthAfter { get; }

        /// <summary>
        /// How the attack looks (swing or projectile).
        /// </summary>
        public AttackStyle Style { get; }
    }
}
