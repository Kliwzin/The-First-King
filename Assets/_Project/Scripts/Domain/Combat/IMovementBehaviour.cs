using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// Strategy: where a unit walks when its target is out of range (on foot, or not at all).
    /// </summary>
    /// <remarks>
    /// The behaviour only chooses the tile. The simulation moves the unit on the grid.
    /// </remarks>
    public interface IMovementBehaviour
    {
        /// <summary>
        /// Chooses the next tile, one step away from the unit.
        /// </summary>
        /// <param name="unit">The unit that wants to walk.</param>
        /// <param name="target">The enemy it is going after.</param>
        /// <param name="grid">The board, to avoid taken tiles.</param>
        /// <param name="nextStep">A free neighbouring tile, or the unit's own tile when there is none.</param>
        /// <returns><c>false</c> when the unit stays where it is this tick.</returns>
        bool TryGetNextStep(BattleUnit unit, BattleUnit target, IReadOnlyBattleGrid grid, out GridPosition nextStep);
    }
}
