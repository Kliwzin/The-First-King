namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// How much damage one hit deals. Kept apart from the attack behaviours so counters
    /// (e.g. Lanceiro ×2 against cavalry) can be added by swapping the calculator,
    /// without touching any attack.
    /// </summary>
    public interface IDamageCalculator
    {
        /// <summary>
        /// The damage <paramref name="attacker"/> deals to <paramref name="target"/> with one hit. At least 0.
        /// </summary>
        int Calculate(BattleUnit attacker, BattleUnit target);
    }
}
