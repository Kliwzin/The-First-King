using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Combat.Behaviours
{
    /// <summary>
    /// The behaviours of Combat II inside a real <see cref="BattleSimulation"/>: the simulation is the same
    /// as before; only the units it receives from the factory are different (T51).
    /// </summary>
    public sealed class SpecialBehavioursBattleTests
    {
        [Test]
        public void Tick_WholeBattle_TheMangonelNeverLeavesItsTile()
        {
            BattleUnit mangonel = TestBattle.Unit(BattleSide.Attacker, 0, 2, TestBattle.Mangonel());
            BattleUnit infantryman = TestBattle.Unit(BattleSide.Defender, 9, 2, TestBattle.Infantryman());
            var simulation = new BattleSimulation(new FakeBattleSettings(), new[] { mangonel, infantryman });

            List<BattleEvent> events = RunToTheEnd(simulation);

            Assert.That(events.Exists(e => e is UnitMovedEvent && e.Unit == mangonel), Is.False);
            Assert.That(mangonel.Position, Is.EqualTo(new GridPosition(0, 2)));
            Assert.That(events.Exists(e => e is UnitMovedEvent && e.Unit == infantryman), Is.True);
        }

        [Test]
        public void Tick_OnlyEnemyAtTheMangonelsFeet_TheMangonelNeverShoots()
        {
            BattleUnit mangonel = TestBattle.Unit(BattleSide.Attacker, 2, 2, TestBattle.Mangonel());
            FakeUnitDefinition harmless = new FakeUnitDefinition().WithCombatStats(damage: 0);
            BattleUnit infantryman = TestBattle.StandingUnit(BattleSide.Defender, 3, 2, harmless);
            var simulation = new BattleSimulation(new FakeBattleSettings(tickLimit: 20), new[] { mangonel, infantryman });

            List<BattleEvent> events = RunToTheEnd(simulation);

            Assert.That(events.Exists(e => e is UnitAttackedEvent && e.Unit == mangonel), Is.False);
            Assert.That(infantryman.Health, Is.EqualTo(infantryman.MaxHealth));
            Assert.That(simulation.Outcome, Is.EqualTo(BattleOutcome.DefenderVictory));
        }

        [Test]
        public void Tick_EnemiesBunchedTogether_OneShotHitsThemAll()
        {
            BattleUnit mangonel = TestBattle.Unit(BattleSide.Attacker, 0, 2, TestBattle.Mangonel());
            BattleUnit nearest = TestBattle.StandingUnit(BattleSide.Defender, 4, 2, TestBattle.Infantryman());
            BattleUnit below = TestBattle.StandingUnit(BattleSide.Defender, 5, 1, TestBattle.Infantryman());
            BattleUnit above = TestBattle.StandingUnit(BattleSide.Defender, 5, 3, TestBattle.Infantryman());
            var simulation = new BattleSimulation(new FakeBattleSettings(), new[] { mangonel, nearest, below, above });

            IReadOnlyList<BattleEvent> firstTick = simulation.Tick();

            Assert.That(firstTick.Count, Is.EqualTo(3));
            Assert.That(nearest.Health, Is.EqualTo(55));
            Assert.That(below.Health, Is.EqualTo(55));
            Assert.That(above.Health, Is.EqualTo(55));
        }

        [Test]
        public void Tick_AreaShotKillsSeveral_EachDeathIsReportedAndTheTilesAreFreed()
        {
            BattleUnit mangonel = TestBattle.Unit(BattleSide.Attacker, 0, 2, TestBattle.Mangonel());
            BattleUnit nearest = TestBattle.StandingUnit(BattleSide.Defender, 4, 2, TestBattle.Infantryman());
            BattleUnit neighbour = TestBattle.StandingUnit(BattleSide.Defender, 5, 2, TestBattle.Infantryman());
            BattleUnit survivor = TestBattle.StandingUnit(BattleSide.Defender, 9, 5, TestBattle.Infantryman());
            nearest.ReceiveDamage(60);
            neighbour.ReceiveDamage(60);
            var simulation = new BattleSimulation(new FakeBattleSettings(), new[] { mangonel, nearest, neighbour, survivor });

            IReadOnlyList<BattleEvent> firstTick = simulation.Tick();

            Assert.That(CountOf<UnitDiedEvent>(firstTick), Is.EqualTo(2));
            Assert.That(simulation.Grid.IsOccupied(new GridPosition(4, 2)), Is.False);
            Assert.That(simulation.Grid.IsOccupied(new GridPosition(5, 2)), Is.False);
            Assert.That(simulation.IsOver, Is.False);
        }

        [Test]
        public void Tick_LancerMeetsKnight_CounterAndChargeBothApply()
        {
            // Attackers act first: the Lanceiro hits ×2 against cavalry, then the Cavaleiro charges (×2, no counter against light infantry).
            BattleUnit lancer = TestBattle.CounterUnit(BattleSide.Attacker, 1, 0, TestBattle.Lancer());
            BattleUnit knight = TestBattle.CounterUnit(BattleSide.Defender, 2, 0, TestBattle.Knight());
            var simulation = new BattleSimulation(new FakeBattleSettings(), new[] { lancer, knight });

            IReadOnlyList<BattleEvent> firstTick = simulation.Tick();

            Assert.That(((UnitAttackedEvent)firstTick[0]).Damage, Is.EqualTo(20));
            Assert.That(((UnitAttackedEvent)firstTick[1]).Damage, Is.EqualTo(32));
            Assert.That(knight.Health, Is.EqualTo(130));
            Assert.That(lancer.Health, Is.EqualTo(68));
        }

        private static List<BattleEvent> RunToTheEnd(BattleSimulation simulation)
        {
            var events = new List<BattleEvent>();
            while (!simulation.IsOver)
            {
                events.AddRange(simulation.Tick());
            }

            return events;
        }

        private static int CountOf<TEvent>(IReadOnlyList<BattleEvent> events)
            where TEvent : BattleEvent
        {
            int count = 0;
            foreach (BattleEvent battleEvent in events)
            {
                if (battleEvent is TEvent)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
