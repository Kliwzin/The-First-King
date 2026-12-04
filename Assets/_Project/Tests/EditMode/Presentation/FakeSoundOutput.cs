using TheFirstKing.Presentation.Audio;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>Hand-written fake: the muted state, as the test sets it.</summary>
    internal sealed class FakeSoundOutput : ISoundOutput
    {
        public FakeSoundOutput(bool isMuted = false)
        {
            IsMuted = isMuted;
        }

        public bool IsMuted { get; private set; }

        public void SetMuted(bool muted)
        {
            IsMuted = muted;
        }
    }
}
