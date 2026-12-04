using System;
using TheFirstKing.Data.Definitions;
using UnityEngine;

namespace TheFirstKing.Data.Audio
{
    /// <summary>
    /// The sounds of one troop. An empty sound falls back to the defaults of the audio library
    /// (melee or ranged attack, death, select), so a troop without its own sounds is never silent.
    /// </summary>
    [Serializable]
    public sealed class UnitSoundEntry
    {
        [SerializeField] private UnitDefinitionSO _unit;

        [Tooltip("When the troop attacks (for the Manganela: the shot).")]
        [SerializeField] private SoundCueEntry _attack = new SoundCueEntry();

        [Tooltip("Only for troops with area damage: where the shot lands, a moment after the attack.")]
        [SerializeField] private SoundCueEntry _areaImpact = new SoundCueEntry();

        [Tooltip("When the troop is trained in the barracks and when it is placed on the battle grid.")]
        [SerializeField] private SoundCueEntry _select = new SoundCueEntry();

        [Tooltip("When the troop dies.")]
        [SerializeField] private SoundCueEntry _death = new SoundCueEntry();

        public UnitDefinitionSO Unit => _unit;

        public SoundCueEntry Attack => _attack;

        public SoundCueEntry AreaImpact => _areaImpact;

        public SoundCueEntry Select => _select;

        public SoundCueEntry Death => _death;
    }
}
