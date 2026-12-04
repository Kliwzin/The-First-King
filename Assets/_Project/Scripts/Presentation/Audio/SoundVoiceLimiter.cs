using System;
using System.Collections.Generic;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Limits how many copies of the same sound start together. With up to 18 troops a side, a tick can have
    /// a dozen identical hits; past the limit they add noise, not information. A batch is one tick of the battle.
    /// </summary>
    public sealed class SoundVoiceLimiter
    {
        private readonly int _maxPerSound;
        private readonly Dictionary<SoundCue, int> _started = new Dictionary<SoundCue, int>();

        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxPerSound"/> is below 1.</exception>
        public SoundVoiceLimiter(int maxPerSound)
        {
            if (maxPerSound < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxPerSound), maxPerSound, "At least one copy of a sound must be allowed.");
            }

            _maxPerSound = maxPerSound;
        }

        public int MaxPerSound => _maxPerSound;

        /// <summary>Starts a new batch: every sound can play again up to the limit.</summary>
        public void StartBatch()
        {
            _started.Clear();
        }

        /// <summary>
        /// <c>true</c> (and counts it) when one more copy of this sound may start in the current batch.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="cue"/> is null.</exception>
        public bool TryAcquire(SoundCue cue)
        {
            if (cue == null)
            {
                throw new ArgumentNullException(nameof(cue));
            }

            _started.TryGetValue(cue, out int started);
            if (started >= _maxPerSound)
            {
                return false;
            }

            _started[cue] = started + 1;
            return true;
        }
    }
}
