using System;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Walks on foot (or on horseback) one tile at a time, along the shortest free way
    /// to a tile from which the target is in range.
    /// </summary>
    public sealed class GroundMovement : IMovementBehaviour
    {
        private readonly BattlePathfinder _pathfinder;

        /// <summary>
        /// Creates the behaviour.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="pathfinder"/> is null.</exception>
        public GroundMovement(BattlePathfinder pathfinder)
        {
            _pathfinder = pathfinder ?? throw new ArgumentNullException(nameof(pathfinder));
        }

        /// <inheritdoc />
        public bool TryGetNextStep(BattleUnit unit, BattleUnit target, IReadOnlyBattleGrid grid, out GridPosition nextStep)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            return _pathfinder.TryFindNextStep(grid, unit.Position, target.Position, unit.AttackRange, out nextStep);
        }
    }
}
