using System;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Creates battle units from troop definitions and picks their behaviours from the stats:
    /// range 1 fights in melee, a longer range shoots. Everyone goes after the nearest enemy and walks on the ground.
    /// </summary>
    /// <remarks>
    /// The behaviours keep no state of their own, so one instance of each is shared by every unit.
    /// The behaviours of Combat II (area, charge, stationary) are chosen here too, from new stats,
    /// so the simulation does not change.
    /// </remarks>
    public sealed class BattleUnitFactory : IBattleUnitFactory
    {
        // Range 1 = an adjacent tile, diagonals included (Chebyshev distance). Not a balance number.
        private const int MeleeRange = 1;

        private readonly ITargetSelector _targetSelector;
        private readonly IMovementBehaviour _groundMovement;
        private readonly IAttackBehaviour _meleeAttack;
        private readonly IAttackBehaviour _rangedAttack;

        /// <summary>
        /// Creates the factory.
        /// </summary>
        /// <param name="damageCalculator">How much each hit deals.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="damageCalculator"/> is null.</exception>
        public BattleUnitFactory(IDamageCalculator damageCalculator)
        {
            if (damageCalculator == null)
            {
                throw new ArgumentNullException(nameof(damageCalculator));
            }

            _targetSelector = new NearestTargetSelector();
            _groundMovement = new GroundMovement(new BattlePathfinder());
            _meleeAttack = new MeleeAttack(damageCalculator);
            _rangedAttack = new RangedAttack(damageCalculator);
        }

        /// <summary>
        /// Creates a unit with full health at its deploy tile.
        /// </summary>
        /// <param name="definition">The kind of troop.</param>
        /// <param name="side">The army it fights for.</param>
        /// <param name="position">Its deploy tile.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when a stat of the definition is out of range.</exception>
        public BattleUnit Create(IUnitDefinition definition, BattleSide side, GridPosition position)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            IAttackBehaviour attack = definition.AttackRange <= MeleeRange ? _meleeAttack : _rangedAttack;
            var behaviours = new UnitBehaviours(_targetSelector, _groundMovement, attack);
            return new BattleUnit(definition, side, position, behaviours);
        }
    }
}
