using System;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Creates battle units from troop definitions and picks their behaviours from the stats (T50, T51):
    /// <list type="bullet">
    /// <item>movement: <see cref="IUnitDefinition.IsStationary"/> → <see cref="Stationary"/>; otherwise <see cref="GroundMovement"/>;</item>
    /// <item>attack: an area (<see cref="IUnitDefinition.AreaRadius"/> &gt; 0) → <see cref="AreaOfEffect"/>;
    /// a charge (<see cref="IUnitDefinition.ChargeDamagePercent"/> &gt; 100) → <see cref="Charge"/>;
    /// otherwise range 1 → <see cref="MeleeAttack"/> and a longer range → <see cref="RangedAttack"/>;</item>
    /// <item>target: everyone goes after the nearest enemy it can hit (<see cref="NearestTargetSelector"/>).</item>
    /// </list>
    /// The garrison's units are also created with the strength of the day (enemy growth, GDD §8), which scales
    /// only their copy of the stats; the player's troops are always created as defined.
    /// </summary>
    /// <remarks>
    /// This is the only place that decides which behaviours a troop gets: a new behaviour is a new class
    /// chosen here, and <see cref="BattleSimulation"/> never changes. The behaviours keep no state of their own,
    /// so one instance of each is shared by every unit. Counters live in the damage calculator given here.
    /// </remarks>
    public sealed class BattleUnitFactory : IBattleUnitFactory
    {
        // Range 1 = an adjacent tile, diagonals included (Chebyshev distance). Not a balance number.
        private const int MeleeRange = 1;

        // Radius 0 = only the target is hit. Not a balance number.
        private const int NoArea = 0;

        private readonly ITargetSelector _targetSelector;
        private readonly IMovementBehaviour _groundMovement;
        private readonly IMovementBehaviour _stationary;
        private readonly IAttackBehaviour _meleeAttack;
        private readonly IAttackBehaviour _rangedAttack;
        private readonly IAttackBehaviour _meleeCharge;
        private readonly IAttackBehaviour _rangedCharge;
        private readonly IAttackBehaviour _areaAttack;

        /// <summary>
        /// Creates a factory where both sides fight with the stats of their definitions.
        /// </summary>
        /// <param name="damageCalculator">How much each hit deals (the game passes <see cref="CounterDamageCalculator"/>).</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="damageCalculator"/> is null.</exception>
        public BattleUnitFactory(IDamageCalculator damageCalculator)
            : this(damageCalculator, DamageModifier.NeutralPercent)
        {
        }

        /// <summary>
        /// Creates a factory for one battle, where the garrison has grown stronger.
        /// </summary>
        /// <param name="damageCalculator">How much each hit deals (the game passes <see cref="CounterDamageCalculator"/>).</param>
        /// <param name="defenderStrengthPercent">Health and damage of the defenders in percent of their definitions
        /// (100 = as defined, 110 = +10%). At least 100.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="damageCalculator"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="defenderStrengthPercent"/> is less than 100.</exception>
        public BattleUnitFactory(IDamageCalculator damageCalculator, int defenderStrengthPercent)
        {
            if (damageCalculator == null)
            {
                throw new ArgumentNullException(nameof(damageCalculator));
            }

            if (defenderStrengthPercent < DamageModifier.NeutralPercent)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(defenderStrengthPercent), defenderStrengthPercent, $"The strength cannot be below {DamageModifier.NeutralPercent}%.");
            }

            DefenderStrengthPercent = defenderStrengthPercent;

            _targetSelector = new NearestTargetSelector();
            _groundMovement = new GroundMovement(new BattlePathfinder());
            _stationary = new Stationary();
            _meleeAttack = new MeleeAttack(damageCalculator);
            _rangedAttack = new RangedAttack(damageCalculator);
            _meleeCharge = new Charge(damageCalculator, AttackStyle.Melee);
            _rangedCharge = new Charge(damageCalculator, AttackStyle.Ranged);
            _areaAttack = new AreaOfEffect(damageCalculator);
        }

        /// <summary>
        /// Health and damage of the defenders in percent of their definitions (100 = as defined).
        /// </summary>
        public int DefenderStrengthPercent { get; }

        /// <summary>
        /// Creates a unit with full health at its deploy tile. A defender gets <see cref="DefenderStrengthPercent"/>.
        /// </summary>
        /// <param name="definition">The kind of troop.</param>
        /// <param name="side">The army it fights for.</param>
        /// <param name="position">Its deploy tile.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when a stat of the definition is out of range, or when it has both an area and a charge
        /// (no attack does both; no troop of doc 03 needs it).
        /// </exception>
        public BattleUnit Create(IUnitDefinition definition, BattleSide side, GridPosition position)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            IMovementBehaviour movement = definition.IsStationary ? _stationary : _groundMovement;
            var behaviours = new UnitBehaviours(_targetSelector, movement, ChooseAttack(definition));
            int strengthPercent = side == BattleSide.Defender ? DefenderStrengthPercent : DamageModifier.NeutralPercent;
            return new BattleUnit(definition, side, position, behaviours, strengthPercent);
        }

        private IAttackBehaviour ChooseAttack(IUnitDefinition definition)
        {
            bool hasArea = definition.AreaRadius > NoArea;
            bool hasCharge = definition.ChargeDamagePercent > DamageModifier.NeutralPercent;
            bool isMelee = definition.AttackRange <= MeleeRange;

            if (hasArea && hasCharge)
            {
                // Failing loudly beats silently dropping one of the two stats set in the Inspector.
                throw new ArgumentException($"'{definition}' has both an area and a charge; a troop can have only one of them.", nameof(definition));
            }

            if (hasArea)
            {
                return _areaAttack;
            }

            if (hasCharge)
            {
                return isMelee ? _meleeCharge : _rangedCharge;
            }

            return isMelee ? _meleeAttack : _rangedAttack;
        }
    }
}
