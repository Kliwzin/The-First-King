namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Plays short sounds. It decides nothing about when: presenters call it when their event happens.
    /// An empty sound is ignored.
    /// </summary>
    public interface ISfxPlayer
    {
        void Play(SoundCue cue);

        /// <summary>Plays the sound after <paramref name="delaySeconds"/> (screen time).</summary>
        void PlayDelayed(SoundCue cue, float delaySeconds);
    }
}
