using System;
using TheFirstKing.Data.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;
using UnityEngine;

namespace TheFirstKing.Data.Definitions
{
    /// <summary>
    /// One kind of troop (doc 03). The asset itself is the troop's type.
    /// The name is for the screen and stays outside <see cref="IUnitDefinition"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "UnitDefinition", menuName = "The First King/Unit Definition")]
    public sealed class UnitDefinitionSO : ScriptableObject, IUnitDefinition
    {
        [Header("Display")]
        [Tooltip("Name shown to the player.")]
        [SerializeField] private string _displayName;

        [Header("Training")]
        [Tooltip("Price of one troop at the barracks.")]
        [SerializeField] private ResourceAmountEntry[] _trainingCost = Array.Empty<ResourceAmountEntry>();

        [Header("Combat")]
        [Tooltip("Combat class, used by counters.")]
        [SerializeField] private UnitClass _class;

        [Tooltip("Health at the start of a battle.")]
        [SerializeField, Min(1)] private int _maxHealth;

        [Tooltip("Damage of one attack, before counters.")]
        [SerializeField, Min(0)] private int _damage;

        [Tooltip("Range in tiles (a diagonal counts as 1). 1 = melee.")]
        [SerializeField, Min(1)] private int _attackRange;

        [Tooltip("Battle ticks to walk one tile.")]
        [SerializeField, Min(1)] private int _moveTicks;

        [Tooltip("Battle ticks between two attacks.")]
        [SerializeField, Min(1)] private int _attackTicks;

        public string DisplayName => _displayName;

        /// <inheritdoc />
        public ResourceCost TrainingCost => new ResourceCost(ResourceAmountEntry.ToDomain(_trainingCost));

        /// <inheritdoc />
        public UnitClass Class => _class;

        /// <inheritdoc />
        public int MaxHealth => _maxHealth;

        /// <inheritdoc />
        public int Damage => _damage;

        /// <inheritdoc />
        public int AttackRange => _attackRange;

        /// <inheritdoc />
        public int MoveTicks => _moveTicks;

        /// <inheritdoc />
        public int AttackTicks => _attackTicks;
    }
}
