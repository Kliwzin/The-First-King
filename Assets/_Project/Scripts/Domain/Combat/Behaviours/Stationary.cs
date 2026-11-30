using System;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Combat.Behaviours
{
    /// <summary>
    /// Never walks (Manganela): the unit stays on its deploy tile for the whole battle and only
    /// attacks enemies that come into range.
    /// </summary>
    public sealed class Stationary : IMovementBehaviour
    {
        /// <inheritdoc />
        public bool TryGetNextStep(BattleUnit unit, BattleUnit target, IReadOnlyBattleGrid grid, out GridPosition nextStep)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            nextStep = unit.Position;
            return false;
        }
    }
}
