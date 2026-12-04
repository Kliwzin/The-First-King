namespace TheFirstKing.Presentation.Audio
{
    /// <summary>Sounds of a battle that belong to no troop, and how the battle mixes its sounds.</summary>
    public interface IBattleSounds
    {
        /// <summary>The battle starts ("Confirmar").</summary>
        SoundCue BattleStart { get; }

        SoundCue Victory { get; }

        SoundCue Defeat { get; }

        /// <summary>At most this many copies of the same sound start in one tick (at least 1).</summary>
        int MaxSameSoundPerTick { get; }

        /// <summary>Seconds between an area attack and its impact.</summary>
        float AreaImpactDelaySeconds { get; }
    }
}
