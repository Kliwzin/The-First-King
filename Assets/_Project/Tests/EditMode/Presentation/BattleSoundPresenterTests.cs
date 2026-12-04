using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Audio;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class BattleSoundPresenterTests
    {
        private const float TickSeconds = 0.5f;

        private TestSounds _sounds;
        private FakeAudioCatalog _catalog;
        private FakeMusicPlayer _musicPlayer;
        private GameMusic _music;
        private FakeSfxPlayer _sfx;
        private BattleSoundPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _sounds = new TestSounds();
            _catalog = new FakeAudioCatalog(_sounds);
            _musicPlayer = new FakeMusicPlayer();
            _music = new GameMusic(_musicPlayer, _catalog);
            _music.PlayBattle();
            _sfx = new FakeSfxPlayer();
            _presenter = null;
        }

        [TearDown]
        public void TearDown()
        {
            _presenter?.Dispose();
            _sounds.DestroyAll();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            BattlePlayback playback = Playback(TestBattle.Unit(BattleSide.Attacker, 0, 0), TestBattle.Unit(BattleSide.Defender, 9, 0));

            Assert.Throws<ArgumentNullException>(() => new BattleSoundPresenter(null, _catalog, _catalog, _music, _sfx));
            Assert.Throws<ArgumentNullException>(() => new BattleSoundPresenter(playback, null, _catalog, _music, _sfx));
            Assert.Throws<ArgumentNullException>(() => new BattleSoundPresenter(playback, _catalog, null, _music, _sfx));
            Assert.Throws<ArgumentNullException>(() => new BattleSoundPresenter(playback, _catalog, _catalog, null, _sfx));
            Assert.Throws<ArgumentNullException>(() => new BattleSoundPresenter(playback, _catalog, _catalog, _music, null));
        }

        [Test]
        public void Constructor_BattleStarts_PlaysTheHorn()
        {
            Start(TestBattle.Unit(BattleSide.Attacker, 0, 0), TestBattle.Unit(BattleSide.Defender, 9, 0));

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _catalog.BattleStart }));
        }

        [Test]
        public void Tick_TwoTroopsHit_EachPlaysItsAttackSound()
        {
            FakeUnitDefinition swordsman = TestBattle.Swordsman();
            UnitSounds swordsmanSounds = _catalog.WithUnit(swordsman, "espadachim");
            BattlePlayback playback = Start(
                TestBattle.Unit(BattleSide.Attacker, 0, 0, swordsman),
                TestBattle.Unit(BattleSide.Defender, 1, 0, Sturdy()));
            _sfx.Clear();

            playback.Advance(TickSeconds);

            // The swordsman has its own sound; the defender, a melee troop without one, gets the default.
            Assert.That(_sfx.Played, Is.EqualTo(new[] { swordsmanSounds.Attack, _catalog.DefaultMeleeAttack }));
        }

        [Test]
        public void Tick_RangedTroopWithoutOwnSound_PlaysTheDefaultRanged()
        {
            BattlePlayback playback = Start(
                TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Archer()),
                TestBattle.Unit(BattleSide.Defender, 2, 0, Sturdy()));
            _sfx.Clear();

            playback.Advance(TickSeconds);

            Assert.That(_sfx.Count(_catalog.DefaultRangedAttack), Is.EqualTo(1));
        }

        [Test]
        public void Tick_TroopDies_PlaysItsDeathAfterTheHit()
        {
            FakeUnitDefinition fragile = new FakeUnitDefinition().WithCombatStats(maxHealth: 1);
            UnitSounds fragileSounds = _catalog.WithUnit(fragile, "fragil");
            BattlePlayback playback = Start(
                TestBattle.Unit(BattleSide.Attacker, 0, 0),
                TestBattle.Unit(BattleSide.Defender, 1, 0, fragile));
            _sfx.Clear();

            playback.Advance(TickSeconds);

            Assert.That(_sfx.Played.IndexOf(_catalog.DefaultMeleeAttack), Is.LessThan(_sfx.Played.IndexOf(fragileSounds.Death)));
            Assert.That(_sfx.Count(fragileSounds.Death), Is.EqualTo(1));
        }

        [Test]
        public void Tick_ThreeEqualHits_PlaysOnlyUpToTheLimit()
        {
            _catalog.MaxSameSoundPerTick = 2;
            BattlePlayback playback = Start(
                TestBattle.Unit(BattleSide.Attacker, 0, 0),
                TestBattle.Unit(BattleSide.Attacker, 0, 1),
                TestBattle.Unit(BattleSide.Attacker, 0, 2),
                TestBattle.Unit(BattleSide.Defender, 1, 1, Sturdy().WithCombatStats(maxHealth: 1000, damage: 0)));
            _sfx.Clear();

            playback.Advance(TickSeconds);

            // Four melee hits with the same default sound (three attackers + the defender): two play.
            Assert.That(_sfx.Count(_catalog.DefaultMeleeAttack), Is.EqualTo(2));
        }

        [Test]
        public void Tick_NextTick_TheLimitStartsAgain()
        {
            _catalog.MaxSameSoundPerTick = 1;
            BattlePlayback playback = Start(
                TestBattle.Unit(BattleSide.Attacker, 0, 0),
                TestBattle.Unit(BattleSide.Attacker, 0, 1),
                TestBattle.Unit(BattleSide.Defender, 1, 0, Sturdy().WithCombatStats(maxHealth: 1000, damage: 0)));
            _sfx.Clear();

            playback.Advance(TickSeconds);
            playback.Advance(TickSeconds);

            Assert.That(_sfx.Count(_catalog.DefaultMeleeAttack), Is.EqualTo(2));
        }

        [Test]
        public void Tick_AreaAttackHitsTwoTroops_PlaysTheShotOnceAndTheImpactOnceLater()
        {
            FakeUnitDefinition mangonel = TestBattle.Mangonel();
            UnitSounds mangonelSounds = _catalog.WithUnit(mangonel, "manganela", withAreaImpact: true);
            FakeUnitDefinition target = Sturdy().WithCombatStats(maxHealth: 1000, damage: 0, attackRange: 1, moveTicks: 100);
            BattlePlayback playback = Start(
                TestBattle.StandingUnit(BattleSide.Attacker, 0, 0, mangonel),
                TestBattle.StandingUnit(BattleSide.Defender, 3, 0, target),
                TestBattle.StandingUnit(BattleSide.Defender, 3, 1, target));
            _sfx.Clear();

            playback.Advance(TickSeconds);

            Assert.That(_sfx.Count(mangonelSounds.Attack), Is.EqualTo(1));
            Assert.That(_sfx.Count(mangonelSounds.AreaImpact), Is.EqualTo(1));
            Assert.That(_sfx.DelayOf(mangonelSounds.AreaImpact), Is.EqualTo(_catalog.AreaImpactDelaySeconds));
        }

        [Test]
        public void Finished_PlayerWins_StopsTheMusicAndPlaysVictory()
        {
            BattlePlayback playback = Start(
                TestBattle.Unit(BattleSide.Attacker, 0, 0),
                TestBattle.Unit(BattleSide.Defender, 1, 0, new FakeUnitDefinition().WithCombatStats(maxHealth: 1)));

            playback.Advance(TickSeconds);

            Assert.That(_musicPlayer.Playing, Is.Null);
            Assert.That(_sfx.Played[_sfx.Played.Count - 1], Is.SameAs(_catalog.Victory));
        }

        [Test]
        public void Finished_PlayerLoses_StopsTheMusicAndPlaysDefeat()
        {
            BattlePlayback playback = Start(
                TestBattle.Unit(BattleSide.Attacker, 0, 0, new FakeUnitDefinition().WithCombatStats(maxHealth: 1, damage: 0)),
                TestBattle.Unit(BattleSide.Defender, 1, 0));

            playback.Advance(TickSeconds);

            Assert.That(_musicPlayer.Playing, Is.Null);
            Assert.That(_sfx.Played[_sfx.Played.Count - 1], Is.SameAs(_catalog.Defeat));
        }

        [Test]
        public void Dispose_NextTick_PlaysNothing()
        {
            BattlePlayback playback = Start(TestBattle.Unit(BattleSide.Attacker, 0, 0), TestBattle.Unit(BattleSide.Defender, 1, 0, Sturdy()));
            _sfx.Clear();

            _presenter.Dispose();
            playback.Advance(TickSeconds);

            Assert.That(_sfx.Played, Is.Empty);
        }

        private static FakeUnitDefinition Sturdy()
        {
            return new FakeUnitDefinition().WithCombatStats(maxHealth: 1000);
        }

        private BattlePlayback Start(params BattleUnit[] units)
        {
            BattlePlayback playback = Playback(units);
            _presenter = new BattleSoundPresenter(playback, _catalog, _catalog, _music, _sfx);
            return playback;
        }

        private static BattlePlayback Playback(params BattleUnit[] units)
        {
            return new BattlePlayback(new BattleSimulation(new FakeBattleSettings(), units), TickSeconds);
        }
    }
}
