using System;
using System.Collections.Generic;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Decides which variation of a sound plays and at what pitch, so the same hit does not sound the same every time:
    /// a random clip, never the one that played last for that sound, and a random pitch inside the sound's range.
    /// </summary>
    public sealed class SoundVariationPicker
    {
        private readonly IRandomProvider _random;
        private readonly Dictionary<SoundCue, int> _lastClip = new Dictionary<SoundCue, int>();

        public SoundVariationPicker(IRandomProvider random)
        {
            _random = random ?? throw new ArgumentNullException(nameof(random));
        }

        /// <summary>
        /// The index of the clip to play. With one clip, always 0; with more, any clip but the last one picked for this sound.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="cue"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the sound has no clip.</exception>
        public int PickClip(SoundCue cue)
        {
            if (cue == null)
            {
                throw new ArgumentNullException(nameof(cue));
            }

            if (cue.IsEmpty)
            {
                throw new ArgumentException("The sound has no clip to pick.", nameof(cue));
            }

            int count = cue.Clips.Count;
            int index;
            if (count == 1)
            {
                index = 0;
            }
            else if (_lastClip.TryGetValue(cue, out int last))
            {
                // One of the other clips: draw among count − 1 and skip the last one.
                index = _random.Next(count - 1);
                if (index >= last)
                {
                    index++;
                }
            }
            else
            {
                index = _random.Next(count);
            }

            _lastClip[cue] = index;
            return index;
        }

        /// <summary>
        /// The pitch to play the sound at: 1 ± its pitch variation (exactly 1 when the variation is 0).
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="cue"/> is null.</exception>
        public float PickPitch(SoundCue cue)
        {
            if (cue == null)
            {
                throw new ArgumentNullException(nameof(cue));
            }

            if (cue.PitchVariation <= 0f)
            {
                return 1f;
            }

            // NextFloat is in [0, 1): mapped to [-1, 1).
            return 1f + ((_random.NextFloat() * 2f) - 1f) * cue.PitchVariation;
        }
    }
}
