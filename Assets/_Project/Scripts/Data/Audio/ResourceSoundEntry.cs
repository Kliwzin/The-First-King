using System;
using TheFirstKing.Domain.Economy;
using UnityEngine;

namespace TheFirstKing.Data.Audio
{
    /// <summary>
    /// The sound of the collection of one resource when the day passes (wood, stone, food, gold).
    /// </summary>
    [Serializable]
    public sealed class ResourceSoundEntry
    {
        [SerializeField] private ResourceType _resource;
        [SerializeField] private SoundCueEntry _sound = new SoundCueEntry();

        public ResourceType Resource => _resource;

        public SoundCueEntry Sound => _sound;
    }
}
