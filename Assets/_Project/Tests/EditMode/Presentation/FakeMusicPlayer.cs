using TheFirstKing.Presentation.Audio;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: remembers the music playing (null after a stop) and how many times it was asked.
    /// </summary>
    internal sealed class FakeMusicPlayer : IMusicPlayer
    {
        public SoundCue Playing { get; private set; }

        public int PlayCount { get; private set; }

        public int StopCount { get; private set; }

        public void Play(SoundCue music)
        {
            Playing = music;
            PlayCount++;
        }

        public void Stop()
        {
            Playing = null;
            StopCount++;
        }
    }
}
