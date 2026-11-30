using System;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Army
{
    /// <summary>
    /// The troops ready for battle, with permission to change them. Training adds troops;
    /// the battle deployment takes them out and gives them back.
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

        /// <summary>
        /// Takes troops of a kind out of the reserve, all or nothing.
        /// </summary>
        /// <param name="unit">The kind of troop.</param>
        /// <param name="count">How many. Must be zero or greater; zero does nothing and succeeds.</param>
        /// <returns><c>false</c> when there are fewer troops than asked; the reserve does not change.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is negative.</exception>
        bool TryRemove(IUnitDefinition unit, int count);
    }
}
