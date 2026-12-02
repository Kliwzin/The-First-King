using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Army
{
    /// <summary>
    /// The troops the player can train: the starting ones (Espadachim, Lanceiro, Arqueiro) and those unlocked
    /// by conquered regions (GDD §5, T25). It only keeps the list; who unlocks is a region reward.
    /// </summary>
    public sealed class UnitUnlocks : IReadOnlyUnitUnlocks
    {
        private readonly List<IUnitDefinition> _units = new List<IUnitDefinition>();

        /// <summary>
        /// Starts with the troops available from the beginning of the campaign.
        /// </summary>
        /// <param name="startingUnits">The starting troops, in display order.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="startingUnits"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the list holds a null or the same troop twice.</exception>
        public UnitUnlocks(IEnumerable<IUnitDefinition> startingUnits)
        {
            if (startingUnits == null)
            {
                throw new ArgumentNullException(nameof(startingUnits));
            }

            foreach (IUnitDefinition unit in startingUnits)
            {
                if (unit == null)
                {
                    throw new ArgumentException("A starting troop is null.", nameof(startingUnits));
                }

                // A repeated troop is a typo in the Inspector: it would show twice at the barracks.
                if (_units.Contains(unit))
                {
                    throw new ArgumentException($"'{unit}' is in the starting troops twice.", nameof(startingUnits));
                }

                _units.Add(unit);
            }

            Units = _units.AsReadOnly();
        }

        /// <inheritdoc />
        public event Action<IUnitDefinition> UnitUnlocked;

        /// <inheritdoc />
        public IReadOnlyList<IUnitDefinition> Units { get; }

        /// <inheritdoc />
        public bool IsUnlocked(IUnitDefinition unit)
        {
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            return _units.Contains(unit);
        }

        /// <summary>
        /// Lets the barracks train a kind of troop and raises <see cref="UnitUnlocked"/>.
        /// A troop that is already unlocked stays where it is, and nothing is raised.
        /// </summary>
        /// <param name="unit">The kind of troop.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        public void Unlock(IUnitDefinition unit)
        {
            if (IsUnlocked(unit))
            {
                return;
            }

            _units.Add(unit);
            UnitUnlocked?.Invoke(unit);
        }
    }
}
