using System;
using System.Collections.Generic;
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

        [Tooltip("Battle ticks to walk one tile. Ignored when Is Stationary is on (keep it at 1).")]
        [SerializeField, Min(1)] private int _moveTicks;

        [Tooltip("Battle ticks between two attacks.")]
        [SerializeField, Min(1)] private int _attackTicks;

        // The initial values below are also what existing assets get when these fields first appear.
        [Header("Combat — special behaviours")]
        [Tooltip("Closest an enemy can be and still be hit, in tiles. 1 = no minimum. Manganela: 2.")]
        [SerializeField, Min(1)] private int _minAttackRange = 1;

        [Tooltip("Radius of the area hit around the target. 0 = only the target; 1 = 3×3 (Manganela).")]
        [SerializeField, Min(0)] private int _areaRadius;

        [Tooltip("Never walks during a battle (Manganela).")]
        [SerializeField] private bool _isStationary;

        [Tooltip("Damage of the first attack, in percent of a normal hit. 100 = no charge; Cavaleiro: 200 (×2).")]
        [SerializeField, Min(DamageModifier.NeutralPercent)] private int _chargeDamagePercent = DamageModifier.NeutralPercent;

        [Header("Counters")]
        [Tooltip("Extra damage against some classes (doc 03). At most one row per class; leave empty when there is none.")]
        [SerializeField] private DamageModifierEntry[] _damageModifiers = Array.Empty<DamageModifierEntry>();

        // Filled by The First King → Art → Import Art Tables (Content/Tables/UnitArt.csv).
        // Empty = the battle board keeps drawing the placeholder square for this troop.
        [Header("Art")]
        [Tooltip("Standing (\"parado\") loop on the battle grid, pivot at the feet. Element 0 is the standing sprite; " +
                 "one element stands still. Empty = placeholder square. The speed is in the Battle Board Art.")]
        [SerializeField] private Sprite[] _battleIdleFrames = Array.Empty<Sprite>();

        [Tooltip("The drawing looks to the left. The board flips it so the player's troops face right and the Moors face left.")]
        [SerializeField] private bool _battleSpriteFacesLeft;

        public string DisplayName => _displayName;

        /// <summary>The standing loop on the battle grid (element 0 = standing sprite); may be empty or have empty slots.</summary>
        public IReadOnlyList<Sprite> BattleIdleFrames => _battleIdleFrames ?? Array.Empty<Sprite>();

        /// <summary><c>true</c> when <see cref="BattleIdleFrames"/> are drawn looking to the left.</summary>
        public bool BattleSpriteFacesLeft => _battleSpriteFacesLeft;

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

        /// <inheritdoc />
        public int MinAttackRange => _minAttackRange;

        /// <inheritdoc />
        public int AreaRadius => _areaRadius;

        /// <inheritdoc />
        public bool IsStationary => _isStationary;

        /// <inheritdoc />
        public int ChargeDamagePercent => _chargeDamagePercent;

        /// <inheritdoc />
        /// <exception cref="InvalidOperationException">Thrown when a row has a percentage below 1 (an empty row), naming the asset.</exception>
        public IReadOnlyList<DamageModifier> DamageModifiers
        {
            get
            {
                var modifiers = new DamageModifier[_damageModifiers.Length];
                for (int i = 0; i < _damageModifiers.Length; i++)
                {
                    try
                    {
                        modifiers[i] = _damageModifiers[i].ToDomain();
                    }
                    catch (ArgumentOutOfRangeException exception)
                    {
                        throw new InvalidOperationException($"'{name}': row {i} of Damage Modifiers is invalid ({exception.Message}).", exception);
                    }
                }

                return modifiers;
            }
        }
    }
}
