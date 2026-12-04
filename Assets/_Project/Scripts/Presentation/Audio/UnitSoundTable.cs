using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// The rule of the troops' sounds: the troop's own sound when it has one, otherwise the default —
    /// for the attack, melee (attack range 1) or ranged (longer range), the same split as the battle (T50).
    /// </summary>
    public sealed class UnitSoundTable : IUnitSounds
    {
        private readonly Dictionary<IUnitDefinition, UnitSounds> _units;
        private readonly SoundCue _defaultMeleeAttack;
        private readonly SoundCue _defaultRangedAttack;
        private readonly SoundCue _defaultSelect;
        private readonly SoundCue _defaultDeath;

        /// <param name="units">Each troop with its own sounds; a troop may appear only once.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument, a troop or its sounds are null.</exception>
        /// <exception cref="ArgumentException">Thrown when a troop appears twice.</exception>
        public UnitSoundTable(
            IEnumerable<KeyValuePair<IUnitDefinition, UnitSounds>> units,
            SoundCue defaultMeleeAttack,
            SoundCue defaultRangedAttack,
            SoundCue defaultSelect,
            SoundCue defaultDeath)
        {
            if (units == null)
            {
                throw new ArgumentNullException(nameof(units));
            }

            _defaultMeleeAttack = defaultMeleeAttack ?? throw new ArgumentNullException(nameof(defaultMeleeAttack));
            _defaultRangedAttack = defaultRangedAttack ?? throw new ArgumentNullException(nameof(defaultRangedAttack));
            _defaultSelect = defaultSelect ?? throw new ArgumentNullException(nameof(defaultSelect));
            _defaultDeath = defaultDeath ?? throw new ArgumentNullException(nameof(defaultDeath));

            _units = new Dictionary<IUnitDefinition, UnitSounds>();
            foreach (KeyValuePair<IUnitDefinition, UnitSounds> pair in units)
            {
                if (pair.Key == null)
                {
                    throw new ArgumentNullException(nameof(units), "A troop of the sound table is null.");
                }

                if (pair.Value == null)
                {
                    throw new ArgumentNullException(nameof(units), $"The sounds of {pair.Key} are null.");
                }

                if (_units.ContainsKey(pair.Key))
                {
                    throw new ArgumentException($"{pair.Key} appears twice in the sound table.", nameof(units));
                }

                _units.Add(pair.Key, pair.Value);
            }
        }

        public SoundCue GetAttack(IUnitDefinition unit)
        {
            SoundCue own = Own(unit)?.Attack;
            if (own != null && !own.IsEmpty)
            {
                return own;
            }

            return unit.AttackRange > 1 ? _defaultRangedAttack : _defaultMeleeAttack;
        }

        public SoundCue GetAreaImpact(IUnitDefinition unit)
        {
            return Own(unit)?.AreaImpact ?? SoundCue.None;
        }

        public SoundCue GetSelect(IUnitDefinition unit)
        {
            SoundCue own = Own(unit)?.Select;
            return own != null && !own.IsEmpty ? own : _defaultSelect;
        }

        public SoundCue GetDeath(IUnitDefinition unit)
        {
            SoundCue own = Own(unit)?.Death;
            return own != null && !own.IsEmpty ? own : _defaultDeath;
        }

        private UnitSounds Own(IUnitDefinition unit)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            return _units.TryGetValue(unit, out UnitSounds sounds) ? sounds : null;
        }
    }
}
