using System;
using System.Collections.Generic;
using System.Linq;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Editor.Content
{
    /// <summary>
    /// Puts the soldiers of a garrison on the tiles of the defender's zone, by a rule simple enough to predict
    /// and to fix by hand afterwards.
    /// </summary>
    /// <remarks>
    /// The rule: melee troops (range 1) fill the zone from the front column (the one facing the player) to the back;
    /// ranged troops fill it from the back column to the front, the longest range first, so archers stand behind
    /// the infantry. Inside a column, tiles fill from the middle rows to the edges (on 6 rows: 2, 3, 1, 4, 0, 5),
    /// so a small garrison stands in the centre. Melee troops keep the order they are given (the order of the
    /// table's columns). The grid and the zone come from the <see cref="IBattleSettings"/> of the balance config.
    /// </remarks>
    public sealed class GarrisonLayout
    {
        // Range 1 is melee (T50): the same line the battle factory draws between melee and ranged attacks.
        private const int MeleeRange = 1;

        private readonly IReadOnlyList<GridPosition> _frontToBack;
        private readonly IReadOnlyList<GridPosition> _backToFront;

        /// <summary>
        /// Creates the layout for a battle grid.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="settings"/> is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the grid or the defender's zone is empty, or the zone is wider than the grid.</exception>
        public GarrisonLayout(IBattleSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            int width = settings.BattleGridWidth;
            int height = settings.BattleGridHeight;
            int zoneColumns = settings.DefenderDeployColumns;
            if (width < 1 || height < 1 || zoneColumns < 1 || zoneColumns > width)
            {
                throw new ArgumentException(
                    $"A {width}×{height} grid with a defender zone of {zoneColumns} columns has no room for a garrison.",
                    nameof(settings));
            }

            int frontColumn = width - zoneColumns;
            int backColumn = width - 1;
            IReadOnlyList<int> rows = RowsFromTheMiddle(height);
            _frontToBack = Tiles(Enumerable.Range(frontColumn, zoneColumns), rows);
            _backToFront = Tiles(Enumerable.Range(frontColumn, zoneColumns).Reverse(), rows);
        }

        /// <summary>How many soldiers fit in the defender's zone (one per tile).</summary>
        public int Capacity => _frontToBack.Count;

        /// <summary>
        /// Places every soldier of a garrison.
        /// </summary>
        /// <param name="garrison">The troops and how many of each. Counts of 0 are skipped.</param>
        /// <returns>One placement per soldier: the melee ones first, then the ranged ones, each group in the order placed.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="garrison"/> or a troop in it is null.</exception>
        /// <exception cref="ArgumentException">Thrown when there are more soldiers than tiles in the zone.</exception>
        public IReadOnlyList<UnitPlacement> Place(IReadOnlyList<UnitCount> garrison)
        {
            if (garrison == null)
            {
                throw new ArgumentNullException(nameof(garrison));
            }

            int total = 0;
            foreach (UnitCount count in garrison)
            {
                if (count.Unit == null)
                {
                    throw new ArgumentNullException(nameof(garrison), "A troop of the garrison is null.");
                }

                total += count.Count;
            }

            if (total > Capacity)
            {
                throw new ArgumentException($"The garrison has {total} soldiers, but the defender's zone has only {Capacity} tiles.", nameof(garrison));
            }

            var taken = new HashSet<GridPosition>();
            var placements = new List<UnitPlacement>(total);
            IEnumerable<UnitCount> melee = garrison.Where(count => count.Unit.AttackRange <= MeleeRange);

            // OrderByDescending is stable: troops with the same range keep the order they were given.
            IEnumerable<UnitCount> ranged = garrison
                .Where(count => count.Unit.AttackRange > MeleeRange)
                .OrderByDescending(count => count.Unit.AttackRange);

            PlaceGroup(melee, _frontToBack, taken, placements);
            PlaceGroup(ranged, _backToFront, taken, placements);
            return placements.AsReadOnly();
        }

        private static void PlaceGroup(IEnumerable<UnitCount> group, IReadOnlyList<GridPosition> tiles, HashSet<GridPosition> taken, List<UnitPlacement> placements)
        {
            int next = 0;
            foreach (UnitCount count in group)
            {
                for (int i = 0; i < count.Count; i++)
                {
                    // The total was checked against the capacity, so a free tile always exists.
                    while (taken.Contains(tiles[next]))
                    {
                        next++;
                    }

                    taken.Add(tiles[next]);
                    placements.Add(new UnitPlacement(count.Unit, tiles[next]));
                }
            }
        }

        private static IReadOnlyList<int> RowsFromTheMiddle(int height)
        {
            // Twice the distance to the centre, in whole numbers (the centre of 6 rows is 2.5); ties: lower row first.
            return Enumerable.Range(0, height)
                .OrderBy(row => Math.Abs((2 * row) - (height - 1)))
                .ThenBy(row => row)
                .ToList()
                .AsReadOnly();
        }

        private static IReadOnlyList<GridPosition> Tiles(IEnumerable<int> columns, IReadOnlyList<int> rows)
        {
            var tiles = new List<GridPosition>();
            foreach (int column in columns)
            {
                foreach (int row in rows)
                {
                    tiles.Add(new GridPosition(column, row));
                }
            }

            return tiles.AsReadOnly();
        }
    }
}
