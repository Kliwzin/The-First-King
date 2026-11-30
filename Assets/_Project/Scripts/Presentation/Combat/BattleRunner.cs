using System;
using UnityEngine;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Drives a <see cref="BattlePlayback"/> with Unity's frame time. Idle until <see cref="Play"/> is called;
    /// stops by itself when the battle ends. All the timing rules live in the playback.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BattleRunner : MonoBehaviour
    {
        private BattlePlayback _playback;

        public void Play(BattlePlayback playback)
        {
            if (_playback != null)
            {
                throw new InvalidOperationException($"{name}: a battle is already playing.");
            }

            _playback = playback ?? throw new ArgumentNullException(nameof(playback));
        }

        private void Update()
        {
            if (_playback == null || _playback.IsFinished)
            {
                return;
            }

            _playback.Advance(Time.deltaTime);
        }
    }
}
