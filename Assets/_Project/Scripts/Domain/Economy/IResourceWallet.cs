using System;

namespace TheFirstKing.Domain.Economy
{
    /// <summary>
    /// The player's resources with permission to change them. Used by the services
    /// that produce and spend resources (production, construction, training).
    /// </summary>
    public interface IResourceWallet : IReadOnlyResourceWallet
    {
        /// <summary>
        /// Adds a quantity of a resource.
        /// </summary>
        /// <param name="type">The resource type.</param>
        /// <param name="amount">The quantity to add. Must be zero or greater; zero does nothing.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="amount"/> is negative.</exception>
        void Add(ResourceType type, int amount);

        /// <summary>
        /// Spends a cost if, and only if, all of it can be paid.
        /// </summary>
        /// <param name="cost">The cost to pay.</param>
        /// <returns><c>true</c> when the cost was paid; <c>false</c> when it could not be afforded,
        /// in which case no balance changes.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="cost"/> is <c>null</c>.</exception>
        bool TrySpend(ResourceCost cost);
    }
}
