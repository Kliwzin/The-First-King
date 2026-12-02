using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Army
{
    /// <summary>
    /// Read-only view of the troops the player can train and send to battle (T25: troops are unlocked by regions).
    /// Used by the barracks and the reserve list.
    /// </summary>
    public interface IReadOnlyUnitUnlocks
    {
        /// <summary>
        /// Raised after a new kind of troop is unlocked. The argument is that troop.
        /// </summary>
        event Action<IUnitDefinition> UnitUnlocked;

        /// <summary>
        /// The unlocked troops: the starting ones in the order given, then the others in the order they were unlocked.
        /// The list follows new unlocks.
        /// </summary>
        IReadOnlyList<IUnitDefinition> Units { get; }

        /// <summary>
        /// Tells whether a kind of troop can be trained.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        bool IsUnlocked(IUnitDefinition unit);
    }
}
