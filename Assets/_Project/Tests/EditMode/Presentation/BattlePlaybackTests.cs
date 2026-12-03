using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Tests.EditMode.Combat;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class BattlePlaybackTests
    {
        // Doc 03: half a second per tick.
        private const float TickSeconds = 0.5f;

        private BattleSimulation _simulation;
        private BattlePlayback _playback;
        private List<IReadOnlyList<BattleEvent>> _ticks;
        private List<BattleOutcome> _outcomes;

        [SetUp]
        public void SetUp()
        {
            // Far apart, so the battle lasts many ticks.
            _simulation = CreateSimulation(
                TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman()),
                TestBattle.Unit(BattleSide.Defender, 9, 5, TestBattle.Infantryman()));
            _playback = CreatePlayback(_simulation);
        }

        [Test]
        public void Constructor_NullSimulation_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BattlePlayback(null, TickSeconds));
        }

        [TestCase(0f)]
        [TestCase(-0.5f)]
        public void Constructor_TickNotPositive_ThrowsArgumentOutOfRange(float tickSeconds)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new BattlePlayback(_simulation, tickSeconds));
        }

        [Test]
        public void Constructor_BattleAlreadyOver_ThrowsArgument()
        {
            BattleSimulation simulation = CreateQuickVictory();
            simulation.Tick();

            Assert.Throws<ArgumentException>(() => new BattlePlayback(simulation, TickSeconds));
        }

        [Test]
        public void Advance_NegativeTime_ThrowsArgumentOutOfRange()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _playback.Advance(-0.1f));
        }

        [Test]
        public void Advance_LessThanOneTick_RunsNoTick()
        {
            _playback.Advance(0.4f);

            Assert.That(_ticks, Is.Empty);
            Assert.That(_simulation.TicksElapsed, Is.EqualTo(0));
        }

        [Test]
        public void Advance_ExactlyOneTick_RunsOneTickAndReportsItsEvents()
        {
            _playback.Advance(TickSeconds);

            Assert.That(_ticks.Count, Is.EqualTo(1));
            Assert.That(_simulation.TicksElapsed, Is.EqualTo(1));
            Assert.That(_ticks[0].Count, Is.GreaterThan(0));
        }

        [Test]
        public void Advance_SeveralTicksAtOnce_RunsAllOfThem()
        {
            _playback.Advance(1.25f);

            Assert.That(_ticks.Count, Is.EqualTo(2));
        }

        [Test]
        public void Advance_SmallSteps_AddUpToATick()
        {
            _playback.Advance(0.25f);
            _playback.Advance(0.25f);

            Assert.That(_ticks.Count, Is.EqualTo(1));
        }

        [Test]
        public void Advance_TickThatEndsTheBattle_RaisesFinishedOnceWithOutcome()
        {
            BattlePlayback playback = CreatePlayback(CreateQuickVictory());

            playback.Advance(TickSeconds * 3);

            Assert.That(_outcomes, Is.EqualTo(new[] { BattleOutcome.AttackerVictory }));
            Assert.That(playback.IsFinished, Is.True);
        }

        [Test]
        public void Advance_AfterTheEnd_RunsNoMoreTicks()
        {
            BattlePlayback playback = CreatePlayback(CreateQuickVictory());
            playback.Advance(TickSeconds);

            playback.Advance(TickSeconds * 10);

            Assert.That(_ticks.Count, Is.EqualTo(1));
            Assert.That(_outcomes.Count, Is.EqualTo(1));
        }

        [Test]
        public void Simulation_IsTheBattleBeingPlayed()
        {
            BattlePlayback playback = CreatePlayback(_simulation);

            Assert.That(playback.Simulation, Is.SameAs(_simulation));
        }

        [Test]
        public void SpeedMultiplier_NewPlayback_IsNormal()
        {
            Assert.That(_playback.SpeedMultiplier, Is.EqualTo(BattlePlayback.NormalSpeed));
            Assert.That(_playback.TickIntervalSeconds, Is.EqualTo(TickSeconds));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void SetSpeedMultiplier_BelowNormal_ThrowsArgumentOutOfRange(int multiplier)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _playback.SetSpeedMultiplier(multiplier));
        }

        [Test]
        public void SetSpeedMultiplier_Double_HalvesTheInterval()
        {
            _playback.SetSpeedMultiplier(2);

            Assert.That(_playback.SpeedMultiplier, Is.EqualTo(2));
            Assert.That(_playback.TickIntervalSeconds, Is.EqualTo(TickSeconds / 2));
        }

        [Test]
        public void Advance_DoubleSpeed_RunsATickEveryHalfInterval()
        {
            _playback.SetSpeedMultiplier(2);

            _playback.Advance(TickSeconds);

            Assert.That(_ticks.Count, Is.EqualTo(2));
            Assert.That(_simulation.TicksElapsed, Is.EqualTo(2));
        }

        [Test]
        public void Advance_DoubleSpeed_LessThanHalfAnInterval_RunsNoTick()
        {
            _playback.SetSpeedMultiplier(2);

            _playback.Advance(0.2f);

            Assert.That(_ticks, Is.Empty);
        }

        [Test]
        public void SetSpeedMultiplier_HalfwayThroughATick_KeepsTheProgressOfThatTick()
        {
            // Half a tick at 1x (0.25 of 0.5 s) is half a tick at 2x (0.125 of 0.25 s).
            _playback.Advance(0.25f);

            _playback.SetSpeedMultiplier(2);
            _playback.Advance(0.125f);

            Assert.That(_ticks.Count, Is.EqualTo(1));
        }

        [Test]
        public void SetSpeedMultiplier_BackToNormal_RunsAtTheNormalIntervalAgain()
        {
            _playback.SetSpeedMultiplier(2);
            _playback.SetSpeedMultiplier(BattlePlayback.NormalSpeed);

            _playback.Advance(0.4f);

            Assert.That(_ticks, Is.Empty);
            Assert.That(_playback.TickIntervalSeconds, Is.EqualTo(TickSeconds));
        }

        [Test]
        public void IsFinished_BattleInProgress_IsFalse()
        {
            _playback.Advance(TickSeconds);

            Assert.That(_playback.IsFinished, Is.False);
            Assert.That(_outcomes, Is.Empty);
        }

        private static BattleSimulation CreateSimulation(params BattleUnit[] units)
        {
            return new BattleSimulation(new FakeBattleSettings(), units);
        }

        /// <summary>A Swordsman next to a defender with 1 health: the first blow ends the battle.</summary>
        private static BattleSimulation CreateQuickVictory()
        {
            var fragile = new FakeUnitDefinition().WithCombatStats(maxHealth: 1);
            return CreateSimulation(
                TestBattle.Unit(BattleSide.Attacker, 0, 0, TestBattle.Swordsman()),
                TestBattle.Unit(BattleSide.Defender, 1, 0, fragile));
        }

        private BattlePlayback CreatePlayback(BattleSimulation simulation)
        {
            _ticks = new List<IReadOnlyList<BattleEvent>>();
            _outcomes = new List<BattleOutcome>();

            var playback = new BattlePlayback(simulation, TickSeconds);
            playback.Ticked += events => _ticks.Add(events);
            playback.Finished += outcome => _outcomes.Add(outcome);
            return playback;
        }
    }
}
