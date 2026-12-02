using System;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Deals the attacker's damage with its counters (doc 03, GDD §10): when the attacker has a
    /// <see cref="DamageModifier"/> against the target's class, the damage is scaled by it
    /// (Lanceiro 10 × 200% = 20 against cavalry); otherwise it is the base damage.
    /// </summary>
    /// <remarks>
    /// The counters are data of each troop (a list in its asset), not a table in code: a new troop or a
    /// new counter is a change in the Inspector. Rounded to the nearest point (13,5 → 14).
    /// </remarks>
    public sealed class CounterDamageCalculator : IDamageCalculator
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

            foreach (DamageModifier modifier in attacker.DamageModifiers)
            {
                // At most one modifier per class (checked when the unit is created).
                if (modifier.TargetClass == target.Class)
                {
                    return PercentScaling.Apply(attacker.Damage, modifier.Percent);
                }
            }

            return attacker.Damage;
        }
    }
}
