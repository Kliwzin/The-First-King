using UnityEngine;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Mutes the whole game through the listener's master volume. Unity keeps that volume when a scene reloads,
    /// so "Jogar de novo" keeps the player's choice. Sits on [Bootstrap], next to the only Audio Listener.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AudioListenerOutput : MonoBehaviour, ISoundOutput
    {
        public bool IsMuted => AudioListener.volume <= 0f;

        public void SetMuted(bool muted)
        {
            AudioListener.volume = muted ? 0f : 1f;
        }
    }
}
