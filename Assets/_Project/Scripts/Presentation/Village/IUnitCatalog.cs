using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The troops the barracks can train, in menu order, plus their names for the screen.
    /// </summary>
    public interface IUnitCatalog
    {
        IReadOnlyList<IUnitDefinition> Units { get; }

        /// <exception cref="ArgumentException">Thrown when the definition is not in the catalog.</exception>
        string GetDisplayName(IUnitDefinition unit);
    }
}
