namespace TheFirstKing.Domain.Units
{
    /// <summary>
    /// The combat class of a kind of troop (doc 03). Counters are written against classes,
    /// so a new troop of an existing class needs no code change.
    /// </summary>
    /// <remarks>
    /// Explicit values: Unity stores enums as integers, so reordering must not change existing assets.
    /// </remarks>
    public enum UnitClass
    {
        /// <summary>Infantaria leve: Lanceiro, Machadeiro, Infante, Guerreiro de Maça.</summary>
        LightInfantry = 0,

        /// <summary>Infantaria pesada: Espadachim, Cavaleiro Templário.</summary>
        HeavyInfantry = 1,

        /// <summary>Atirador: Arqueiro, Besteiro, Arremessador.</summary>
        Ranged = 2,

        /// <summary>Cavalaria: Cavaleiro.</summary>
        Cavalry = 3,

        /// <summary>Cerco: Manganela.</summary>
        Siege = 4
    }
}
