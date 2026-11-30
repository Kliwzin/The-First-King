using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// A list of troops, in display order, plus their names for the screen.
    /// The barracks gets the unlocked troops; the battle gets every troop that can stand on the grid.
    /// </summary>
    public interface IUnitCatalog
    {
        IReadOnlyList<IUnitDefinition> Units { get; }

        /// <exception cref="ArgumentException">Thrown when the definition is not in the catalog.</exception>
        string GetDisplayName(IUnitDefinition unit);
    }
}
