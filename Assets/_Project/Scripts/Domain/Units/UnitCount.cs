using System;
using System.Collections.Generic;

namespace TheFirstKing.Domain.Units
{
    /// <summary>
    /// A kind of troop and how many of it, e.g. "2 Espadachins" in the losses of a battle.
    /// </summary>
    /// <remarks>
    /// Immutable. Troops are counted by kind because a troop has no identity outside a battle:
    /// the reserve only knows how many of each kind it holds. Two counts are equal when they have
    /// the same kind (the same definition) and the same number.
    /// </remarks>
    public readonly struct UnitCount : IEquatable<UnitCount>
    {
        /// <summary>
        /// Creates a count.
        /// </summary>
        /// <param name="unit">The kind of troop.</param>
        /// <param name="count">How many. Zero or greater.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is negative.</exception>
        public UnitCount(IUnitDefinition unit, int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "A count of troops cannot be negative.");
            }

            Unit = unit ?? throw new ArgumentNullException(nameof(unit));
            Count = count;
        }

        /// <summary>
        /// The kind of troop.
        /// </summary>
        public IUnitDefinition Unit { get; }

        /// <summary>
        /// How many troops of that kind.
        /// </summary>
        public int Count { get; }

        /// <summary>
        /// Counts troops by kind, e.g. a garrison or the dead of a battle.
        /// </summary>
        /// <param name="units">One entry per troop.</param>
        /// <returns>One count per kind, in the order each kind first appears. Empty for no troops.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="units"/> or one of its items is null.</exception>
        public static IReadOnlyList<UnitCount> CountByKind(IEnumerable<IUnitDefinition> units)
        {
            if (units == null)
            {
                throw new ArgumentNullException(nameof(units));
            }

            // Kinds in the order they first appear, so a list on the screen follows the deploy or the garrison.
            var kinds = new List<IUnitDefinition>();
            var counts = new Dictionary<IUnitDefinition, int>();
            foreach (IUnitDefinition unit in units)
            {
                if (unit == null)
                {
                    throw new ArgumentNullException(nameof(units), "A troop in the list is null.");
                }

                if (counts.TryGetValue(unit, out int count))
                {
                    counts[unit] = count + 1;
                }
                else
                {
                    kinds.Add(unit);
                    counts.Add(unit, 1);
                }
            }

            var result = new UnitCount[kinds.Count];
            for (int i = 0; i < kinds.Count; i++)
            {
                result[i] = new UnitCount(kinds[i], counts[kinds[i]]);
            }

            return Array.AsReadOnly(result);
        }

        /// <summary>
        /// Returns <c>true</c> when both counts have the same kind and the same number.
        /// </summary>
        public static bool operator ==(UnitCount left, UnitCount right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Returns <c>true</c> when the counts differ in kind or number.
        /// </summary>
        public static bool operator !=(UnitCount left, UnitCount right)
        {
            return !left.Equals(right);
        }

        /// <inheritdoc />
        public bool Equals(UnitCount other)
        {
            return Unit == other.Unit && Count == other.Count;
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is UnitCount other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(Unit, Count);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return $"{Count} × {Unit}";
        }
    }
}
