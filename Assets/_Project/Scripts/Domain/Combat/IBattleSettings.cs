namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// The general battle numbers (doc 03): grid size, deploy zones and time limit.
    /// </summary>
    /// <remarks>
    /// Declared in the Domain and implemented by the balance config in the Data layer,
    /// so the numbers stay tunable without recompiling.
    /// </remarks>
    public interface IBattleSettings
    {
        /// <summary>
        /// Number of columns of the battle grid. At least 1.
        /// </summary>
        int BattleGridWidth { get; }

        /// <summary>
        /// Number of rows of the battle grid. At least 1.
        /// </summary>
        int BattleGridHeight { get; }

        /// <summary>
        /// Number of ticks after which the battle ends as a defeat of the attacker. At least 1.
        /// </summary>
        int BattleTickLimit { get; }

        /// <summary>
        /// How many columns, counted from the left edge, the attacker (the player) can deploy on. At least 1.
        /// </summary>
        int AttackerDeployColumns { get; }

        /// <summary>
        /// How many columns, counted from the right edge, hold the defenders. At least 1.
        /// The two zones must not overlap.
        /// </summary>
        int DefenderDeployColumns { get; }
    }
}
