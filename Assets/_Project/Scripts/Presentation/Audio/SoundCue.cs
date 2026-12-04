using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// One sound of the game, ready to play: its variations, volume and random pitch range.
    /// Made by the audio catalog from the Inspector data; presenters only pass it to a player.
    /// </summary>
    public sealed class SoundCue
    {
        /// <summary>A sound without clips: playing it does nothing.</summary>
        public static readonly SoundCue None = new SoundCue(Array.Empty<AudioClip>(), 1f, 0f);

        /// <param name="clips">The variations (already without empty Inspector slots — the catalog removes them).</param>
        /// <param name="volume">0 to 1.</param>
        /// <param name="pitchVariation">0 to 0.5: how far the pitch may go up or down, as a fraction.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="clips"/> is null or holds a null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the volume or the pitch variation is out of range.</exception>
        public SoundCue(IEnumerable<AudioClip> clips, float volume, float pitchVariation)
        {
            if (clips == null)
            {
                throw new ArgumentNullException(nameof(clips));
            }

            if (volume < 0f || volume > 1f)
            {
                throw new ArgumentOutOfRangeException(nameof(volume), volume, "The volume goes from 0 to 1.");
            }

            if (pitchVariation < 0f || pitchVariation > 0.5f)
            {
                throw new ArgumentOutOfRangeException(nameof(pitchVariation), pitchVariation, "The pitch variation goes from 0 to 0.5.");
            }

            AudioClip[] copy = clips.ToArray();
            if (copy.Any(clip => ReferenceEquals(clip, null)))
            {
                throw new ArgumentNullException(nameof(clips), "A sound cannot hold an empty clip.");
            }

            Clips = Array.AsReadOnly(copy);
            Volume = volume;
            PitchVariation = pitchVariation;
        }

        public IReadOnlyList<AudioClip> Clips { get; }

        public float Volume { get; }

        public float PitchVariation { get; }

        /// <summary><c>true</c> when there is nothing to play.</summary>
        public bool IsEmpty => Clips.Count == 0;
    }
}
