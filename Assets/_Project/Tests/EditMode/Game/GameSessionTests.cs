using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Game;

namespace TheFirstKing.Tests.EditMode.Game
{
    public sealed class GameSessionTests
    {
        private GameSession _session;
        private List<GameOutcome> _endings;

        [SetUp]
        public void SetUp()
        {
            _session = new GameSession();
            _endings = new List<GameOutcome>();
            _session.Ended += outcome => _endings.Add(outcome);
        }

        [Test]
        public void Constructor_NewCampaign_IsInProgress()
        {
            Assert.That(_session.Outcome, Is.EqualTo(GameOutcome.InProgress));
            Assert.That(_session.IsOver, Is.False);
        }

        [TestCase(GameOutcome.Victory)]
        [TestCase(GameOutcome.Defeat)]
        public void End_InProgress_KeepsTheOutcomeAndRaisesEndedOnce(GameOutcome outcome)
        {
            _session.End(outcome);

            Assert.That(_session.Outcome, Is.EqualTo(outcome));
            Assert.That(_session.IsOver, Is.True);
            Assert.That(_endings, Is.EqualTo(new[] { outcome }));
        }

        [Test]
        public void End_InProgressOutcome_ThrowsArgumentAndKeepsPlaying()
        {
            Assert.Throws<ArgumentException>(() => _session.End(GameOutcome.InProgress));

            Assert.That(_session.IsOver, Is.False);
            Assert.That(_endings, Is.Empty);
        }

        [Test]
        public void End_AlreadyOver_ThrowsInvalidOperationAndKeepsTheFirstEnding()
        {
            _session.End(GameOutcome.Defeat);

            Assert.Throws<InvalidOperationException>(() => _session.End(GameOutcome.Victory));

            Assert.That(_session.Outcome, Is.EqualTo(GameOutcome.Defeat));
            Assert.That(_endings, Is.EqualTo(new[] { GameOutcome.Defeat }));
        }
    }
}
