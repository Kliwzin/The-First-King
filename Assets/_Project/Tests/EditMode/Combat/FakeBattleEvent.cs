using TheFirstKing.Domain.Combat;

namespace TheFirstKing.Tests.EditMode.Combat
{
    /// <summary>
    /// Hand-written fake: an event of a kind the simulation does not know.
    /// </summary>
    internal sealed class FakeBattleEvent : BattleEvent
    {
        public FakeBattleEvent(BattleUnit unit)
            : base(unit)
        {
        }
    }
}
