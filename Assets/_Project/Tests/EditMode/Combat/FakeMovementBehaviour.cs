using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Tests.EditMode.Combat
{
    /// <summary>
    /// Hand-written fake: a unit that never walks. Counts how often it was asked.
    /// </summary>
    internal sealed class FakeMovementBehaviour : IMovementBehaviour
    {
        public int Calls { get; private set; }

        public bool TryGetNextStep(BattleUnit unit, BattleUnit target, IReadOnlyBattleGrid grid, out GridPosition nextStep)
        {
            Calls++;
            nextStep = unit.Position;
            return false;
        }
    }
}
