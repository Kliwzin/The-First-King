using System;
using System.Collections.Generic;
using System.Linq;

namespace TheFirstKing.Domain.Economy
{
    /// <summary>
    /// An immutable price made of any combination of resources.
    /// </summary>
    /// <remarks>
    /// The cost is normalized on creation: entries of the same type are summed,
    /// zero entries are dropped and the result is sorted by <see cref="ResourceType"/>.
    /// This guarantees at most one amount per type, so affordability checks are always correct,
    /// and the UI always shows the resources in the same order.
    /// </remarks>
    public sealed class ResourceCost
    {
        private readonly IReadOnlyList<ResourceAmount> _amounts;

        /// <summary>
        /// Creates a cost from the given amounts.
        /// </summary>
        /// <param name="amounts">The amounts that make up the cost. Duplicated types are summed.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="amounts"/> is <c>null</c>.</exception>
        public ResourceCost(params ResourceAmount[] amounts)
            : this((IEnumerable<ResourceAmount>)amounts)
        {
        }

        /// <summary>
        /// Creates a cost from the given amounts.
        /// </summary>
        /// <param name="amounts">The amounts that make up the cost. Duplicated types are summed.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="amounts"/> is <c>null</c>.</exception>
        public ResourceCost(IEnumerable<ResourceAmount> amounts)
        {
            if (amounts == null)
            {
                throw new ArgumentNullException(nameof(amounts));
            }

            ResourceAmount[] normalized = amounts
                .Where(entry => entry.Amount > 0)
                .GroupBy(entry => entry.Type)
                .OrderBy(group => group.Key)
                .Select(group => new ResourceAmount(group.Key, group.Sum(entry => entry.Amount)))
                .ToArray();

            _amounts = Array.AsReadOnly(normalized);
        }

        /// <summary>
        /// A cost with no resources. Anything can afford it.
        /// </summary>
        public static ResourceCost Empty { get; } = new ResourceCost();

        /// <summary>
        /// The amounts of this cost: one per resource type, all greater than zero, sorted by type.
        /// </summary>
        public IReadOnlyList<ResourceAmount> Amounts => _amounts;

        /// <summary>
        /// Returns how much of a resource this cost requires.
        /// </summary>
        /// <param name="type">The resource type.</param>
        /// <returns>The required amount, or zero when the cost does not include that resource.</returns>
        public int Get(ResourceType type)
        {
            foreach (ResourceAmount entry in _amounts)
            {
                if (entry.Type == type)
                {
                    return entry.Amount;
                }
            }

            return 0;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return _amounts.Count == 0 ? "Free" : string.Join(", ", _amounts);
        }
    }
}
