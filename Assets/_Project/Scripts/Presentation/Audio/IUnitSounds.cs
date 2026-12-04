using TheFirstKing.Domain.Units;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// The sounds of each troop. A troop without its own sound gets the default one (by attack range for the attack),
    /// so every troop can be asked; the answer is <see cref="SoundCue.None"/> only when there is no default either.
    /// </summary>
    public interface IUnitSounds
    {
        SoundCue GetAttack(IUnitDefinition unit);

        /// <summary>Where an area attack lands; <see cref="SoundCue.None"/> for troops without one (no default).</summary>
        SoundCue GetAreaImpact(IUnitDefinition unit);

        /// <summary>Training the troop or placing it on the battle grid.</summary>
        SoundCue GetSelect(IUnitDefinition unit);

        SoundCue GetDeath(IUnitDefinition unit);
    }
}
