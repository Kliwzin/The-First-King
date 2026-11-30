using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Goes after the nearest enemy (Chebyshev distance). Ties go to the enemy with less health,
    /// so units finish off the wounded; a remaining tie goes to the first in deploy order.
    /// Enemies closer than the unit's <see cref="BattleUnit.MinAttackRange"/> are skipped, because it
    /// cannot hit them (the Manganela aims past the enemies at its feet).
    /// </summary>
    /// <remarks>
    /// For every troop without a minimum range (1) nothing is skipped: two units never share a tile,
    /// so every enemy is at least 1 tile away.
    /// </remarks>
    public sealed class NearestTargetSelector : ITargetSelector
    {
        /// <inheritdoc />
        public bool TrySelectTarget(BattleUnit unit, IReadOnlyList<BattleUnit> enemies, out BattleUnit target)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (enemies == null)
            {
                throw new ArgumentNullException(nameof(enemies));
            }

            target = null;
            int bestDistance = int.MaxValue;
            foreach (BattleUnit enemy in enemies)
            {
                int distance = unit.Position.ChebyshevDistanceTo(enemy.Position);
                if (distance < unit.MinAttackRange)
                {
                    continue;
                }

                bool isCloser = distance < bestDistance;
                bool isAsCloseButWeaker = distance == bestDistance && enemy.Health < target.Health;
                if (isCloser || isAsCloseButWeaker)
                {
                    target = enemy;
                    bestDistance = distance;
                }
            }

            // false when every enemy is too close: the unit waits this tick.
            return target != null;
        }
    }
}
