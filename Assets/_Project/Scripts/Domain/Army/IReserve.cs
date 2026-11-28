using System;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Army
{
    /// <summary>
    /// The troops ready for battle, with permission to add troops. Used by training and,
    /// later, by the battle that sends troops out and brings the survivors back.
    /// </summary>
    public interface IReserve : IReadOnlyReserve
    {
        /// <summary>
        /// Adds troops of a kind.
        /// </summary>
        /// <param name="unit">The kind of troop.</param>
        /// <param name="count">How many. Must be zero or greater; zero does nothing.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is negative.</exception>
        void Add(IUnitDefinition unit, int count);
    }
}
