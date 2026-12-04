namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Plays one looping music at a time. Asking for the music already playing keeps it going (no restart).
    /// </summary>
    public interface IMusicPlayer
    {
        /// <summary>Loops the first clip of the sound; an empty sound stops the music.</summary>
        void Play(SoundCue music);

        void Stop();
    }
}
