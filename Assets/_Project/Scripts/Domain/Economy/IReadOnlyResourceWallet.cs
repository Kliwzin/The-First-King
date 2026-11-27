using System;

namespace TheFirstKing.Domain.Economy
{
    /// <summary>
    /// Read-only view of the player's resources. Used by whoever only needs to display
    /// or check balances, such as the HUD.
    /// </summary>
    public interface IReadOnlyResourceWallet
    {
        /// <summary>
        /// Raised after the balance of a resource changes.
        /// The arguments are the resource type and its new balance.
        /// </summary>
        event Action<ResourceType, int> AmountChanged;

        /// <summary>
        /// Returns the current balance of a resource.
        /// </summary>
        /// <param name="type">The resource type.</param>
        /// <returns>The balance. Never negative.</returns>
        int Get(ResourceType type);

        /// <summary>
        /// Checks whether the current balances cover a cost.
        /// </summary>
        /// <param name="cost">The cost to check.</param>
        /// <returns><c>true</c> when every resource of the cost is available.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="cost"/> is <c>null</c>.</exception>
        bool CanAfford(ResourceCost cost);
    }
}
