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

        public List<(int Attacker, int Target)> Shots { get; } = new List<(int, int)>();

        public List<ShotKind> ShotKinds { get; } = new List<ShotKind>();

        /// <summary>Every call, in order ("shot 0>1", "hit 1"), to check that a shot comes before its hit.</summary>
        public List<string> Calls { get; } = new List<string>();

        public void MoveUnit(int index, GridPosition to)
        {
            Moves.Add((index, to));
        }

        public void ShowShot(int attackerIndex, int targetIndex, ShotKind kind)
        {
            Shots.Add((attackerIndex, targetIndex));
            ShotKinds.Add(kind);
            Calls.Add($"{(kind == ShotKind.Stone ? "stone" : "shot")} {attackerIndex}>{targetIndex}");
        }

        public void ShowHit(int index, float healthFraction)
        {
            Hits.Add((index, healthFraction));
            Calls.Add($"hit {index}");
        }

        public void RemoveUnit(int index)
        {
            Removed.Add(index);
        }
    }
}
