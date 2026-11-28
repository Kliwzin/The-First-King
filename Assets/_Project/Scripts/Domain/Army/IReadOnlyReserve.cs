using System;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Army
{
    /// <summary>
    /// Read-only view of the troops ready for battle. Used by whoever only displays them.
    /// </summary>
    public interface IReadOnlyReserve
    {
        /// <summary>
        /// Raised after the number of troops of a kind changes.
        /// The arguments are the kind of troop and its new count.
        /// </summary>
        event Action<IUnitDefinition, int> CountChanged;

        /// <summary>
        /// Returns how many troops of a kind are in the reserve.
        /// </summary>
        /// <param name="unit">The kind of troop.</param>
        /// <returns>The count. Zero for a kind that was never added.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is <c>null</c>.</exception>
        int GetCount(IUnitDefinition unit);
    }
}
