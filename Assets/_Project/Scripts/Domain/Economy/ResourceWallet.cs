using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Economy
{
    /// <summary>
    /// Stores the player's resource balances. It only keeps quantities:
    /// it does not know what produces or consumes them.
    /// </summary>
    public sealed class ResourceWallet : IResourceWallet
    {
        private readonly Dictionary<ResourceType, int> _balances = new Dictionary<ResourceType, int>();

        /// <summary>
        /// Creates a wallet with every balance at zero.
        /// </summary>
        public ResourceWallet()
        {
        }

        /// <summary>
        /// Creates a wallet with starting balances. Does not raise <see cref="AmountChanged"/>.
        /// </summary>
        /// <param name="startingAmounts">The starting balances. Duplicated types are summed.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="startingAmounts"/> is <c>null</c>.</exception>
        public ResourceWallet(IEnumerable<ResourceAmount> startingAmounts)
        {
            if (startingAmounts == null)
            {
                throw new ArgumentNullException(nameof(startingAmounts));
            }

            foreach (ResourceAmount entry in startingAmounts)
            {
                _balances[entry.Type] = Get(entry.Type) + entry.Amount;
            }
        }

        /// <inheritdoc />
        public event Action<ResourceType, int> AmountChanged;

        /// <inheritdoc />
        public int Get(ResourceType type)
        {
            return _balances.TryGetValue(type, out int balance) ? balance : 0;
        }

        /// <inheritdoc />
        public bool CanAfford(ResourceCost cost)
        {
            if (cost == null)
            {
                throw new ArgumentNullException(nameof(cost));
            }

            foreach (ResourceAmount price in cost.Amounts)
            {
                if (Get(price.Type) < price.Amount)
                {
                    return false;
                }
            }

            return true;
        }

        /// <inheritdoc />
        public void Add(ResourceType type, int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Cannot add a negative amount. Use TrySpend to remove resources.");
            }

            if (amount == 0)
            {
                return;
            }

            int newBalance = Get(type) + amount;
            _balances[type] = newBalance;
            AmountChanged?.Invoke(type, newBalance);
        }

        /// <inheritdoc />
        public bool TrySpend(ResourceCost cost)
        {
            if (!CanAfford(cost))
            {
                return false;
            }

            foreach (ResourceAmount price in cost.Amounts)
            {
                _balances[price.Type] = Get(price.Type) - price.Amount;
            }

            // Notify only after every balance is updated, so listeners never see a half-paid cost.
            foreach (ResourceAmount price in cost.Amounts)
            {
                AmountChanged?.Invoke(price.Type, Get(price.Type));
            }

            return true;
        }
    }
}
