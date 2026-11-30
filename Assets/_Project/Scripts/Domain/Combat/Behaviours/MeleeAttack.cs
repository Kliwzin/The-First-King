using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Hits the target on an adjacent tile.
    /// </summary>
    public sealed class MeleeAttack : IAttackBehaviour
    {
        private readonly IDamageCalculator _damageCalculator;

        /// <summary>
        /// Creates the behaviour.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="damageCalculator"/> is null.</exception>
        public MeleeAttack(IDamageCalculator damageCalculator)
        {
            _damageCalculator = damageCalculator ?? throw new ArgumentNullException(nameof(damageCalculator));
        }

        /// <inheritdoc />
        public IReadOnlyList<BattleEvent> Execute(BattleUnit attacker, BattleUnit target, IReadOnlyBattleGrid grid)
        {
            return SingleTargetHit.Apply(_damageCalculator, attacker, target, AttackStyle.Melee);
        }
    }
}
