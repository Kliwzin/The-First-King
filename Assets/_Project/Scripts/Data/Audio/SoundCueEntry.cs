using System;
using UnityEngine;

namespace TheFirstKing.Data.Audio
{
    /// <summary>
    /// One sound of the game as set in the Inspector: its clips (variations the game picks from), how loud it plays
    /// (in dB, 0 = the file as it is) and how much its pitch may change at random each time.
    /// No clip = silence (the game simply plays nothing). Every field at zero = the file as it is, every time.
    /// </summary>
    [Serializable]
    public sealed class SoundCueEntry
    {
        [Tooltip("Variations of the same sound; the game picks one each time, never the same one twice in a row. Empty = silence.")]
        [SerializeField] private AudioClip[] _clips = Array.Empty<AudioClip>();

        // In decibels, with 0 = the file as it is: a list element the Inspector creates has every field at zero,
        // and zero must mean "full volume", never "silent" (T115).
        [Tooltip("Volume in dB: 0 = the file as it is; -6 ≈ half; -30 = almost silent.")]
        [SerializeField, Range(-30f, 0f)] private float _volumeDb;

        [Tooltip("Random change of pitch each time it plays, as a fraction: 0.05 = up to 5% higher or lower. 0 = always the same.")]
        [SerializeField, Range(0f, 0.5f)] private float _pitchVariation;

        public AudioClip[] Clips => _clips ?? Array.Empty<AudioClip>();

        /// <summary>The volume as a factor from 0 to 1 (0 dB = 1).</summary>
        public float Volume => Mathf.Pow(10f, Mathf.Clamp(_volumeDb, -30f, 0f) / 20f);

        public float PitchVariation => _pitchVariation;
    }
}
