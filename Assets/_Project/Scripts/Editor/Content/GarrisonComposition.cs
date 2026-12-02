using System;
using System.Collections.Generic;
using System.Linq;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// Compares the soldiers a garrison has with the soldiers the table wants, ignoring where they stand.
    /// </summary>
    /// <remarks>
    /// The importer lays a region out again only when its composition changed, so tiles moved by hand in the
    /// Inspector survive a new import of the same numbers.
    /// </remarks>
    public static class GarrisonComposition
    {
        /// <summary>
        /// Returns <c>true</c> when both have the same number of soldiers of each troop, in any order and on any tile.
        /// </summary>
        /// <param name="current">The garrison as it is (one placement per soldier).</param>
        /// <param name="wanted">The troops wanted and how many of each. Counts of 0 are ignored; a troop may appear more than once.</param>
        /// <exception cref="ArgumentNullException">Thrown when a list, or a troop in it, is null.</exception>
        public static bool IsSame(IReadOnlyList<UnitPlacement> current, IReadOnlyList<UnitCount> wanted)
        {
            if (current == null)
            {
                throw new ArgumentNullException(nameof(current));
            }

            if (wanted == null)
            {
                throw new ArgumentNullException(nameof(wanted));
            }

            var wantedByUnit = new Dictionary<IUnitDefinition, int>();
            foreach (UnitCount count in wanted)
            {
                if (count.Unit == null)
                {
                    throw new ArgumentNullException(nameof(wanted), "A wanted troop is null.");
                }

                if (count.Count > 0)
                {
                    wantedByUnit.TryGetValue(count.Unit, out int sum);
                    wantedByUnit[count.Unit] = sum + count.Count;
                }
            }

            IReadOnlyList<UnitCount> currentCounts = UnitCount.CountByKind(current.Select(placement => placement.Unit));
            if (currentCounts.Count != wantedByUnit.Count)
            {
                return false;
            }

            foreach (UnitCount count in currentCounts)
            {
                if (!wantedByUnit.TryGetValue(count.Unit, out int wantedCount) || wantedCount != count.Count)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
