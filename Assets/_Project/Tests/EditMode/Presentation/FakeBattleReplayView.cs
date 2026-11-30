using System.Collections.Generic;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Combat;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Hand-written fake: records every animation the presenter asks for, in order.
    /// </summary>
    internal sealed class FakeBattleReplayView : IBattleReplayView
    {
        public List<(int Index, GridPosition To)> Moves { get; } = new List<(int, GridPosition)>();

        public List<(int Index, float HealthFraction)> Hits { get; } = new List<(int, float)>();

        public List<int> Removed { get; } = new List<int>();

        public void MoveUnit(int index, GridPosition to)
        {
            Moves.Add((index, to));
        }

        public void ShowHit(int index, float healthFraction)
        {
            Hits.Add((index, healthFraction));
        }

        public void RemoveUnit(int index)
        {
            Removed.Add(index);
        }
    }
}
