using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Common;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// Runs an automatic battle one tick at a time (GDD §11), with no knowledge of the screen.
    /// Each call to <see cref="Tick"/> returns what happened, for the battle view to replay.
    /// </summary>
    /// <remarks>
    /// Every tick, each living unit, in deploy order:
    /// <list type="number">
    /// <item>chooses a target (its <see cref="ITargetSelector"/>);</item>
    /// <item>if the target is in range: attacks when the attack has recharged, otherwise waits;</item>
    /// <item>if not: walks one tile when the move has recharged (its <see cref="IMovementBehaviour"/>).</item>
    /// </list>
    /// A unit killed earlier in the tick does not act. The battle ends as soon as one side has no
    /// living units, or as a defeat of the attacker when the tick limit is reached.
    /// The simulation only orchestrates: what each unit does comes from its behaviours,
    /// so new behaviours (area, charge, stationary) and counters plug in without changing this class.
    /// </remarks>
    public sealed class BattleSimulation
    {
        private readonly BattleGrid _grid;
        private readonly List<BattleUnit> _units;

        /// <summary>
        /// Puts the deployed units on a new grid.
        /// </summary>
        /// <param name="settings">Grid size and tick limit.</param>
        /// <param name="units">
        /// Every unit of both sides, each already at its deploy tile. The order is the acting order
        /// within a tick: pass the attackers first.
        /// </param>
        /// <exception cref="ArgumentNullException">Thrown when an argument or a unit is null.</exception>
        /// <exception cref="ArgumentException">Thrown when a side has no units, a unit is repeated or a setting is out of range.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when a unit stands outside the grid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when two units stand on the same tile.</exception>
        public BattleSimulation(IBattleSettings settings, IEnumerable<BattleUnit> units)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (units == null)
            {
                throw new ArgumentNullException(nameof(units));
            }

            if (settings.BattleTickLimit < 1)
            {
                throw new ArgumentException($"The tick limit must be at least 1 (was {settings.BattleTickLimit}).", nameof(settings));
            }

            TickLimit = settings.BattleTickLimit;
            _grid = new BattleGrid(settings.BattleGridWidth, settings.BattleGridHeight);
            _units = new List<BattleUnit>();

            foreach (BattleUnit unit in units)
            {
                if (unit == null)
                {
                    throw new ArgumentNullException(nameof(units), "A unit in the list is null.");
                }

                if (_units.Contains(unit))
                {
                    throw new ArgumentException("The same unit was deployed twice.", nameof(units));
                }

                _grid.Place(unit);
                _units.Add(unit);
            }

            if (CountLiving(BattleSide.Attacker) == 0 || CountLiving(BattleSide.Defender) == 0)
            {
                throw new ArgumentException("Each side needs at least one living unit.", nameof(units));
            }
        }

        /// <summary>
        /// The board, to read where each unit stands.
        /// </summary>
        public IReadOnlyBattleGrid Grid => _grid;

        /// <summary>
        /// Every unit of the battle, living or dead, in acting order.
        /// </summary>
        public IReadOnlyList<BattleUnit> Units => _units;

        /// <summary>
        /// Number of ticks already run.
        /// </summary>
        public int TicksElapsed { get; private set; }

        /// <summary>
        /// The tick after which time is up.
        /// </summary>
        public int TickLimit { get; }

        /// <summary>
        /// How the battle stands.
        /// </summary>
        public BattleOutcome Outcome { get; private set; } = BattleOutcome.InProgress;

        /// <summary>
        /// <c>true</c> once a side has won. <see cref="Tick"/> can no longer be called.
        /// </summary>
        public bool IsOver => Outcome != BattleOutcome.InProgress;

        /// <summary>
        /// Runs one tick: every living unit acts once, in order.
        /// </summary>
        /// <returns>What happened, in order. Empty when every unit was waiting.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the battle is already over.</exception>
        public IReadOnlyList<BattleEvent> Tick()
        {
            if (IsOver)
            {
                throw new InvalidOperationException("The battle is already over.");
            }

            var events = new List<BattleEvent>();

            foreach (BattleUnit unit in _units)
            {
                if (!unit.IsAlive)
                {
                    continue;
                }

                unit.AdvanceCooldowns();
                Act(unit, events);

                Outcome = DecideOutcomeByElimination();
                if (IsOver)
                {
                    // The units left in the order have nobody to fight.
                    break;
                }
            }

            TicksElapsed++;
            if (!IsOver && TicksElapsed >= TickLimit)
            {
                Outcome = BattleOutcome.DefenderVictory;
            }

            return events;
        }

        private void Act(BattleUnit unit, List<BattleEvent> events)
        {
            List<BattleUnit> enemies = GetLivingUnits(Opponent(unit.Side));
            if (!unit.Behaviours.TargetSelector.TrySelectTarget(unit, enemies, out BattleUnit target))
            {
                return;
            }

            if (unit.IsInAttackRange(target))
            {
                // In range but still recharging: wait instead of walking away.
                if (unit.IsAttackReady)
                {
                    events.AddRange(unit.Behaviours.Attack.Execute(unit, target, _grid));
                    unit.CompleteAttack();
                    RemoveDeadUnits(events);
                }

                return;
            }

            if (unit.IsMoveReady && unit.Behaviours.Movement.TryGetNextStep(unit, target, _grid, out GridPosition nextStep))
            {
                GridPosition from = unit.Position;
                _grid.Move(unit, nextStep);
                unit.CompleteMove();
                events.Add(new UnitMovedEvent(unit, from, nextStep));
            }
        }

        private void RemoveDeadUnits(List<BattleEvent> events)
        {
            foreach (BattleUnit unit in _units)
            {
                if (!unit.IsAlive && _grid.Contains(unit))
                {
                    _grid.Remove(unit);
                    events.Add(new UnitDiedEvent(unit));
                }
            }
        }

        private BattleOutcome DecideOutcomeByElimination()
        {
            // A side with no one left loses. The attacker only wins with survivors.
            if (CountLiving(BattleSide.Attacker) == 0)
            {
                return BattleOutcome.DefenderVictory;
            }

            if (CountLiving(BattleSide.Defender) == 0)
            {
                return BattleOutcome.AttackerVictory;
            }

            return BattleOutcome.InProgress;
        }

        private List<BattleUnit> GetLivingUnits(BattleSide side)
        {
            var living = new List<BattleUnit>();
            foreach (BattleUnit unit in _units)
            {
                if (unit.Side == side && unit.IsAlive)
                {
                    living.Add(unit);
                }
            }

            return living;
        }

        private int CountLiving(BattleSide side)
        {
            int count = 0;
            foreach (BattleUnit unit in _units)
            {
                if (unit.Side == side && unit.IsAlive)
                {
                    count++;
                }
            }

            return count;
        }

        private static BattleSide Opponent(BattleSide side)
        {
            return side == BattleSide.Attacker ? BattleSide.Defender : BattleSide.Attacker;
        }
    }
}
