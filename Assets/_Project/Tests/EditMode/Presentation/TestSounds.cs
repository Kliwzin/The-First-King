using System.Collections.Generic;
using TheFirstKing.Presentation.Audio;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Test helper: makes small real clips and sounds for the audio tests, and destroys the clips afterwards
    /// (call <see cref="DestroyAll"/> in the [TearDown]).
    /// </summary>
    internal sealed class TestSounds
    {
        private readonly List<Object> _created = new List<Object>();

        public AudioClip Clip(string name)
        {
            AudioClip clip = AudioClip.Create(name, 441, 1, 44100, false);
            _created.Add(clip);
            return clip;
        }

        /// <summary>A sound with <paramref name="variations"/> clips.</summary>
        public SoundCue Cue(string name, int variations = 1, float volume = 1f, float pitchVariation = 0f)
        {
            var clips = new List<AudioClip>();
            for (int i = 0; i < variations; i++)
            {
                clips.Add(Clip($"{name}_{i + 1}"));
            }

            return new SoundCue(clips, volume, pitchVariation);
        }

        public void DestroyAll()
        {
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }
    }
}
