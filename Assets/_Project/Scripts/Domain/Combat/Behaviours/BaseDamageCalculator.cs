using System;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Deals the attacker's base damage, with no counters. The game uses
    /// <see cref="CounterDamageCalculator"/>; this one keeps tests about movement and timing
    /// independent of the counters.
    /// </summary>
    public sealed class BaseDamageCalculator : IDamageCalculator
    {
        /// <inheritdoc />
        public int Calculate(BattleUnit attacker, BattleUnit target)
        {
            if (attacker == null)
            {
                throw new ArgumentNullException(nameof(attacker));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            return attacker.Damage;
        }
    }
}
