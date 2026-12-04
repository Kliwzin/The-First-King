using System;
using System.Collections.Generic;
using TheFirstKing.Data.Audio;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;
using UnityEngine;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Every sound of the game, read once from the audio library asset (T115). Empty Inspector slots are dropped here
    /// (the only place that uses Unity's own null check on clips); a mistake in the asset fails when the game opens,
    /// with the name of the asset.
    /// </summary>
    public sealed class AudioCatalog : IMusicCues, IInterfaceSounds, IVillageSounds, IBattleSounds, IUnitSounds
    {
        private readonly Dictionary<ResourceType, SoundCue> _collect = new Dictionary<ResourceType, SoundCue>();
        private readonly UnitSoundTable _units;

        /// <exception cref="ArgumentNullException">Thrown when <paramref name="library"/> is empty.</exception>
        /// <exception cref="InvalidOperationException">Thrown when a troop slot is empty, or a troop or a resource appears twice.</exception>
        public AudioCatalog(AudioLibrarySO library)
        {
            // Unity's own null check: an empty Inspector slot is not a plain C# null.
            if (library == null)
            {
                throw new ArgumentNullException(nameof(library));
            }

            CampaignMusic = ToCue(library.CampaignMusic);
            BattleMusic = ToCue(library.BattleMusic);
            Click = ToCue(library.Click);
            Error = ToCue(library.Error);
            Build = ToCue(library.Build);
            WorkDone = ToCue(library.WorkDone);
            PassDay = ToCue(library.PassDay);
            CollectDelaySeconds = library.CollectDelaySeconds;
            WorkDoneDelaySeconds = library.WorkDoneDelaySeconds;
            BattleStart = ToCue(library.BattleStart);
            Victory = ToCue(library.Victory);
            Defeat = ToCue(library.Defeat);
            MaxSameSoundPerTick = library.MaxSameSoundPerTick;
            AreaImpactDelaySeconds = library.AreaImpactDelaySeconds;

            ResourceSoundEntry[] collect = library.Collect;
            for (int i = 0; i < collect.Length; i++)
            {
                if (collect[i] == null)
                {
                    continue;
                }

                if (_collect.ContainsKey(collect[i].Resource))
                {
                    throw new InvalidOperationException($"{library.name}: Collect has {collect[i].Resource} twice (element {i}).");
                }

                _collect.Add(collect[i].Resource, ToCue(collect[i].Sound));
            }

            var units = new List<KeyValuePair<IUnitDefinition, UnitSounds>>();
            var seen = new HashSet<IUnitDefinition>();
            UnitSoundEntry[] entries = library.Units;
            for (int i = 0; i < entries.Length; i++)
            {
                UnitSoundEntry entry = entries[i];
                if (entry == null || entry.Unit == null)
                {
                    throw new InvalidOperationException($"{library.name}: Units element {i} has no troop.");
                }

                if (!seen.Add(entry.Unit))
                {
                    throw new InvalidOperationException($"{library.name}: {entry.Unit.name} appears twice in Units (element {i}).");
                }

                var sounds = new UnitSounds(ToCue(entry.Attack), ToCue(entry.AreaImpact), ToCue(entry.Select), ToCue(entry.Death));
                units.Add(new KeyValuePair<IUnitDefinition, UnitSounds>(entry.Unit, sounds));
            }

            _units = new UnitSoundTable(
                units,
                ToCue(library.DefaultMeleeAttack),
                ToCue(library.DefaultRangedAttack),
                ToCue(library.DefaultSelect),
                ToCue(library.DefaultDeath));
        }

        public SoundCue CampaignMusic { get; }

        public SoundCue BattleMusic { get; }

        public SoundCue Click { get; }

        public SoundCue Error { get; }

        public SoundCue Build { get; }

        public SoundCue WorkDone { get; }

        public SoundCue PassDay { get; }

        public float CollectDelaySeconds { get; }

        public float WorkDoneDelaySeconds { get; }

        public SoundCue BattleStart { get; }

        public SoundCue Victory { get; }

        public SoundCue Defeat { get; }

        public int MaxSameSoundPerTick { get; }

        public float AreaImpactDelaySeconds { get; }

        public SoundCue GetCollect(ResourceType resource)
        {
            return _collect.TryGetValue(resource, out SoundCue cue) ? cue : SoundCue.None;
        }

        public SoundCue GetAttack(IUnitDefinition unit) => _units.GetAttack(unit);

        public SoundCue GetAreaImpact(IUnitDefinition unit) => _units.GetAreaImpact(unit);

        public SoundCue GetSelect(IUnitDefinition unit) => _units.GetSelect(unit);

        public SoundCue GetDeath(IUnitDefinition unit) => _units.GetDeath(unit);

        private static SoundCue ToCue(SoundCueEntry entry)
        {
            if (entry == null)
            {
                return SoundCue.None;
            }

            var clips = new List<AudioClip>();
            foreach (AudioClip clip in entry.Clips)
            {
                // Unity's own null check, once: from here on an empty slot is simply not in the list.
                if (clip != null)
                {
                    clips.Add(clip);
                }
            }

            return clips.Count == 0 ? SoundCue.None : new SoundCue(clips, entry.Volume, entry.PitchVariation);
        }
    }
}
