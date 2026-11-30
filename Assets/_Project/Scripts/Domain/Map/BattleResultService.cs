using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Units;

namespace TheFirstKing.Domain.Map
{
    /// <summary>
    /// Applies the end of a battle against a region (GDD §11): the player's survivors go back to the reserve,
    /// the dead are lost and, on a victory, the region becomes the player's.
    /// </summary>
    /// <remarks>
    /// Troops left the reserve when they were deployed (T55), so only the survivors need to come back:
    /// the dead are already gone. The reserve only counts troops by kind, so a wounded survivor comes back
    /// as a regular troop and starts its next battle with full health.
    /// A defeat changes nothing on the map, and the region is at full strength for the next battle,
    /// because every battle starts again from the garrison of its definition.
    /// </remarks>
    public sealed class BattleResultService
    {
        private readonly IReserve _reserve;
        private readonly ConquestService _conquest;

        /// <summary>
        /// Creates the service.
        /// </summary>
        /// <param name="reserve">The player's reserve, where the survivors go back to.</param>
        /// <param name="conquest">Who owns each region.</param>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        public BattleResultService(IReserve reserve, ConquestService conquest)
        {
            _reserve = reserve ?? throw new ArgumentNullException(nameof(reserve));
            _conquest = conquest ?? throw new ArgumentNullException(nameof(conquest));
        }

        /// <summary>
        /// Applies a finished battle. Call it once per battle.
        /// The survivors are back in the reserve before <see cref="IReadOnlyConquest.RegionConquered"/> is raised.
        /// </summary>
        /// <param name="region">The region that was attacked. It must still be attackable.</param>
        /// <param name="simulation">The finished battle.</param>
        /// <returns>What came out of the battle, for the result screen.</returns>
        /// <exception cref="ArgumentNullException">Thrown when an argument is null.</exception>
        /// <exception cref="ArgumentException">Thrown when the region is not on the map.</exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the battle is not over or the region cannot be attacked; nothing changes.
        /// </exception>
        public BattleReport Apply(IRegionDefinition region, BattleSimulation simulation)
        {
            if (region == null)
            {
                throw new ArgumentNullException(nameof(region));
            }

            if (simulation == null)
            {
                throw new ArgumentNullException(nameof(simulation));
            }

            if (!simulation.IsOver)
            {
                throw new InvalidOperationException("The battle is not over yet.");
            }

            if (!_conquest.CanAttack(region))
            {
                throw new InvalidOperationException($"Region '{region}' cannot be attacked, so it had no battle to apply.");
            }

            IReadOnlyList<UnitCount> survivors = UnitCount.CountByKind(Attackers(simulation.Units, alive: true));
            IReadOnlyList<UnitCount> losses = UnitCount.CountByKind(Attackers(simulation.Units, alive: false));

            foreach (UnitCount survivor in survivors)
            {
                _reserve.Add(survivor.Unit, survivor.Count);
            }

            if (simulation.Outcome == BattleOutcome.AttackerVictory)
            {
                _conquest.Conquer(region);
            }

            return new BattleReport(region, simulation.Outcome, survivors, losses);
        }

        private static List<IUnitDefinition> Attackers(IReadOnlyList<BattleUnit> units, bool alive)
        {
            // The kinds keep the deploy order, so the result screen follows the deploy.
            var attackers = new List<IUnitDefinition>();
            foreach (BattleUnit unit in units)
            {
                if (unit.Side == BattleSide.Attacker && unit.IsAlive == alive)
                {
                    attackers.Add(unit.Definition);
                }
            }

            return attackers;
        }
    }
}
