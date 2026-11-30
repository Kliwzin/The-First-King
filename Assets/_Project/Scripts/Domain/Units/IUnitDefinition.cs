using System.Collections.Generic;
using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Domain.Units
{
    /// <summary>
    /// The fixed data of one kind of troop (Espadachim, Lanceiro, ...).
    /// </summary>
    /// <remarks>
    /// Declared in the Domain and implemented by a ScriptableObject in the Data layer.
    /// As with buildings, the definition itself identifies the kind of troop: two troops are of
    /// the same kind when they share the same definition. The name and the art are for the screen
    /// and stay outside this interface.
    /// </remarks>
    public interface IUnitDefinition
    {
        /// <summary>
        /// The price of training one troop of this kind.
        /// </summary>
        ResourceCost TrainingCost { get; }

        /// <summary>
        /// The combat class, used by counters.
        /// </summary>
        UnitClass Class { get; }

        /// <summary>
        /// Health at the start of a battle. At least 1.
        /// </summary>
        int MaxHealth { get; }

        /// <summary>
        /// Damage of one attack, before any modifier. At least 0.
        /// </summary>
        int Damage { get; }

        /// <summary>
        /// How far the troop can hit, in tiles, using Chebyshev distance (a diagonal counts as 1).
        /// 1 means melee. At least 1.
        /// </summary>
        int AttackRange { get; }

        /// <summary>
        /// Battle ticks needed to walk one tile. At least 1 (ignored when <see cref="IsStationary"/>).
        /// </summary>
        int MoveTicks { get; }

        /// <summary>
        /// Battle ticks between two attacks. At least 1.
        /// </summary>
        int AttackTicks { get; }

        /// <summary>
        /// The closest an enemy can be and still be hit, in tiles (Chebyshev). 1 means no minimum
        /// (adjacent enemies can be hit); the Manganela has 2. Between 1 and <see cref="AttackRange"/>.
        /// </summary>
        int MinAttackRange { get; }

        /// <summary>
        /// Radius of the area hit around the target, in tiles (Chebyshev). 0 hits only the target;
        /// 1 hits the 3×3 square centred on it (Manganela). At least 0.
        /// </summary>
        int AreaRadius { get; }

        /// <summary>
        /// <c>true</c> for troops that never walk during a battle (Manganela).
        /// </summary>
        bool IsStationary { get; }

        /// <summary>
        /// Damage of the first attack of the battle, in percent of the normal hit (Cavaleiro: 200 = ×2).
        /// <see cref="DamageModifier.NeutralPercent"/> (100) means no charge. At least 100.
        /// </summary>
        int ChargeDamagePercent { get; }

        /// <summary>
        /// Counters: extra damage against some classes (doc 03), at most one per class.
        /// Empty when the troop has none; never null.
        /// </summary>
        IReadOnlyList<DamageModifier> DamageModifiers { get; }
    }
}
