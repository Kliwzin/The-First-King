using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// One troop on the battle grid: its side, tile, current health, cooldowns and behaviours.
    /// The stats are copied from the definition when the battle starts, so a battle is never
    /// affected by edits to the definition while it runs, and the enemy growth scales only the copy (T50).
    /// </summary>
    /// <remarks>
    /// The tile and the cooldowns are changed only by <see cref="BattleGrid"/> and <see cref="BattleSimulation"/>
    /// (internal members), so the grid and the units can never disagree about who stands where.
    /// </remarks>
    public sealed class BattleUnit
    {
        private int _attackCooldown;
        private int _moveCooldown;

        /// <summary>
        /// Creates a unit with full health and the stats of its definition, ready to move and to attack on the first tick.
        /// </summary>
        /// <param name="definition">The kind of troop. Its stats must be valid (see <see cref="IUnitDefinition"/>).</param>
        /// <param name="side">The army it fights for.</param>
        /// <param name="position">The tile where it is deployed.</param>
        /// <param name="behaviours">How it chooses a target, walks and attacks.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> or <paramref name="behaviours"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when a stat of the definition is out of range.</exception>
        public BattleUnit(IUnitDefinition definition, BattleSide side, GridPosition position, UnitBehaviours behaviours)
            : this(definition, side, position, behaviours, DamageModifier.NeutralPercent)
        {
        }

        /// <summary>
        /// Creates a unit whose health and damage are scaled by a strength percentage (enemy growth, GDD §8),
        /// with full health, ready to move and to attack on the first tick. Only this copy changes: the definition never does.
        /// </summary>
        /// <param name="definition">The kind of troop. Its stats must be valid (see <see cref="IUnitDefinition"/>).</param>
        /// <param name="side">The army it fights for.</param>
        /// <param name="position">The tile where it is deployed.</param>
        /// <param name="behaviours">How it chooses a target, walks and attacks.</param>
        /// <param name="strengthPercent">Health and damage in percent of the definition's (100 = as defined, 110 = +10%),
        /// rounded to the nearest whole number. At least 100: a garrison only grows stronger.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> or <paramref name="behaviours"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="strengthPercent"/> is less than 100.</exception>
        /// <exception cref="ArgumentException">Thrown when a stat of the definition is out of range.</exception>
        public BattleUnit(IUnitDefinition definition, BattleSide side, GridPosition position, UnitBehaviours behaviours, int strengthPercent)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Behaviours = behaviours ?? throw new ArgumentNullException(nameof(behaviours));
            if (strengthPercent < DamageModifier.NeutralPercent)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(strengthPercent), strengthPercent, $"The strength cannot be below {DamageModifier.NeutralPercent}%.");
            }

            EnsureAtLeast(definition, definition.MaxHealth, 1, nameof(IUnitDefinition.MaxHealth));
            EnsureAtLeast(definition, definition.Damage, 0, nameof(IUnitDefinition.Damage));
            EnsureAtLeast(definition, definition.AttackRange, 1, nameof(IUnitDefinition.AttackRange));
            EnsureAtLeast(definition, definition.MoveTicks, 1, nameof(IUnitDefinition.MoveTicks));
            EnsureAtLeast(definition, definition.AttackTicks, 1, nameof(IUnitDefinition.AttackTicks));
            EnsureAtLeast(definition, definition.MinAttackRange, 1, nameof(IUnitDefinition.MinAttackRange));
            EnsureAtLeast(definition, definition.AreaRadius, 0, nameof(IUnitDefinition.AreaRadius));
            EnsureAtLeast(definition, definition.ChargeDamagePercent, DamageModifier.NeutralPercent, nameof(IUnitDefinition.ChargeDamagePercent));
            if (definition.MinAttackRange > definition.AttackRange)
            {
                throw new ArgumentException(
                    $"'{definition}' has {nameof(IUnitDefinition.MinAttackRange)} = {definition.MinAttackRange}, "
                    + $"more than {nameof(IUnitDefinition.AttackRange)} = {definition.AttackRange}: it could never hit anyone.",
                    nameof(definition));
            }

            Side = side;
            Position = position;
            Class = definition.Class;
            StrengthPercent = strengthPercent;
            MaxHealth = PercentScaling.Apply(definition.MaxHealth, strengthPercent);
            Health = MaxHealth;
            Damage = PercentScaling.Apply(definition.Damage, strengthPercent);
            AttackRange = definition.AttackRange;
            MoveTicks = definition.MoveTicks;
            AttackTicks = definition.AttackTicks;
            MinAttackRange = definition.MinAttackRange;
            AreaRadius = definition.AreaRadius;
            IsStationary = definition.IsStationary;
            ChargeDamagePercent = definition.ChargeDamagePercent;
            DamageModifiers = CopyDamageModifiers(definition);
        }

        /// <summary>
        /// The kind of troop. Survivors go back to the reserve by kind.
        /// </summary>
        public IUnitDefinition Definition { get; }

        /// <summary>
        /// The army it fights for.
        /// </summary>
        public BattleSide Side { get; }

        /// <summary>
        /// How it chooses a target, walks and attacks.
        /// </summary>
        public UnitBehaviours Behaviours { get; }

        /// <summary>
        /// The tile it stands on. Kept by <see cref="BattleGrid"/>.
        /// </summary>
        public GridPosition Position { get; internal set; }

        /// <summary>
        /// The combat class, used by counters.
        /// </summary>
        public UnitClass Class { get; }

        /// <summary>
        /// Health and damage in percent of the definition's (100 = as defined; more for a garrison that grew stronger).
        /// </summary>
        public int StrengthPercent { get; }

        /// <summary>
        /// Health at the start of the battle: the definition's, scaled by <see cref="StrengthPercent"/>.
        /// </summary>
        public int MaxHealth { get; }

        /// <summary>
        /// Current health, between 0 and <see cref="MaxHealth"/>.
        /// </summary>
        public int Health { get; private set; }

        /// <summary>
        /// Damage of one attack, before counters and charge: the definition's, scaled by <see cref="StrengthPercent"/>.
        /// </summary>
        public int Damage { get; }

        /// <summary>
        /// How far it can hit, in tiles (Chebyshev distance).
        /// </summary>
        public int AttackRange { get; }

        /// <summary>
        /// Ticks needed to walk one tile.
        /// </summary>
        public int MoveTicks { get; }

        /// <summary>
        /// Ticks between two attacks.
        /// </summary>
        public int AttackTicks { get; }

        /// <summary>
        /// The closest an enemy can be and still be hit, in tiles (1 = no minimum).
        /// </summary>
        public int MinAttackRange { get; }

        /// <summary>
        /// Radius of the area hit around the target (0 = only the target; 1 = 3×3).
        /// </summary>
        public int AreaRadius { get; }

        /// <summary>
        /// <c>true</c> when the unit never walks.
        /// </summary>
        public bool IsStationary { get; }

        /// <summary>
        /// Damage of the first attack, in percent of the normal hit (100 = no charge).
        /// </summary>
        public int ChargeDamagePercent { get; }

        /// <summary>
        /// Counters against some classes, at most one per class.
        /// </summary>
        public IReadOnlyList<DamageModifier> DamageModifiers { get; }

        /// <summary>
        /// <c>true</c> after the unit's first attack of the battle. Read by the charge,
        /// which only boosts the first one.
        /// </summary>
        public bool HasAttacked { get; private set; }

        /// <summary>
        /// <c>false</c> once health reaches 0.
        /// </summary>
        public bool IsAlive => Health > 0;

        /// <summary>
        /// <c>true</c> when the attack has recharged.
        /// </summary>
        internal bool IsAttackReady => _attackCooldown == 0;

        /// <summary>
        /// <c>true</c> when the unit can walk again.
        /// </summary>
        internal bool IsMoveReady => _moveCooldown == 0;

        /// <summary>
        /// Tells whether <paramref name="target"/> can be hit from the current tile: not farther than
        /// <see cref="AttackRange"/> and not closer than <see cref="MinAttackRange"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="target"/> is null.</exception>
        public bool IsInAttackRange(BattleUnit target)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            int distance = Position.ChebyshevDistanceTo(target.Position);
            return distance >= MinAttackRange && distance <= AttackRange;
        }

        /// <summary>
        /// Loses health. Health never goes below 0.
        /// Called by attack behaviours; the simulation takes dead units off the grid.
        /// </summary>
        /// <param name="amount">Damage to take. Must not be negative.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="amount"/> is negative.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the unit is already dead.</exception>
        public void ReceiveDamage(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Damage cannot be negative.");
            }

            if (!IsAlive)
            {
                throw new InvalidOperationException("A dead unit cannot be hit.");
            }

            Health = Math.Max(0, Health - amount);
        }

        /// <summary>
        /// Counts one tick down on both cooldowns. Called once per tick, before the unit acts.
        /// </summary>
        internal void AdvanceCooldowns()
        {
            if (_attackCooldown > 0)
            {
                _attackCooldown--;
            }

            if (_moveCooldown > 0)
            {
                _moveCooldown--;
            }
        }

        /// <summary>
        /// Starts the attack cooldown after an attack and marks that the unit has attacked.
        /// </summary>
        internal void CompleteAttack()
        {
            _attackCooldown = AttackTicks;
            HasAttacked = true;
        }

        /// <summary>
        /// Starts the move cooldown after walking one tile.
        /// </summary>
        internal void CompleteMove()
        {
            _moveCooldown = MoveTicks;
        }

        private static DamageModifier[] CopyDamageModifiers(IUnitDefinition definition)
        {
            if (definition.DamageModifiers == null)
            {
                throw new ArgumentException($"'{definition}' has no list of {nameof(IUnitDefinition.DamageModifiers)} (use an empty one).", nameof(definition));
            }

            var copy = new List<DamageModifier>();
            foreach (DamageModifier modifier in definition.DamageModifiers)
            {
                // Two rows for the same class would leave the result depending on their order.
                if (copy.Exists(existing => existing.TargetClass == modifier.TargetClass))
                {
                    throw new ArgumentException($"'{definition}' has more than one damage modifier against {modifier.TargetClass}.", nameof(definition));
                }

                copy.Add(modifier);
            }

            return copy.ToArray();
        }

        private static void EnsureAtLeast(IUnitDefinition definition, int value, int minimum, string statName)
        {
            if (value < minimum)
            {
                throw new ArgumentException($"'{definition}' has {statName} = {value}; the minimum is {minimum}.", nameof(definition));
            }
        }
    }
}
