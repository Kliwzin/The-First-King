using System;
using UnityEngine;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Plays the short sounds on a small pool of AudioSources it creates on its own GameObject (a child of [Bootstrap],
    /// next to the only Audio Listener). It decides only the mechanics: which free source, which variation and pitch
    /// (asked to the <see cref="SoundVariationPicker"/>). When every source is busy, the oldest sound is cut.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SfxPlayer : MonoBehaviour, ISfxPlayer
    {
        [Tooltip("How many effects can sound at the same time.")]
        [SerializeField, Min(1)] private int _voices = 12;

        private AudioSource[] _sources = Array.Empty<AudioSource>();
        private SoundVariationPicker _picker;
        private int _next;

        private void Awake()
        {
            _sources = new AudioSource[_voices];
            for (int i = 0; i < _voices; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = false;
                source.spatialBlend = 0f;
                _sources[i] = source;
            }
        }

        /// <summary>Given by the Composition Root before the first sound.</summary>
        public void Initialize(SoundVariationPicker picker)
        {
            _picker = picker ?? throw new ArgumentNullException(nameof(picker));
        }

        public void Play(SoundCue cue)
        {
            PlayDelayed(cue, 0f);
        }

        public void PlayDelayed(SoundCue cue, float delaySeconds)
        {
            if (cue == null)
            {
                throw new ArgumentNullException(nameof(cue));
            }

            if (cue.IsEmpty)
            {
                return;
            }

            if (_picker == null)
            {
                throw new InvalidOperationException($"{name}: {nameof(SfxPlayer)} was not initialized by the Composition Root.");
            }

            AudioSource source = NextSource();
            source.clip = cue.Clips[_picker.PickClip(cue)];
            source.volume = cue.Volume;
            source.pitch = _picker.PickPitch(cue);
            if (delaySeconds > 0f)
            {
                source.PlayDelayed(delaySeconds);
            }
            else
            {
                source.Play();
            }
        }

        private AudioSource NextSource()
        {
            for (int i = 0; i < _sources.Length; i++)
            {
                int index = (_next + i) % _sources.Length;
                if (!_sources[index].isPlaying)
                {
                    _next = (index + 1) % _sources.Length;
                    return _sources[index];
                }
            }

            // All busy: the round-robin points at the source that started longest ago.
            AudioSource oldest = _sources[_next];
            _next = (_next + 1) % _sources.Length;
            oldest.Stop();
            return oldest;
        }
    }
}
