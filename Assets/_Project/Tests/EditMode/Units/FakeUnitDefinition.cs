using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Tests.EditMode.Units
{
    /// <summary>
    /// Hand-written fake: a troop definition whose data each test sets directly.
    /// The combat stats start as a plain melee troop and are changed with <see cref="WithCombatStats"/>;
    /// the special stats of Combat II (minimum range, area, stationary, charge, counters) start "off"
    /// and are changed with their own <c>With...</c> methods.
    /// Used by the Army, Combat and Presentation tests.
    /// </summary>
    internal sealed class FakeUnitDefinition : IUnitDefinition
    {
        private const int DefaultMaxHealth = 100;
        private const int DefaultDamage = 10;
        private const int DefaultAttackRange = 1;
        private const int DefaultMoveTicks = 1;
        private const int DefaultAttackTicks = 1;

        public FakeUnitDefinition()
            : this(ResourceCost.Empty)
        {
        }

        public FakeUnitDefinition(ResourceCost trainingCost)
        {
            TrainingCost = trainingCost ?? throw new ArgumentNullException(nameof(trainingCost));
        }

        public ResourceCost TrainingCost { get; }

        public UnitClass Class { get; private set; } = UnitClass.LightInfantry;

        public int MaxHealth { get; private set; } = DefaultMaxHealth;

        public int Damage { get; private set; } = DefaultDamage;

        public int AttackRange { get; private set; } = DefaultAttackRange;

        public int MoveTicks { get; private set; } = DefaultMoveTicks;

        public int AttackTicks { get; private set; } = DefaultAttackTicks;

        public int MinAttackRange { get; private set; } = 1;

        public int AreaRadius { get; private set; }

        public bool IsStationary { get; private set; }

        public int ChargeDamagePercent { get; private set; } = DamageModifier.NeutralPercent;

        public IReadOnlyList<DamageModifier> DamageModifiers { get; private set; } = Array.Empty<DamageModifier>();

        public FakeUnitDefinition WithCombatStats(
            UnitClass unitClass = UnitClass.LightInfantry,
            int maxHealth = DefaultMaxHealth,
            int damage = DefaultDamage,
            int attackRange = DefaultAttackRange,
            int moveTicks = DefaultMoveTicks,
            int attackTicks = DefaultAttackTicks)
        {
            Class = unitClass;
            MaxHealth = maxHealth;
            Damage = damage;
            AttackRange = attackRange;
            MoveTicks = moveTicks;
            AttackTicks = attackTicks;
            return this;
        }

        public FakeUnitDefinition WithMinAttackRange(int minAttackRange)
        {
            MinAttackRange = minAttackRange;
            return this;
        }

        public FakeUnitDefinition WithAreaRadius(int areaRadius)
        {
            AreaRadius = areaRadius;
            return this;
        }

        public FakeUnitDefinition WithStationary(bool isStationary = true)
        {
            IsStationary = isStationary;
            return this;
        }

        public FakeUnitDefinition WithChargeDamagePercent(int chargeDamagePercent)
        {
            ChargeDamagePercent = chargeDamagePercent;
            return this;
        }

        public FakeUnitDefinition WithDamageModifiers(params DamageModifier[] modifiers)
        {
            DamageModifiers = modifiers;
            return this;
        }

        public override string ToString()
        {
            return "Fake unit";
        }
    }
}
