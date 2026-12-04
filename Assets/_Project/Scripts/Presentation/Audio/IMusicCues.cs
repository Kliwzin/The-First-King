namespace TheFirstKing.Presentation.Audio
{
    /// <summary>The two musics of the game.</summary>
    public interface IMusicCues
    {
        /// <summary>Main menu, map and village.</summary>
        SoundCue CampaignMusic { get; }

        /// <summary>The Battle scene, from the deploy until the result.</summary>
        SoundCue BattleMusic { get; }
    }
}
