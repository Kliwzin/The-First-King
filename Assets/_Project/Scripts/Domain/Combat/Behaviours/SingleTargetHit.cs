using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// The hit shared by the single-target attacks (melee and ranged): calculate the damage,
    /// apply it and report it. Kept in one place so both attacks stay in step.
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
            target.ReceiveDamage(damage);
            return new BattleEvent[] { new UnitAttackedEvent(attacker, target, damage, target.Health, style) };
        }
    }
}
