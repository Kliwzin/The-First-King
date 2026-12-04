using System;
using TheFirstKing.Presentation.Audio;

namespace TheFirstKing.Infrastructure.Bootstrap
{
    /// <summary>
    /// What the battle flow needs to sound: the music, the effects player and the sounds of the catalog.
    /// One object instead of five constructor parameters.
    /// </summary>
    public sealed class BattleAudio
    {
        public BattleAudio(GameMusic music, ISfxPlayer sfx, IInterfaceSounds interfaceSounds, IUnitSounds unitSounds, IBattleSounds battleSounds)
        {
            Music = music ?? throw new ArgumentNullException(nameof(music));
            Sfx = sfx ?? throw new ArgumentNullException(nameof(sfx));
            InterfaceSounds = interfaceSounds ?? throw new ArgumentNullException(nameof(interfaceSounds));
            UnitSounds = unitSounds ?? throw new ArgumentNullException(nameof(unitSounds));
            BattleSounds = battleSounds ?? throw new ArgumentNullException(nameof(battleSounds));
        }

        public GameMusic Music { get; }

        public ISfxPlayer Sfx { get; }

        public IInterfaceSounds InterfaceSounds { get; }

        public IUnitSounds UnitSounds { get; }

        public IBattleSounds BattleSounds { get; }
    }
}
