using System;
using UnityEngine;

namespace TheFirstKing.Data.Audio
{
    /// <summary>
    /// Every sound of the game and how it plays: music, interface, village, battle and each troop.
    /// A new or different sound is a change here, never in code. An empty sound plays nothing.
    /// </summary>
    [CreateAssetMenu(fileName = "AudioLibrary", menuName = "The First King/Audio/Audio Library")]
    public sealed class AudioLibrarySO : ScriptableObject
    {
        [Header("Music (looping; the first clip is used)")]
        [Tooltip("Main menu, map and village.")]
        [SerializeField] private SoundCueEntry _campaignMusic = new SoundCueEntry();

        [Tooltip("The Battle scene, from the deploy until the result.")]
        [SerializeField] private SoundCueEntry _battleMusic = new SoundCueEntry();

        [Header("Interface")]
        [Tooltip("Any button. A button with the NoClickSound component stays silent.")]
        [SerializeField] private SoundCueEntry _click = new SoundCueEntry();

        [Tooltip("A click where nothing can be built (red ghost).")]
        [SerializeField] private SoundCueEntry _error = new SoundCueEntry();

        [Header("Village")]
        [Tooltip("A building placed on the grid, and an upgrade started.")]
        [SerializeField] private SoundCueEntry _build = new SoundCueEntry();

        [Tooltip("When the day passes, if at least one work finished (once a day).")]
        [SerializeField] private SoundCueEntry _workDone = new SoundCueEntry();

        [Tooltip("When the day passes (\"Passar o dia\").")]
        [SerializeField] private SoundCueEntry _passDay = new SoundCueEntry();

        [Tooltip("The collection of each resource when the day passes, only with the village on screen (once per resource).")]
        [SerializeField] private ResourceSoundEntry[] _collect = Array.Empty<ResourceSoundEntry>();

        [Tooltip("Seconds after the day passes until the collection sounds play (they follow the collection animation).")]
        [SerializeField, Min(0f)] private float _collectDelaySeconds = 0.25f;

        [Tooltip("Seconds after the day passes until the work-done sound plays (after the bell).")]
        [SerializeField, Min(0f)] private float _workDoneDelaySeconds = 0.5f;

        [Header("Battle")]
        [Tooltip("When the battle starts (\"Confirmar\").")]
        [SerializeField] private SoundCueEntry _battleStart = new SoundCueEntry();

        [SerializeField] private SoundCueEntry _victory = new SoundCueEntry();
        [SerializeField] private SoundCueEntry _defeat = new SoundCueEntry();

        [Tooltip("At most this many copies of the same sound in the same tick (many troops hit at once).")]
        [SerializeField, Min(1)] private int _maxSameSoundPerTick = 2;

        [Tooltip("Seconds between an area attack (the Manganela's shot) and its impact.")]
        [SerializeField, Min(0f)] private float _areaImpactDelaySeconds = 0.35f;

        [Header("Troops")]
        [Tooltip("Attack of a melee troop without its own sound.")]
        [SerializeField] private SoundCueEntry _defaultMeleeAttack = new SoundCueEntry();

        [Tooltip("Attack of a ranged troop without its own sound.")]
        [SerializeField] private SoundCueEntry _defaultRangedAttack = new SoundCueEntry();

        [Tooltip("Death of a troop without its own sound.")]
        [SerializeField] private SoundCueEntry _defaultDeath = new SoundCueEntry();

        [Tooltip("Training or placing a troop without its own sound.")]
        [SerializeField] private SoundCueEntry _defaultSelect = new SoundCueEntry();

        [Tooltip("The sounds of each troop; an empty sound uses the default above.")]
        [SerializeField] private UnitSoundEntry[] _units = Array.Empty<UnitSoundEntry>();

        public SoundCueEntry CampaignMusic => _campaignMusic;

        public SoundCueEntry BattleMusic => _battleMusic;

        public SoundCueEntry Click => _click;

        public SoundCueEntry Error => _error;

        public SoundCueEntry Build => _build;

        public SoundCueEntry WorkDone => _workDone;

        public SoundCueEntry PassDay => _passDay;

        public ResourceSoundEntry[] Collect => _collect ?? Array.Empty<ResourceSoundEntry>();

        public float CollectDelaySeconds => _collectDelaySeconds;

        public float WorkDoneDelaySeconds => _workDoneDelaySeconds;

        public SoundCueEntry BattleStart => _battleStart;

        public SoundCueEntry Victory => _victory;

        public SoundCueEntry Defeat => _defeat;

        public int MaxSameSoundPerTick => _maxSameSoundPerTick;

        public float AreaImpactDelaySeconds => _areaImpactDelaySeconds;

        public SoundCueEntry DefaultMeleeAttack => _defaultMeleeAttack;

        public SoundCueEntry DefaultRangedAttack => _defaultRangedAttack;

        public SoundCueEntry DefaultDeath => _defaultDeath;

        public SoundCueEntry DefaultSelect => _defaultSelect;

        public UnitSoundEntry[] Units => _units ?? Array.Empty<UnitSoundEntry>();
    }
}
