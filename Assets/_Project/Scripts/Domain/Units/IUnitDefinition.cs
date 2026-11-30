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
        /// Battle ticks needed to walk one tile. At least 1.
        /// </summary>
        int MoveTicks { get; }

        /// <summary>
        /// Battle ticks between two attacks. At least 1.
        /// </summary>
        int AttackTicks { get; }
    }
}
