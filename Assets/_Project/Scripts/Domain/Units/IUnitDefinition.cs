using TheFirstKing.Domain.Economy;

namespace TheFirstKing.Domain.Units
{
    /// <summary>
    /// The fixed data of one kind of troop (Espadachim, Lanceiro, ...).
    /// </summary>
    /// <remarks>
    /// Declared in the Domain and implemented by a ScriptableObject in the Data layer.
    /// As with buildings, the definition itself identifies the kind of troop: two troops are of
    /// the same kind when they share the same definition. Combat stats join this interface
    /// when the battle is built; for now only training needs it.
    /// </remarks>
    public interface IUnitDefinition
    {
        /// <summary>
        /// The price of training one troop of this kind.
        /// </summary>
        ResourceCost TrainingCost { get; }
    }
}
