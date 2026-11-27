using System;

namespace TheFirstKing.Domain.Economy
{
    /// <summary>
    /// An immutable quantity of a single resource type. The quantity is never negative.
    /// </summary>
    public readonly struct ResourceAmount : IEquatable<ResourceAmount>
    {
        /// <summary>
        /// Creates a quantity of a resource.
        /// </summary>
        /// <param name="type">The resource type.</param>
        /// <param name="amount">The quantity. Must be zero or greater.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="amount"/> is negative.</exception>
        public ResourceAmount(ResourceType type, int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "A resource amount cannot be negative.");
            }

            Type = type;
            Amount = amount;
        }

        /// <summary>
        /// The resource type.
        /// </summary>
        public ResourceType Type { get; }

        /// <summary>
        /// The quantity of the resource. Never negative.
        /// </summary>
        public int Amount { get; }

        /// <summary>
        /// Returns <c>true</c> when both operands have the same type and amount.
        /// </summary>
        public static bool operator ==(ResourceAmount left, ResourceAmount right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Returns <c>true</c> when the operands differ in type or amount.
        /// </summary>
        public static bool operator !=(ResourceAmount left, ResourceAmount right)
        {
            return !left.Equals(right);
        }

        /// <inheritdoc />
        public bool Equals(ResourceAmount other)
        {
            return Type == other.Type && Amount == other.Amount;
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is ResourceAmount other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(Type, Amount);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return $"{Amount} {Type}";
        }
    }
}
