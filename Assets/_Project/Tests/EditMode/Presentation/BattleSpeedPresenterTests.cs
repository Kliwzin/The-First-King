using System;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class BattleSpeedPresenterTests
    {
        // Doc 03: half a second per tick at normal speed.
        private const float TickSeconds = 0.5f;

        private BattleSpeed _speed;
        private BattlePlayback _playback;
        private FakeBattleSpeedView _view;
        private BattleSpeedPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _speed = new BattleSpeed(new[] { 1, 2 });
            _playback = CreatePlayback(LongBattle());
            _view = new FakeBattleSpeedView();
            _presenter = new BattleSpeedPresenter(_speed, _playback, _view);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattleSpeedPresenter(null, _playback, _view));
            Assert.Throws<ArgumentNullException>(() => new BattleSpeedPresenter(_speed, null, _view));
            Assert.Throws<ArgumentNullException>(() => new BattleSpeedPresenter(_speed, _playback, null));
        }

        [Test]
        public void Constructor_TwoSpeeds_ShowsTheButtonWithTheCurrentSpeed()
        {
            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_view.Label, Is.EqualTo(UiText.BattleSpeed(1)));
            Assert.That(_playback.SpeedMultiplier, Is.EqualTo(1));
        }

        [Test]
        public void Constructor_SpeedChosenInAnEarlierBattle_PlaysThisOneAtThatSpeed()
        {
            _presenter.Dispose();
            _speed.Next();
            BattlePlayback playback = CreatePlayback(LongBattle());

            _presenter = new BattleSpeedPresenter(_speed, playback, _view);

            Assert.That(playback.SpeedMultiplier, Is.EqualTo(2));
            Assert.That(_view.Label, Is.EqualTo(UiText.BattleSpeed(2)));
        }

        [Test]
        public void Constructor_SingleSpeed_HidesTheButton()
        {
            _presenter.Dispose();

            _presenter = new BattleSpeedPresenter(new BattleSpeed(new[] { 1 }), _playback, _view);

            Assert.That(_view.IsVisible, Is.False);
        }

        [Test]
        public void Click_GoesToTheNextSpeedAndAppliesIt()
        {
            _view.Click();

            Assert.That(_speed.Multiplier, Is.EqualTo(2));
            Assert.That(_playback.SpeedMultiplier, Is.EqualTo(2));
            Assert.That(_view.Label, Is.EqualTo(UiText.BattleSpeed(2)));
        }

        [Test]
        public void Click_AtTheLastSpeed_GoesBackToNormal()
        {
            _view.Click();

            _view.Click();

            Assert.That(_playback.SpeedMultiplier, Is.EqualTo(1));
            Assert.That(_view.Label, Is.EqualTo(UiText.BattleSpeed(1)));
        }

        [Test]
        public void Click_DoubleSpeed_TheBattlePlaysTwiceAsFast()
        {
            _view.Click();

            _playback.Advance(TickSeconds);

            Assert.That(_playback.Simulation.TicksElapsed, Is.EqualTo(2));
        }

        [Test]
        public void BattleEnds_HidesTheButton()
        {
            _presenter.Dispose();
            _playback = CreatePlayback(QuickVictory());
            _presenter = new BattleSpeedPresenter(_speed, _playback, _view);

            _playback.Advance(TickSeconds);

            Assert.That(_playback.IsFinished, Is.True);
            Assert.That(_view.IsVisible, Is.False);
        }

        [Test]
        public void Click_AfterTheBattleEnded_DoesNothing()
        {
            _presenter.Dispose();
            _playback = CreatePlayback(QuickVictory());
            _presenter = new BattleSpeedPresenter(_speed, _playback, _view);
            _playback.Advance(TickSeconds);

            _view.Click();

            Assert.That(_speed.Multiplier, Is.EqualTo(1));
        }

        [Test]
        public void Dispose_StopsListening()
        {
            _presenter.Dispose();

            _view.Click();

            Assert.That(_speed.Multiplier, Is.EqualTo(1));
            Assert.That(_playback.SpeedMultiplier, Is.EqualTo(1));
        }

        private static BattlePlayback CreatePlayback(BattleSimulation simulation)
        {
            return new BattlePlayback(simulation, TickSeconds);
        }

        /// <summary>Far apart, so the battle lasts many ticks.</summary>
        private static BattleSimulation LongBattle()
        {
            return new BattleSimulation(
                new FakeBattleSettings(),
                new[]
                {
                    TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman()),
                    TestBattle.Unit(BattleSide.Defender, 9, 5, TestBattle.Infantryman())
                });
        }

        /// <summary>A Swordsman next to a defender with 1 health: the first blow ends the battle.</summary>
        private static BattleSimulation QuickVictory()
        {
            var fragile = new FakeUnitDefinition().WithCombatStats(maxHealth: 1);
            return new BattleSimulation(
                new FakeBattleSettings(),
                new[]
                {
                    TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman()),
                    TestBattle.Unit(BattleSide.Defender, 1, 0, fragile)
                });
        }
    }
}
