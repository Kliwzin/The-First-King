using System;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// Turns a troop definition into a battle unit with its behaviours.
    /// Declared here and implemented in <c>Combat/Behaviours</c>, so code in this folder
    /// (such as <see cref="BattleDeployment"/>) creates units without knowing the behaviours (T51).
    /// </summary>
    public interface IBattleUnitFactory
    {
        /// <summary>
        /// Creates a unit with full health at <paramref name="position"/>.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="definition"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when a stat of the definition is out of range.</exception>
        BattleUnit Create(IUnitDefinition definition, BattleSide side, GridPosition position);
    }
}
