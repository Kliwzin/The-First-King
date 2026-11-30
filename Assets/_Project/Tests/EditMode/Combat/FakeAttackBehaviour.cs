using System.Collections.Generic;
using TheFirstKing.Domain.Combat;

namespace TheFirstKing.Tests.EditMode.Combat
{
    /// <summary>
    /// Hand-written fake: an attack that deals no damage and reports a <see cref="FakeBattleEvent"/>,
    /// to show that the simulation runs whatever behaviour a unit has.
    /// </summary>
    internal sealed class FakeAttackBehaviour : IAttackBehaviour
    {
        public int Calls { get; private set; }

        public BattleUnit LastTarget { get; private set; }

        public IReadOnlyList<BattleEvent> Execute(BattleUnit attacker, BattleUnit target, IReadOnlyBattleGrid grid)
        {
            Calls++;
            LastTarget = target;
            return new BattleEvent[] { new FakeBattleEvent(attacker) };
        }
    }
}
