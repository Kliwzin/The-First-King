using System.Collections.Generic;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// Strategy: how a unit chooses which enemy to go after this tick.
    /// </summary>
    public interface ITargetSelector
    {
        /// <summary>
        /// Chooses a target among the living enemies.
        /// </summary>
        /// <param name="unit">The unit that is choosing.</param>
        /// <param name="enemies">The living units of the other side, in deploy order.</param>
        /// <param name="target">The chosen enemy, or <c>null</c>.</param>
        /// <returns><c>false</c> when no enemy can be chosen; the unit then does nothing this tick.</returns>
        bool TrySelectTarget(BattleUnit unit, IReadOnlyList<BattleUnit> enemies, out BattleUnit target);
    }
}
