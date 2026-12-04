using System.Collections.Generic;
using System.Linq;
using TheFirstKing.Presentation.Audio;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records every sound asked for, in order, with its delay (0 = right away).
    /// </summary>
    internal sealed class FakeSfxPlayer : ISfxPlayer
    {
        public List<SoundCue> Played { get; } = new List<SoundCue>();

        public List<float> Delays { get; } = new List<float>();

        public void Play(SoundCue cue)
        {
            Played.Add(cue);
            Delays.Add(0f);
        }

        public void PlayDelayed(SoundCue cue, float delaySeconds)
        {
            Played.Add(cue);
            Delays.Add(delaySeconds);
        }

        public int Count(SoundCue cue)
        {
            return Played.Count(played => ReferenceEquals(played, cue));
        }

        /// <summary>The delay of the first time <paramref name="cue"/> was asked for.</summary>
        public float DelayOf(SoundCue cue)
        {
            return Delays[Played.FindIndex(played => ReferenceEquals(played, cue))];
        }

        public void Clear()
        {
            Played.Clear();
            Delays.Clear();
        }
    }
}
