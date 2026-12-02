using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// One troop of the units table: where its asset lives, its name on the screen and everything an
    /// <see cref="IUnitDefinition"/> has.
    /// </summary>
    /// <remarks>
    /// Immutable. Being an <see cref="IUnitDefinition"/> lets the table be checked by the same rules as a battle
    /// (<see cref="UnitTableReader"/>) and lets a garrison be laid out before any asset is written.
    /// </remarks>
    public sealed class UnitRow : IUnitDefinition
    {
        private readonly IReadOnlyList<DamageModifier> _damageModifiers;

        /// <summary>
        /// Creates a row. The values are not checked here: <see cref="UnitTableReader"/> checks them.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when a text, the cost or the counters is null.</exception>
        public UnitRow(
            string assetName,
            string folder,
            string displayName,
            ResourceCost trainingCost,
            UnitClass unitClass,
            int maxHealth,
            int damage,
            int attackRange,
            int moveTicks,
            int attackTicks,
            int minAttackRange,
            int areaRadius,
            bool isStationary,
            int chargeDamagePercent,
            IEnumerable<DamageModifier> damageModifiers)
        {
            AssetName = assetName ?? throw new ArgumentNullException(nameof(assetName));
            Folder = folder ?? throw new ArgumentNullException(nameof(folder));
            DisplayName = displayName ?? throw new ArgumentNullException(nameof(displayName));
            TrainingCost = trainingCost ?? throw new ArgumentNullException(nameof(trainingCost));
            Class = unitClass;
            MaxHealth = maxHealth;
            Damage = damage;
            AttackRange = attackRange;
            MoveTicks = moveTicks;
            AttackTicks = attackTicks;
            MinAttackRange = minAttackRange;
            AreaRadius = areaRadius;
            IsStationary = isStationary;
            ChargeDamagePercent = chargeDamagePercent;
            _damageModifiers = new List<DamageModifier>(damageModifiers ?? throw new ArgumentNullException(nameof(damageModifiers))).AsReadOnly();
        }

        /// <summary>The file name of the asset, without ".asset". Unique among the troops; other tables use it.</summary>
        public string AssetName { get; }

        /// <summary>Subfolder of the units folder (e.g. "Mouros"); empty for the units folder itself.</summary>
        public string Folder { get; }

        /// <summary>Name shown to the player.</summary>
        public string DisplayName { get; }

        /// <inheritdoc />
        public ResourceCost TrainingCost { get; }

        /// <inheritdoc />
        public UnitClass Class { get; }

        /// <inheritdoc />
        public int MaxHealth { get; }

        /// <inheritdoc />
        public int Damage { get; }

        /// <inheritdoc />
        public int AttackRange { get; }

        /// <inheritdoc />
        public int MoveTicks { get; }

        /// <inheritdoc />
        public int AttackTicks { get; }

        /// <inheritdoc />
        public int MinAttackRange { get; }

        /// <inheritdoc />
        public int AreaRadius { get; }

        /// <inheritdoc />
        public bool IsStationary { get; }

        /// <inheritdoc />
        public int ChargeDamagePercent { get; }

        /// <inheritdoc />
        public IReadOnlyList<DamageModifier> DamageModifiers => _damageModifiers;

        /// <inheritdoc />
        /// <remarks>The asset name, so the battle's own error messages name the troop.</remarks>
        public override string ToString()
        {
            return AssetName;
        }
    }
}
