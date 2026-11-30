using System.Collections.Generic;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// Strategy: what happens when a unit attacks (single target, area, ...).
    /// </summary>
    /// <remarks>
    /// The behaviour only applies damage and reports it. Taking dead units off the grid and
    /// reporting their death is done by the simulation, so no behaviour can forget it.
    /// </remarks>
    public interface IAttackBehaviour
    {
        /// <summary>
        /// Attacks <paramref name="target"/>. The simulation calls it only when the target is
        /// alive, in range and the attack has recharged.
        /// </summary>
        /// <param name="attacker">The unit attacking.</param>
        /// <param name="target">The chosen enemy.</param>
        /// <param name="grid">The board, for behaviours that hit more than one tile.</param>
        /// <returns>
        /// The events of this attack, in order. A list rather than a lazy sequence,
        /// so the damage is applied even if the caller never reads the events.
        /// </returns>
        IReadOnlyList<BattleEvent> Execute(BattleUnit attacker, BattleUnit target, IReadOnlyBattleGrid grid);
    }
}
