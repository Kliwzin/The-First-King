using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// Breadth-first search (BFS) on the battle grid: finds the first step of a shortest walk
    /// to any free tile from which the target is in range. Units walk in 8 directions,
    /// matching the Chebyshev distance used for ranges (a diagonal step counts as 1).
    /// Tiles taken by other units, of either side, block the way.
    /// </summary>
    /// <remarks>
    /// The search starts from the goal tiles and spreads out (multi-source BFS), giving every tile
    /// its distance to the nearest goal. The unit then steps to a neighbour one tile closer.
    /// When several neighbours are equally close, the one nearest to the target in a straight line wins,
    /// so units walk straight instead of zigzagging; any remaining tie follows a fixed order,
    /// which keeps the battle deterministic.
    /// </remarks>
    public sealed class BattlePathfinder
    {
        private const int Unreached = -1;

        // Straight steps first, then diagonals: the fixed order for the last tie-break.
        private static readonly GridPosition[] StepOffsets =
        {
            new GridPosition(1, 0),
            new GridPosition(-1, 0),
            new GridPosition(0, 1),
            new GridPosition(0, -1),
            new GridPosition(1, 1),
            new GridPosition(1, -1),
            new GridPosition(-1, 1),
            new GridPosition(-1, -1)
        };

        /// <summary>
        /// Finds the next tile for a unit at <paramref name="start"/> that wants to hit a target
        /// at <paramref name="target"/> from up to <paramref name="range"/> tiles away.
        /// </summary>
        /// <param name="grid">The board. The tile at <paramref name="start"/> is the walking unit's own.</param>
        /// <param name="start">Where the unit stands.</param>
        /// <param name="target">Where the target stands.</param>
        /// <param name="range">The unit's attack range. At least 1.</param>
        /// <param name="nextStep">A free neighbouring tile, or <paramref name="start"/> when the result is <c>false</c>.</param>
        /// <returns>
        /// <c>false</c> when the target is already in range, or when every way is blocked
        /// (the unit waits; another unit may clear the way on a later tick).
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="grid"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="start"/> is outside the grid or <paramref name="range"/> is less than 1.</exception>
        public bool TryFindNextStep(IReadOnlyBattleGrid grid, GridPosition start, GridPosition target, int range, out GridPosition nextStep)
        {
            if (grid == null)
            {
                throw new ArgumentNullException(nameof(grid));
            }

            if (!grid.IsInside(start))
            {
                throw new ArgumentOutOfRangeException(nameof(start), start, "The start cell is outside the battle grid.");
            }

            if (range < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(range), range, "The range must be at least 1.");
            }

            nextStep = start;
            if (start.ChebyshevDistanceTo(target) <= range)
            {
                return false;
            }

            int[,] distances = BuildDistancesToGoals(grid, start, target, range);
            int startDistance = distances[start.X, start.Y];
            if (startDistance == Unreached)
            {
                return false;
            }

            bool found = false;
            int bestStraightLine = int.MaxValue;
            foreach (GridPosition offset in StepOffsets)
            {
                var neighbour = new GridPosition(start.X + offset.X, start.Y + offset.Y);
                if (!grid.IsInside(neighbour) || distances[neighbour.X, neighbour.Y] != startDistance - 1)
                {
                    continue;
                }

                int straightLine = SquaredDistance(neighbour, target);
                if (straightLine < bestStraightLine)
                {
                    bestStraightLine = straightLine;
                    nextStep = neighbour;
                    found = true;
                }
            }

            return found;
        }

        private static int[,] BuildDistancesToGoals(IReadOnlyBattleGrid grid, GridPosition start, GridPosition target, int range)
        {
            var distances = new int[grid.Width, grid.Height];
            var frontier = new Queue<GridPosition>();

            for (int x = 0; x < grid.Width; x++)
            {
                for (int y = 0; y < grid.Height; y++)
                {
                    var cell = new GridPosition(x, y);
                    bool isGoal = cell.ChebyshevDistanceTo(target) <= range && IsWalkable(grid, cell, start);
                    distances[x, y] = isGoal ? 0 : Unreached;
                    if (isGoal)
                    {
                        frontier.Enqueue(cell);
                    }
                }
            }

            while (frontier.Count > 0)
            {
                GridPosition cell = frontier.Dequeue();
                if (cell == start)
                {
                    // Every neighbour one step closer to a goal is already known: no need to go further.
                    break;
                }

                foreach (GridPosition offset in StepOffsets)
                {
                    var neighbour = new GridPosition(cell.X + offset.X, cell.Y + offset.Y);
                    if (grid.IsInside(neighbour)
                        && distances[neighbour.X, neighbour.Y] == Unreached
                        && IsWalkable(grid, neighbour, start))
                    {
                        distances[neighbour.X, neighbour.Y] = distances[cell.X, cell.Y] + 1;
                        frontier.Enqueue(neighbour);
                    }
                }
            }

            return distances;
        }

        private static bool IsWalkable(IReadOnlyBattleGrid grid, GridPosition cell, GridPosition start)
        {
            // The walking unit's own tile is taken by itself, not by an obstacle.
            return cell == start || !grid.IsOccupied(cell);
        }

        private static int SquaredDistance(GridPosition from, GridPosition to)
        {
            int dx = from.X - to.X;
            int dy = from.Y - to.Y;
            return dx * dx + dy * dy;
        }
    }
}
