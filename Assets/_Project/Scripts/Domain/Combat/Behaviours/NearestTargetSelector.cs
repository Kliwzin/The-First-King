using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Goes after the nearest enemy (Chebyshev distance). Ties go to the enemy with less health,
    /// so units finish off the wounded; a remaining tie goes to the first in deploy order.
    /// </summary>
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
                bool isCloser = distance < bestDistance;
                bool isAsCloseButWeaker = distance == bestDistance && enemy.Health < target.Health;
                if (isCloser || isAsCloseButWeaker)
                {
                    target = enemy;
                    bestDistance = distance;
                }
            }

            return target != null;
        }
    }
}
