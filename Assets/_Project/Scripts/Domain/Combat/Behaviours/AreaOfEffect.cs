using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Hits the target and every other enemy within <see cref="BattleUnit.AreaRadius"/> tiles of it
    /// (Chebyshev: radius 1 = the 3×3 square centred on the target). Manganela: "Manganela &gt; grupos aglomerados".
    /// </summary>
    /// <remarks>
    /// Only enemies are hit: the attacker's own troops fighting next to the target are spared.
    /// Each unit is hit once, with its own damage (counters are worked out per target).
    /// The target is hit first, then the others row by row from the bottom, left to right,
    /// so the order of the events never changes between two runs of the same battle.
    /// Looks like a ranged attack (a stone that lands on the area).
    /// </remarks>
    public sealed class AreaOfEffect : IAttackBehaviour
    {
        private readonly IDamageCalculator _damageCalculator;

        /// <summary>
        /// Creates the behaviour.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="damageCalculator"/> is null.</exception>
        public AreaOfEffect(IDamageCalculator damageCalculator)
        {
            _damageCalculator = damageCalculator ?? throw new ArgumentNullException(nameof(damageCalculator));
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

            if (grid == null)
            {
                throw new ArgumentNullException(nameof(grid));
            }

            // Everyone in the area is found before any damage, so the area is the one at the moment of the shot.
            List<BattleUnit> victims = FindVictims(attacker, target, grid);

            var events = new List<BattleEvent>(victims.Count);
            foreach (BattleUnit victim in victims)
            {
                int damage = _damageCalculator.Calculate(attacker, victim);
                events.Add(SingleTargetHit.Deal(attacker, victim, damage, AttackStyle.Ranged));
            }

            return events;
        }

        private static List<BattleUnit> FindVictims(BattleUnit attacker, BattleUnit target, IReadOnlyBattleGrid grid)
        {
            var victims = new List<BattleUnit> { target };
            int radius = attacker.AreaRadius;
            GridPosition centre = target.Position;

            for (int y = centre.Y - radius; y <= centre.Y + radius; y++)
            {
                for (int x = centre.X - radius; x <= centre.X + radius; x++)
                {
                    var cell = new GridPosition(x, y);
                    if (!grid.IsInside(cell) || !grid.TryGetUnitAt(cell, out BattleUnit unit))
                    {
                        continue;
                    }

                    if (unit.Side != attacker.Side && !ReferenceEquals(unit, target))
                    {
                        victims.Add(unit);
                    }
                }
            }

            return victims;
        }
    }
}
