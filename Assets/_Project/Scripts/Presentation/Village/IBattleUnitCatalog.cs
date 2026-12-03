using System;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The troops that can stand on the battle grid, with their names and their art.
    /// Only the battle board needs the art, so the other screens keep the smaller <see cref="IUnitCatalog"/>.
    /// </summary>
    public interface IBattleUnitCatalog : IUnitCatalog
    {
        /// <summary>The troop's sprite on the battle grid, or <see cref="UnitArt.None"/> when it has none yet.</summary>
        /// <exception cref="ArgumentException">Thrown when the definition is not in the catalog.</exception>
        UnitArt GetBattleArt(IUnitDefinition unit);
    }
}
