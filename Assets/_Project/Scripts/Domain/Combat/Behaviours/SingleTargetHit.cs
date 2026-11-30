using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// The hit shared by the attacks (melee, ranged, charge, area): calculate the damage,
    /// apply it and report it. Kept in one place so every attack stays in step.
    /// </summary>
    internal static class SingleTargetHit
    {
        /// <summary>
        /// Deals one hit to <paramref name="target"/>.
        /// </summary>
        /// <returns>One <see cref="UnitAttackedEvent"/>.</returns>
        /// <exception cref="ArgumentNullException">Thrown when a unit is null.</exception>
        public static IReadOnlyList<BattleEvent> Apply(IDamageCalculator damageCalculator, BattleUnit attacker, BattleUnit target, AttackStyle style)
        {
            if (attacker == null)
            {
                throw new ArgumentNullException(nameof(attacker));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            int damage = damageCalculator.Calculate(attacker, target);
            return new BattleEvent[] { Deal(attacker, target, damage, style) };
        }

        /// <summary>
        /// Deals an already calculated amount of damage to <paramref name="target"/>.
        /// </summary>
        /// <returns>The <see cref="UnitAttackedEvent"/> of this hit.</returns>
        /// <exception cref="ArgumentNullException">Thrown when a unit is null.</exception>
        public static UnitAttackedEvent Deal(BattleUnit attacker, BattleUnit target, int damage, AttackStyle style)
        {
            if (attacker == null)
            {
                throw new ArgumentNullException(nameof(attacker));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            target.ReceiveDamage(damage);
            return new UnitAttackedEvent(attacker, target, damage, target.Health, style);
        }
    }
}
