using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Combat;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Turns the events of each tick into animations on the board (move, shot, hit, death). It only reacts to the
    /// events: the battle itself is decided by the simulation (doc 02 §4, "simulação separada da renderização").
    /// The end of the battle is shown by <see cref="BattleResultPresenter"/>.
    /// </summary>
    /// <remarks>
    /// Unit i of the battle is marker i of the board: both follow the order of <see cref="BattleDeployment.Confirm"/>.
    /// </remarks>
    public sealed class BattleReplayPresenter : IDisposable
    {
        private readonly BattlePlayback _playback;
        private readonly IBattleReplayView _board;
        private readonly Dictionary<BattleUnit, int> _markerIndexes = new Dictionary<BattleUnit, int>();

        /// <param name="units">Every unit of the battle, in the order their markers are shown.</param>
        public BattleReplayPresenter(IReadOnlyList<BattleUnit> units, BattlePlayback playback, IBattleReplayView board)
        {
            if (units == null)
            {
                throw new ArgumentNullException(nameof(units));
            }

            _playback = playback ?? throw new ArgumentNullException(nameof(playback));
            _board = board ?? throw new ArgumentNullException(nameof(board));

            for (int i = 0; i < units.Count; i++)
            {
                _markerIndexes.Add(units[i], i);
            }

            _playback.Ticked += HandleTicked;
        }

        public void Dispose()
        {
            _playback.Ticked -= HandleTicked;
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
                        if (IsShot(attacked))
                        {
                            _board.ShowShot(IndexOf(attacked.Unit), IndexOf(attacked.Target));
                        }

                        float healthFraction = (float)attacked.TargetHealthAfter / attacked.Target.MaxHealth;
                        _board.ShowHit(IndexOf(attacked.Target), healthFraction);
                        break;
                    case UnitDiedEvent died:
                        _board.RemoveUnit(IndexOf(died.Unit));
                        break;
                }
            }
        }

        private static bool IsShot(UnitAttackedEvent attacked)
        {
            // One projectile per shot of a single-target ranged troop. An area attack reports one event per victim,
            // and the picture of an arrow does not fit a stone thrown at a crowd: its victims only flash.
            return attacked.Style == AttackStyle.Ranged && attacked.Unit.AreaRadius == 0;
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
