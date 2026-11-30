using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Shoots the target from a distance. The damage lands on the same tick (no projectile travel).
    /// </summary>
    public sealed class RangedAttack : IAttackBehaviour
    {
        private readonly IDamageCalculator _damageCalculator;

        /// <summary>
        /// Creates the behaviour.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="damageCalculator"/> is null.</exception>
        public RangedAttack(IDamageCalculator damageCalculator)
        {
            _damageCalculator = damageCalculator ?? throw new ArgumentNullException(nameof(damageCalculator));
        }

        /// <inheritdoc />
        public IReadOnlyList<BattleEvent> Execute(BattleUnit attacker, BattleUnit target, IReadOnlyBattleGrid grid)
        {
            return SingleTargetHit.Apply(_damageCalculator, attacker, target, AttackStyle.Ranged);
        }
    }
}
