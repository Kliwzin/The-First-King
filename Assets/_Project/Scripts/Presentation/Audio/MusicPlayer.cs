using UnityEngine;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Loops one music on its own AudioSource (a child of [Bootstrap], so it survives the scene changes of a battle).
    /// Asking for the music already playing keeps it going.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class MusicPlayer : MonoBehaviour, IMusicPlayer
    {
        private AudioSource _source;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.loop = true;
            _source.spatialBlend = 0f;
        }

        public void Play(SoundCue music)
        {
            if (music == null || music.IsEmpty)
            {
                Stop();
                return;
            }

            AudioClip clip = music.Clips[0];
            _source.volume = music.Volume;
            if (ReferenceEquals(_source.clip, clip) && _source.isPlaying)
            {
                return;
            }

            _source.clip = clip;
            _source.loop = true;
            _source.Play();
        }

        public void Stop()
        {
            _source.Stop();
        }
    }
}
