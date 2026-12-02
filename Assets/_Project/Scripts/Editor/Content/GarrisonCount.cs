using System;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// One cell of the garrisons table: how many soldiers of one troop stand in a region.
    /// </summary>
    /// <remarks>
    /// Immutable. The troop is named by its asset name (the "Asset" column of the units table), because the table
    /// is read before any asset is touched.
    /// </remarks>
    public readonly struct GarrisonCount
    {
        /// <summary>
        /// Creates a count.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is less than 1.</exception>
        public GarrisonCount(string unit, int count)
        {
            if (count < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "A garrison count only exists for at least 1 soldier.");
            }

            Unit = unit ?? throw new ArgumentNullException(nameof(unit));
            Count = count;
        }

        /// <summary>The asset name of the troop.</summary>
        public string Unit { get; }

        /// <summary>How many soldiers of that troop. At least 1.</summary>
        public int Count { get; }

        /// <inheritdoc />
        public override string ToString()
        {
            return $"{Count} × {Unit}";
        }
    }
}
