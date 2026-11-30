namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// How a battle stands.
    /// </summary>
    public enum BattleOutcome
    {
        /// <summary>Both sides still have units and the time limit was not reached.</summary>
        InProgress = 0,

        /// <summary>Every defender died: the region is conquered.</summary>
        AttackerVictory = 1,

        /// <summary>Every attacker died, or the time limit was reached.</summary>
        DefenderVictory = 2
    }
}
