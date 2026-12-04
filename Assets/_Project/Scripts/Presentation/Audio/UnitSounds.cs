using System;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// The own sounds of one troop; an empty one means "use the default".
    /// </summary>
    public sealed class UnitSounds
    {
        /// <exception cref="ArgumentNullException">Thrown when a sound is null (use <see cref="SoundCue.None"/>).</exception>
        public UnitSounds(SoundCue attack, SoundCue areaImpact, SoundCue select, SoundCue death)
        {
            Attack = attack ?? throw new ArgumentNullException(nameof(attack));
            AreaImpact = areaImpact ?? throw new ArgumentNullException(nameof(areaImpact));
            Select = select ?? throw new ArgumentNullException(nameof(select));
            Death = death ?? throw new ArgumentNullException(nameof(death));
        }

        public SoundCue Attack { get; }

        public SoundCue AreaImpact { get; }

        public SoundCue Select { get; }

        public SoundCue Death { get; }
    }
}
