using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// A single-target attack whose first hit of the battle is boosted by
    /// <see cref="BattleUnit.ChargeDamagePercent"/> (Cavaleiro: "1º ataque ×2"). Later hits are normal.
    /// </summary>
    /// <remarks>
    /// The charge multiplies the damage after the counters (Cavaleiro against an archer:
    /// 16 × 150% = 24, × 200% = 48 on the first hit). The behaviour keeps no state: whether the unit has
    /// already attacked is read from <see cref="BattleUnit.HasAttacked"/>, so one instance serves every unit.
    /// </remarks>
    public sealed class Charge : IAttackBehaviour
    {
        private readonly IDamageCalculator _damageCalculator;
        private readonly AttackStyle _style;

        /// <summary>
        /// Creates the behaviour.
        /// </summary>
        /// <param name="damageCalculator">How much a normal hit deals.</param>
        /// <param name="style">How the hit looks (melee for the Cavaleiro).</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="damageCalculator"/> is null.</exception>
        public Charge(IDamageCalculator damageCalculator, AttackStyle style)
        {
            _damageCalculator = damageCalculator ?? throw new ArgumentNullException(nameof(damageCalculator));
            _style = style;
        }

        /// <inheritdoc />
        public IReadOnlyList<BattleEvent> Execute(BattleUnit attacker, BattleUnit target, IReadOnlyBattleGrid grid)
        {
            if (attacker == null)
            {
                throw new ArgumentNullException(nameof(attacker));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            int damage = _damageCalculator.Calculate(attacker, target);
            if (!attacker.HasAttacked)
            {
                damage = PercentScaling.Apply(damage, attacker.ChargeDamagePercent);
            }

            return new BattleEvent[] { SingleTargetHit.Deal(attacker, target, damage, _style) };
        }
    }
}
