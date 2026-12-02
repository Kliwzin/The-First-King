using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Game;
using TheFirstKing.Domain.Map;
using TheFirstKing.Tests.EditMode.Map;

namespace TheFirstKing.Tests.EditMode.Game
{
    public sealed class EndConditionsPhaseTests
    {
        // Doc 03: the campaign lasts 60 days.
        private const int TotalDays = 60;

        private TestMap _map;
        private ConquestService _conquest;
        private GameSession _session;
        private EndConditionsPhase _endConditions;
        private List<GameOutcome> _endings;

        [SetUp]
        public void SetUp()
        {
            _map = new TestMap();
            _conquest = _map.CreateConquest();
            _session = new GameSession();
            _endConditions = new EndConditionsPhase(_conquest, _session, TotalDays);

            _endings = new List<GameOutcome>();
            _session.Ended += outcome => _endings.Add(outcome);
        }

        [TearDown]
        public void TearDown()
        {
            _endConditions.Dispose();
        }

        [Test]
        public void Constructor_NullConquest_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new EndConditionsPhase(null, _session, TotalDays));
        }

        [Test]
        public void Constructor_NullSession_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new EndConditionsPhase(_conquest, null, TotalDays));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_LessThanOneDay_ThrowsArgumentOutOfRange(int totalDays)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new EndConditionsPhase(_conquest, _session, totalDays));
        }

        [Test]
        public void Phase_IsEndConditions()
        {
            Assert.That(_endConditions.Phase, Is.EqualTo(DayPhase.EndConditions));
        }

        [Test]
        public void RegionConquered_SomeRegionsLeft_KeepsPlaying()
        {
            ConquerAllBut(1);

            Assert.That(_session.Outcome, Is.EqualTo(GameOutcome.InProgress));
            Assert.That(_endings, Is.Empty);
        }

        [Test]
        public void RegionConquered_LastRegion_EndsInVictory()
        {
            ConquerAll();

            Assert.That(_session.Outcome, Is.EqualTo(GameOutcome.Victory));
            Assert.That(_endings, Is.EqualTo(new[] { GameOutcome.Victory }));
        }

        [TestCase(2)]
        [TestCase(TotalDays)]
        public void OnDayAdvanced_UpToTheLastDay_KeepsPlaying(int newDay)
        {
            _endConditions.OnDayAdvanced(newDay);

            Assert.That(_session.IsOver, Is.False);
        }

        [Test]
        public void OnDayAdvanced_DayAfterTheLastWithRegionsLeft_EndsInDefeat()
        {
            ConquerAllBut(1);

            _endConditions.OnDayAdvanced(TotalDays + 1);

            Assert.That(_session.Outcome, Is.EqualTo(GameOutcome.Defeat));
            Assert.That(_endings, Is.EqualTo(new[] { GameOutcome.Defeat }));
        }

        [Test]
        public void OnDayAdvanced_AfterVictory_KeepsTheVictory()
        {
            ConquerAll();

            _endConditions.OnDayAdvanced(TotalDays + 1);

            Assert.That(_session.Outcome, Is.EqualTo(GameOutcome.Victory));
            Assert.That(_endings, Is.EqualTo(new[] { GameOutcome.Victory }));
        }

        [Test]
        public void RegionConquered_LastRegionAfterDefeat_KeepsTheDefeat()
        {
            ConquerAllBut(1);
            _endConditions.OnDayAdvanced(TotalDays + 1);

            _conquest.Conquer(_map.Beja);

            Assert.That(_session.Outcome, Is.EqualTo(GameOutcome.Defeat));
            Assert.That(_endings, Is.EqualTo(new[] { GameOutcome.Defeat }));
        }

        [Test]
        public void Dispose_ThenLastRegion_DoesNotEndTheCampaign()
        {
            _endConditions.Dispose();

            ConquerAll();

            Assert.That(_session.IsOver, Is.False);
        }

        [Test]
        public void Dispose_Twice_DoesNothing()
        {
            _endConditions.Dispose();

            Assert.DoesNotThrow(() => _endConditions.Dispose());
        }

        [Test]
        public void Calendar_SixtyDaysPassedWithoutConquests_EndsInDefeatOnceAndStops()
        {
            var calendar = new GameCalendar(new IDayTickable[] { _endConditions }, TotalDays);

            // Days 1 to 60 are playable (T28): passing day 60 enters day 61.
            for (int day = GameCalendar.FirstDay; day < TotalDays; day++)
            {
                calendar.TryAdvanceDay();
            }

            Assert.That(_session.IsOver, Is.False);

            calendar.TryAdvanceDay();

            Assert.That(calendar.IsTimeUp, Is.True);
            Assert.That(_session.Outcome, Is.EqualTo(GameOutcome.Defeat));
            Assert.That(calendar.TryAdvanceDay(), Is.False);
            Assert.That(_endings, Is.EqualTo(new[] { GameOutcome.Defeat }));
        }

        [Test]
        public void Calendar_LastRegionConqueredOnTheLastDay_EndsInVictory()
        {
            var calendar = new GameCalendar(new IDayTickable[] { _endConditions }, TotalDays);
            for (int day = GameCalendar.FirstDay; day < TotalDays; day++)
            {
                calendar.TryAdvanceDay();
            }

            ConquerAll();

            Assert.That(calendar.CurrentDay, Is.EqualTo(TotalDays));
            Assert.That(_session.Outcome, Is.EqualTo(GameOutcome.Victory));
        }

        private void ConquerAll()
        {
            ConquerAllBut(0);
        }

        private void ConquerAllBut(int regionsLeft)
        {
            // From north to south, each region next to one already conquered (GDD §5); Beja is the last.
            IRegionDefinition[] order =
            {
                _map.Braganca, _map.Porto, _map.Viseu, _map.Coimbra, _map.Leiria,
                _map.Santarem, _map.Lisboa, _map.Evora, _map.AlcacerDoSal, _map.Beja
            };

            for (int i = 0; i < order.Length - regionsLeft; i++)
            {
                _conquest.Conquer(order[i]);
            }
        }
    }
}
