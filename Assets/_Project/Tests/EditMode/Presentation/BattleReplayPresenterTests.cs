using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class BattleReplayPresenterTests
    {
        private const float TickSeconds = 0.5f;

        private FakeBattleReplayView _board;
        private BattleReplayPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _board = new FakeBattleReplayView();
        }

        [TearDown]
        public void TearDown()
        {
            _presenter?.Dispose();
        }

        [Test]
        public void Constructor_NullUnits_ThrowsArgumentNull()
        {
            BattlePlayback playback = CreatePlayback(out _, TestBattle.Unit(BattleSide.Attacker, 0, 0), TestBattle.Unit(BattleSide.Defender, 9, 0));

            Assert.Throws<ArgumentNullException>(() => new BattleReplayPresenter(null, playback, _board));
        }

        [Test]
        public void Constructor_NullPlayback_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleReplayPresenter(Array.Empty<BattleUnit>(), null, _board));
        }

        [Test]
        public void Constructor_NullBoard_ThrowsArgumentNull()
        {
            BattlePlayback playback = CreatePlayback(out IReadOnlyList<BattleUnit> units, TestBattle.Unit(BattleSide.Attacker, 0, 0), TestBattle.Unit(BattleSide.Defender, 9, 0));

            Assert.Throws<ArgumentNullException>(() => new BattleReplayPresenter(units, playback, null));
        }

        [Test]
        public void Tick_UnitsWalk_MovesEachMarkerByItsIndex()
        {
            BattlePlayback playback = StartReplay(out IReadOnlyList<BattleUnit> units,
                TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman()),
                TestBattle.Unit(BattleSide.Defender, 3, 0, TestBattle.Infantryman()));

            playback.Advance(TickSeconds);

            Assert.That(_board.Moves.Count, Is.EqualTo(2));
            Assert.That(_board.Moves[0], Is.EqualTo((0, units[0].Position)));
            Assert.That(_board.Moves[1], Is.EqualTo((1, units[1].Position)));
        }

        [Test]
        public void Tick_UnitsAttack_ShowsHitsWithHealthLeft()
        {
            BattlePlayback playback = StartReplay(out _,
                TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman()),
                TestBattle.Unit(BattleSide.Defender, 1, 0, TestBattle.Infantryman()));

            playback.Advance(TickSeconds);

            // The Swordsman hits first (12 of 80), then the Infante hits back (9 of 120).
            Assert.That(_board.Hits, Is.EqualTo(new[] { (1, 68f / 80f), (0, 111f / 120f) }));
            Assert.That(_board.Removed, Is.Empty);
        }

        [Test]
        public void Tick_ArcherShoots_SendsAProjectileBeforeTheHit()
        {
            BattlePlayback playback = StartReplay(out _,
                TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Archer()),
                TestBattle.StandingUnit(BattleSide.Defender, 3, 0, TestBattle.Infantryman()));

            playback.Advance(TickSeconds);

            Assert.That(_board.Shots, Is.EqualTo(new[] { (0, 1) }));
            Assert.That(_board.Calls, Is.EqualTo(new[] { "shot 0>1", "hit 1" }));
        }

        [Test]
        public void Tick_MeleeHit_SendsNoProjectile()
        {
            BattlePlayback playback = StartReplay(out _,
                TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman()),
                TestBattle.Unit(BattleSide.Defender, 1, 0, TestBattle.Infantryman()));

            playback.Advance(TickSeconds);

            Assert.That(_board.Hits.Count, Is.EqualTo(2));
            Assert.That(_board.Shots, Is.Empty);
        }

        [Test]
        public void Tick_AreaAttack_HitsEveryVictimWithoutProjectiles()
        {
            BattlePlayback playback = StartReplay(out _,
                TestBattle.Unit(BattleSide.Attacker, 0, 1, TestBattle.Mangonel()),
                TestBattle.StandingUnit(BattleSide.Defender, 4, 1, TestBattle.Infantryman()),
                TestBattle.StandingUnit(BattleSide.Defender, 4, 2, TestBattle.Infantryman()));

            playback.Advance(TickSeconds);

            Assert.That(_board.Hits.Count, Is.EqualTo(2));
            Assert.That(_board.Shots, Is.Empty);
        }

        [Test]
        public void Tick_UnitDies_RemovesItsMarker()
        {
            var fragile = new FakeUnitDefinition().WithCombatStats(maxHealth: 1);
            BattlePlayback playback = StartReplay(out _,
                TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman()),
                TestBattle.Unit(BattleSide.Defender, 1, 0, fragile));

            playback.Advance(TickSeconds);

            Assert.That(_board.Hits, Is.EqualTo(new[] { (1, 0f) }));
            Assert.That(_board.Removed, Is.EqualTo(new[] { 1 }));
        }

        [Test]
        public void Dispose_StopsAnimating()
        {
            BattlePlayback playback = StartReplay(out _,
                TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman()),
                TestBattle.Unit(BattleSide.Defender, 3, 0, TestBattle.Infantryman()));

            _presenter.Dispose();
            playback.Advance(TickSeconds);

            Assert.That(_board.Moves, Is.Empty);
        }

        private BattlePlayback StartReplay(out IReadOnlyList<BattleUnit> units, params BattleUnit[] battleUnits)
        {
            BattlePlayback playback = CreatePlayback(out units, battleUnits);
            _presenter = new BattleReplayPresenter(units, playback, _board);
            return playback;
        }

        private static BattlePlayback CreatePlayback(out IReadOnlyList<BattleUnit> units, params BattleUnit[] battleUnits)
        {
            units = battleUnits;
            var simulation = new BattleSimulation(new FakeBattleSettings(), battleUnits);
            return new BattlePlayback(simulation, TickSeconds);
        }
    }
}
