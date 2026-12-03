using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Combat
{
    /// <summary>
    /// The deploy phase of a battle (GDD §11): the garrison already stands on its tiles and the player
    /// puts troops from the reserve on the tiles of the attacker zone, one per tile, moves them around
    /// or sends them back, and then confirms.
    /// </summary>
    /// <remarks>
    /// A troop leaves the reserve as soon as it is deployed and comes back if it is returned,
    /// so the reserve always shows what is still free to send. After the battle, the survivors go back
    /// to the reserve and the dead are lost (Combat II).
    /// The deploy order is kept, including when a troop is moved, because it becomes the acting order
    /// of the attackers in the battle (T52).
    /// </remarks>
    public sealed class BattleDeployment
    {
        private readonly IReserve _reserve;
        private readonly int _attackerColumns;
        private readonly int _defenderColumns;
        private readonly List<UnitPlacement> _attackers = new List<UnitPlacement>();
        private readonly UnitPlacement[] _defenders;

        /// <summary>
        /// Starts a deployment with no attackers yet.
        /// </summary>
        /// <param name="settings">Grid size and deploy zones.</param>
        /// <param name="reserve">The player's reserve, where deployed troops come from and go back to.</param>
        /// <param name="defenders">The garrison, each soldier already on a tile of the defender zone.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the deploy zones are invalid or overlap, when there are no defenders, or when a
        /// defender has no troop, stands outside the defender zone or shares a tile.
        /// </exception>
        public BattleDeployment(IBattleSettings settings, IReserve reserve, IEnumerable<UnitPlacement> defenders)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (defenders == null)
            {
                throw new ArgumentNullException(nameof(defenders));
            }

            _reserve = reserve ?? throw new ArgumentNullException(nameof(reserve));

            EnsureValidZones(settings);
            Width = settings.BattleGridWidth;
            Height = settings.BattleGridHeight;
            _attackerColumns = settings.AttackerDeployColumns;
            _defenderColumns = settings.DefenderDeployColumns;

            _defenders = CheckDefenders(defenders);
            Attackers = _attackers.AsReadOnly();
            Defenders = Array.AsReadOnly(_defenders);
        }

        /// <summary>
        /// Raised after a troop is deployed, moved or returned (one or all), and after the deployment is confirmed.
        /// </summary>
        public event Action Changed;

        /// <summary>
        /// Number of columns of the battle grid.
        /// </summary>
        public int Width { get; }

        /// <summary>
        /// Number of rows of the battle grid.
        /// </summary>
        public int Height { get; }

        /// <summary>
        /// The player's troops on the grid, in deploy order (the order they will act in).
        /// </summary>
        public IReadOnlyList<UnitPlacement> Attackers { get; }

        /// <summary>
        /// The garrison, in the order it was given.
        /// </summary>
        public IReadOnlyList<UnitPlacement> Defenders { get; }

        /// <summary>
        /// <c>true</c> once <see cref="Confirm"/> was called: the deployment can no longer change.
        /// </summary>
        public bool IsConfirmed { get; private set; }

        /// <summary>
        /// <c>true</c> when at least one troop is deployed and the deployment was not confirmed yet.
        /// </summary>
        public bool CanConfirm => !IsConfirmed && _attackers.Count > 0;

        /// <summary>
        /// Tells whether a cell exists on the battle grid.
        /// </summary>
        public bool IsInside(GridPosition cell)
        {
            return cell.X >= 0 && cell.X < Width && cell.Y >= 0 && cell.Y < Height;
        }

        /// <summary>
        /// Tells whether a cell belongs to the zone where the player deploys (the leftmost columns).
        /// </summary>
        public bool IsInAttackerZone(GridPosition cell)
        {
            return IsInside(cell) && cell.X < _attackerColumns;
        }

        /// <summary>
        /// Tells whether a cell belongs to the zone of the garrison (the rightmost columns).
        /// </summary>
        public bool IsInDefenderZone(GridPosition cell)
        {
            return IsInside(cell) && cell.X >= Width - _defenderColumns;
        }

        /// <summary>
        /// Finds the player's troop on a cell, to start dragging it.
        /// </summary>
        /// <returns><c>false</c> when no troop of the player stands there.</returns>
        public bool TryGetAttackerAt(GridPosition cell, out UnitPlacement placement)
        {
            int index = IndexOfAttackerAt(cell);
            placement = index >= 0 ? _attackers[index] : default;
            return index >= 0;
        }

        /// <summary>
        /// Tells whether a troop can be put on a cell: inside the attacker zone and free.
        /// Check this before <see cref="TryDeploy"/> and <see cref="Move"/>.
        /// </summary>
        public bool CanDeployAt(GridPosition cell)
        {
            // The zones never overlap, so only the player's own troops can take a tile of the attacker zone.
            return IsInAttackerZone(cell) && IndexOfAttackerAt(cell) < 0;
        }

        /// <summary>
        /// Takes one troop of a kind out of the reserve and puts it on a cell.
        /// </summary>
        /// <param name="unit">The kind of troop.</param>
        /// <param name="cell">A cell where <see cref="CanDeployAt"/> is <c>true</c>.</param>
        /// <returns><c>false</c> when the reserve has no troop of that kind; nothing changes.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="unit"/> is null.</exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the deployment was confirmed, or when the cell is outside the attacker zone or taken.
        /// </exception>
        public bool TryDeploy(IUnitDefinition unit, GridPosition cell)
        {
            EnsureNotConfirmed();
            if (unit == null)
            {
                throw new ArgumentNullException(nameof(unit));
            }

            EnsureCanDeployAt(cell);
            if (!_reserve.TryRemove(unit, 1))
            {
                return false;
            }

            _attackers.Add(new UnitPlacement(unit, cell));
            Changed?.Invoke();
            return true;
        }

        /// <summary>
        /// Moves a deployed troop to another cell. Its place in the deploy order does not change.
        /// Moving a troop to its own cell does nothing.
        /// </summary>
        /// <param name="from">The cell of a deployed troop.</param>
        /// <param name="to">A cell where <see cref="CanDeployAt"/> is <c>true</c>.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the deployment was confirmed, when no troop of the player stands on <paramref name="from"/>,
        /// or when <paramref name="to"/> is outside the attacker zone or taken.
        /// </exception>
        public void Move(GridPosition from, GridPosition to)
        {
            EnsureNotConfirmed();
            int index = EnsureAttackerAt(from);
            if (to == from)
            {
                return;
            }

            EnsureCanDeployAt(to);
            _attackers[index] = new UnitPlacement(_attackers[index].Unit, to);
            Changed?.Invoke();
        }

        /// <summary>
        /// Takes a deployed troop off the grid and gives it back to the reserve.
        /// </summary>
        /// <param name="cell">The cell of a deployed troop.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the deployment was confirmed or when no troop of the player stands on the cell.
        /// </exception>
        public void ReturnToReserve(GridPosition cell)
        {
            EnsureNotConfirmed();
            int index = EnsureAttackerAt(cell);

            IUnitDefinition unit = _attackers[index].Unit;
            _attackers.RemoveAt(index);
            _reserve.Add(unit, 1);
            Changed?.Invoke();
        }

        /// <summary>
        /// Sends every deployed troop back to the reserve, e.g. when the player leaves the deploy without fighting.
        /// Does nothing, and raises nothing, when no troop is deployed.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when the deployment was confirmed.</exception>
        public void ReturnAllToReserve()
        {
            EnsureNotConfirmed();
            if (_attackers.Count == 0)
            {
                return;
            }

            var deployed = new List<IUnitDefinition>(_attackers.Count);
            foreach (UnitPlacement attacker in _attackers)
            {
                deployed.Add(attacker.Unit);
            }

            // Same order as ReturnToReserve: the tiles are free before the reserve reports the new counts.
            _attackers.Clear();
            foreach (UnitCount count in UnitCount.CountByKind(deployed))
            {
                _reserve.Add(count.Unit, count.Count);
            }

            Changed?.Invoke();
        }

        /// <summary>
        /// Ends the deploy phase and creates the units of the battle: the attackers first, in deploy order,
        /// then the defenders, ready for <see cref="BattleSimulation"/>.
        /// </summary>
        /// <param name="factory">Gives each unit its behaviours.</param>
        /// <returns>Every unit, each on its tile.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="factory"/> is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when <see cref="CanConfirm"/> is <c>false</c>.</exception>
        public IReadOnlyList<BattleUnit> Confirm(IBattleUnitFactory factory)
        {
            if (factory == null)
            {
                throw new ArgumentNullException(nameof(factory));
            }

            EnsureNotConfirmed();
            if (_attackers.Count == 0)
            {
                throw new InvalidOperationException("Deploy at least one troop before confirming.");
            }

            var units = new List<BattleUnit>(_attackers.Count + _defenders.Length);
            foreach (UnitPlacement attacker in _attackers)
            {
                units.Add(factory.Create(attacker.Unit, BattleSide.Attacker, attacker.Position));
            }

            foreach (UnitPlacement defender in _defenders)
            {
                units.Add(factory.Create(defender.Unit, BattleSide.Defender, defender.Position));
            }

            IsConfirmed = true;
            Changed?.Invoke();
            return units;
        }

        private static void EnsureValidZones(IBattleSettings settings)
        {
            if (settings.BattleGridWidth < 1 || settings.BattleGridHeight < 1)
            {
                throw new ArgumentException(
                    $"The battle grid must be at least 1×1 (was {settings.BattleGridWidth}×{settings.BattleGridHeight}).",
                    nameof(settings));
            }

            if (settings.AttackerDeployColumns < 1 || settings.DefenderDeployColumns < 1)
            {
                throw new ArgumentException(
                    $"Each side needs at least one deploy column (attacker {settings.AttackerDeployColumns}, defender {settings.DefenderDeployColumns}).",
                    nameof(settings));
            }

            if (settings.AttackerDeployColumns + settings.DefenderDeployColumns > settings.BattleGridWidth)
            {
                throw new ArgumentException(
                    $"The deploy zones overlap: {settings.AttackerDeployColumns} + {settings.DefenderDeployColumns} columns on a grid {settings.BattleGridWidth} wide.",
                    nameof(settings));
            }
        }

        private UnitPlacement[] CheckDefenders(IEnumerable<UnitPlacement> defenders)
        {
            var checkedDefenders = new List<UnitPlacement>();
            foreach (UnitPlacement defender in defenders)
            {
                // default(UnitPlacement) skips the constructor, so its troop can still be null.
                if (defender.Unit == null)
                {
                    throw new ArgumentException("A defender has no troop.", nameof(defenders));
                }

                if (!IsInDefenderZone(defender.Position))
                {
                    throw new ArgumentException($"Defender {defender} is outside the defender zone.", nameof(defenders));
                }

                foreach (UnitPlacement other in checkedDefenders)
                {
                    if (other.Position == defender.Position)
                    {
                        throw new ArgumentException($"Two defenders stand on {defender.Position}.", nameof(defenders));
                    }
                }

                checkedDefenders.Add(defender);
            }

            if (checkedDefenders.Count == 0)
            {
                throw new ArgumentException("The garrison needs at least one defender.", nameof(defenders));
            }

            return checkedDefenders.ToArray();
        }

        private int IndexOfAttackerAt(GridPosition cell)
        {
            for (int i = 0; i < _attackers.Count; i++)
            {
                if (_attackers[i].Position == cell)
                {
                    return i;
                }
            }

            return -1;
        }

        private int EnsureAttackerAt(GridPosition cell)
        {
            int index = IndexOfAttackerAt(cell);
            if (index < 0)
            {
                throw new InvalidOperationException($"No troop of the player stands on {cell}.");
            }

            return index;
        }

        private void EnsureCanDeployAt(GridPosition cell)
        {
            if (!CanDeployAt(cell))
            {
                throw new InvalidOperationException($"Cell {cell} is outside the attacker zone or already taken.");
            }
        }

        private void EnsureNotConfirmed()
        {
            if (IsConfirmed)
            {
                throw new InvalidOperationException("The deployment was already confirmed.");
            }
        }
    }
}
