using System.Collections.Generic;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Audio;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake of the audio catalog: one distinct real sound per slot (made by <see cref="TestSounds"/>),
    /// so a test can tell which one played. Troops get their own sounds with <see cref="WithUnit"/>; any other troop
    /// gets the default melee or ranged attack, death and select, like the real table.
    /// </summary>
    internal sealed class FakeAudioCatalog : IMusicCues, IInterfaceSounds, IVillageSounds, IBattleSounds, IUnitSounds
    {
        private readonly TestSounds _sounds;
        private readonly Dictionary<ResourceType, SoundCue> _collect = new Dictionary<ResourceType, SoundCue>();
        private readonly Dictionary<IUnitDefinition, UnitSounds> _units = new Dictionary<IUnitDefinition, UnitSounds>();

        public FakeAudioCatalog(TestSounds sounds)
        {
            _sounds = sounds;
            CampaignMusic = sounds.Cue("campaign");
            BattleMusic = sounds.Cue("battle");
            Click = sounds.Cue("click");
            Error = sounds.Cue("error");
            Build = sounds.Cue("build");
            WorkDone = sounds.Cue("work_done");
            PassDay = sounds.Cue("pass_day");
            BattleStart = sounds.Cue("battle_start");
            Victory = sounds.Cue("victory");
            Defeat = sounds.Cue("defeat");
            DefaultMeleeAttack = sounds.Cue("melee");
            DefaultRangedAttack = sounds.Cue("ranged");
            DefaultSelect = sounds.Cue("select");
            DefaultDeath = sounds.Cue("death");
            foreach (ResourceType resource in new[] { ResourceType.Wood, ResourceType.Stone, ResourceType.Food, ResourceType.Gold })
            {
                _collect[resource] = sounds.Cue("collect_" + resource);
            }
        }

        public SoundCue CampaignMusic { get; }

        public SoundCue BattleMusic { get; }

        public SoundCue Click { get; }

        public SoundCue Error { get; }

        public SoundCue Build { get; }

        public SoundCue WorkDone { get; }

        public SoundCue PassDay { get; }

        public float CollectDelaySeconds { get; set; } = 0.25f;

        public float WorkDoneDelaySeconds { get; set; } = 0.5f;

        public SoundCue BattleStart { get; }

        public SoundCue Victory { get; }

        public SoundCue Defeat { get; }

        public int MaxSameSoundPerTick { get; set; } = 2;

        public float AreaImpactDelaySeconds { get; set; } = 0.35f;

        public SoundCue DefaultMeleeAttack { get; }

        public SoundCue DefaultRangedAttack { get; }

        public SoundCue DefaultSelect { get; }

        public SoundCue DefaultDeath { get; }

        /// <summary>Gives a troop its own sounds (named after <paramref name="name"/>); returns them.</summary>
        public UnitSounds WithUnit(IUnitDefinition unit, string name, bool withAreaImpact = false)
        {
            var sounds = new UnitSounds(
                _sounds.Cue(name + "_attack"),
                withAreaImpact ? _sounds.Cue(name + "_impact") : SoundCue.None,
                _sounds.Cue(name + "_select"),
                _sounds.Cue(name + "_death"));
            _units[unit] = sounds;
            return sounds;
        }

        public SoundCue GetCollect(ResourceType resource) => _collect[resource];

        public SoundCue GetAttack(IUnitDefinition unit) =>
            _units.TryGetValue(unit, out UnitSounds s) ? s.Attack : unit.AttackRange > 1 ? DefaultRangedAttack : DefaultMeleeAttack;

        public SoundCue GetAreaImpact(IUnitDefinition unit) => _units.TryGetValue(unit, out UnitSounds s) ? s.AreaImpact : SoundCue.None;

        public SoundCue GetSelect(IUnitDefinition unit) => _units.TryGetValue(unit, out UnitSounds s) ? s.Select : DefaultSelect;

        public SoundCue GetDeath(IUnitDefinition unit) => _units.TryGetValue(unit, out UnitSounds s) ? s.Death : DefaultDeath;
    }
}
