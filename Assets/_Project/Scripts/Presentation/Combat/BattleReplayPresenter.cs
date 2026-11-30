using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Turns the events of each tick into animations on the board (move, hit, death) and shows
    /// the victory or defeat text at the end. It only reacts to the events: the battle itself is decided
    /// by the simulation (doc 02 §4, "simulação separada da renderização").
    /// </summary>
    /// <remarks>
    /// Unit i of the battle is marker i of the board: both follow the order of <see cref="BattleDeployment.Confirm"/>.
    /// </remarks>
    public sealed class BattleReplayPresenter : IDisposable
    {
        private readonly BattlePlayback _playback;
        private readonly IBattleReplayView _board;
        private readonly IBattleResultView _result;
        private readonly Dictionary<BattleUnit, int> _markerIndexes = new Dictionary<BattleUnit, int>();

        /// <param name="units">Every unit of the battle, in the order their markers are shown.</param>
        public BattleReplayPresenter(IReadOnlyList<BattleUnit> units, BattlePlayback playback, IBattleReplayView board, IBattleResultView result)
        {
            if (units == null)
            {
                throw new ArgumentNullException(nameof(units));
            }

            _playback = playback ?? throw new ArgumentNullException(nameof(playback));
            _board = board ?? throw new ArgumentNullException(nameof(board));
            _result = result ?? throw new ArgumentNullException(nameof(result));

            for (int i = 0; i < units.Count; i++)
            {
                _markerIndexes.Add(units[i], i);
            }

            _playback.Ticked += HandleTicked;
            _playback.Finished += HandleFinished;
        }

        public void Dispose()
        {
            _playback.Ticked -= HandleTicked;
            _playback.Finished -= HandleFinished;
        }

        private void HandleTicked(IReadOnlyList<BattleEvent> events)
        {
            foreach (BattleEvent battleEvent in events)
            {
                // The view decides nothing: each kind of event maps to one animation.
                switch (battleEvent)
                {
                    case UnitMovedEvent moved:
                        _board.MoveUnit(IndexOf(moved.Unit), moved.To);
                        break;
                    case UnitAttackedEvent attacked:
                        float healthFraction = (float)attacked.TargetHealthAfter / attacked.Target.MaxHealth;
                        _board.ShowHit(IndexOf(attacked.Target), healthFraction);
                        break;
                    case UnitDiedEvent died:
                        _board.RemoveUnit(IndexOf(died.Unit));
                        break;
                }
            }
        }

        private void HandleFinished(BattleOutcome outcome)
        {
            _result.ShowResult(UiText.BattleResult(outcome));
        }

        private int IndexOf(BattleUnit unit)
        {
            if (!_markerIndexes.TryGetValue(unit, out int index))
            {
                throw new InvalidOperationException($"Unit {unit} is not part of this battle.");
            }

            return index;
        }
    }
}
