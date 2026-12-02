namespace TheFirstKing.Domain.Game
{
    /// <summary>
    /// How the campaign stands (GDD §12, T10).
    /// </summary>
    public enum GameOutcome
    {
        /// <summary>The campaign is still being played.</summary>
        InProgress = 0,

        /// <summary>The player conquered every region.</summary>
        Victory = 1,

        /// <summary>The last day ended before every region was conquered.</summary>
        Defeat = 2
    }
}
