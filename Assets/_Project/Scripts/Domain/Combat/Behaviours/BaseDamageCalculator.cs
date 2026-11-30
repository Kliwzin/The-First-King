using System;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Deals the attacker's base damage, with no counters. Counters come with Combat II,
    /// as another <see cref="IDamageCalculator"/>.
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
