using System;
using System.Collections.Generic;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// One row of the garrisons table: the soldiers of one region, counted by troop (doc 03, "Guarnições por região").
    /// </summary>
    /// <remarks>Immutable. The tiles are decided later, by <see cref="GarrisonLayout"/>.</remarks>
    public sealed class GarrisonRow
    {
        /// <summary>
        /// Creates a row.
        /// </summary>
        /// <param name="region">The asset name of the region.</param>
        /// <param name="counts">The troops of the garrison, in the order of the table's columns. At least one.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="region"/> or <paramref name="counts"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when <paramref name="counts"/> is empty.</exception>
        public GarrisonRow(string region, IEnumerable<GarrisonCount> counts)
        {
            Region = region ?? throw new ArgumentNullException(nameof(region));
            var copy = new List<GarrisonCount>(counts ?? throw new ArgumentNullException(nameof(counts)));
            if (copy.Count == 0)
            {
                throw new ArgumentException($"The garrison of {region} has no soldier.", nameof(counts));
            }

            Counts = copy.AsReadOnly();
        }

        /// <summary>The asset name of the region.</summary>
        public string Region { get; }

        /// <summary>The troops of the garrison (only those with at least 1), in the order of the table's columns.</summary>
        public IReadOnlyList<GarrisonCount> Counts { get; }

        /// <summary>The number of soldiers.</summary>
        public int Total
        {
            get
            {
                int total = 0;
                foreach (GarrisonCount count in Counts)
                {
                    total += count.Count;
                }

                return total;
            }
        }
    }
}
