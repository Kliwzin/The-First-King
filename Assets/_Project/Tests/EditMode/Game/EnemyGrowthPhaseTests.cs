using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Game;

namespace TheFirstKing.Tests.EditMode.Game
{
    public sealed class EnemyGrowthPhaseTests
    {
        private FakeEnemyGrowthSettings _settings;
        private EnemyGrowthPhase _growth;
        private List<int> _growths;

        [SetUp]
        public void SetUp()
        {
            _settings = new FakeEnemyGrowthSettings();
            _growth = new EnemyGrowthPhase(_settings);

            _growths = new List<int>();
            _growth.Grew += strengthPercent => _growths.Add(strengthPercent);
        }

        [Test]
        public void Constructor_NullSettings_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new EnemyGrowthPhase(null));
        }

        [TestCase(0, 10, 5)]
        [TestCase(10, -1, 5)]
        [TestCase(10, 10, -1)]
        public void Constructor_SettingOutOfRange_ThrowsArgument(int intervalDays, int percent, int maxCount)
        {
            var settings = new FakeEnemyGrowthSettings
            {
                EnemyGrowthIntervalDays = intervalDays,
                EnemyGrowthPercent = percent,
                EnemyGrowthMaxCount = maxCount
            };

            Assert.Throws<ArgumentException>(() => new EnemyGrowthPhase(settings));
        }

        [Test]
        public void Constructor_NewCampaign_EnemiesAtBaseStrength()
        {
            Assert.That(_growth.GrowthCount, Is.EqualTo(0));
            Assert.That(_growth.StrengthPercent, Is.EqualTo(100));
        }

        [Test]
        public void Phase_IsEnemyGrowth()
        {
            Assert.That(_growth.Phase, Is.EqualTo(DayPhase.EnemyGrowth));
        }

        [Test]
        public void OnDayAdvanced_BeforeDayEleven_DoesNotGrow()
        {
            for (int day = 2; day <= 10; day++)
            {
                _growth.OnDayAdvanced(day);
            }

            Assert.That(_growth.StrengthPercent, Is.EqualTo(100));
            Assert.That(_growths, Is.Empty);
        }

        [Test]
        public void OnDayAdvanced_EnteringDayEleven_GrowsTenPercentOnce()
        {
            _growth.OnDayAdvanced(11);

            Assert.That(_growth.GrowthCount, Is.EqualTo(1));
            Assert.That(_growth.StrengthPercent, Is.EqualTo(110));
            Assert.That(_growths, Is.EqualTo(new[] { 110 }));
        }

        [Test]
        public void OnDayAdvanced_DaysBetweenGrowths_DoNotGrowAgain()
        {
            _growth.OnDayAdvanced(11);

            for (int day = 12; day <= 20; day++)
            {
                _growth.OnDayAdvanced(day);
            }

            Assert.That(_growth.StrengthPercent, Is.EqualTo(110));
            Assert.That(_growths, Is.EqualTo(new[] { 110 }));
        }

        [Test]
        public void Calendar_SixtyDays_GrowsOnDays11To51UpToFiftyPercent()
        {
            var growthDays = new List<int>();
            var calendar = new GameCalendar(new IDayTickable[] { _growth }, 60);
            _growth.Grew += _ => growthDays.Add(calendar.CurrentDay + 1);

            while (calendar.TryAdvanceDay())
            {
            }

            // GDD §8 / doc 03: +10% on entering days 11, 21, 31, 41 and 51, cumulative over the base.
            Assert.That(growthDays, Is.EqualTo(new[] { 11, 21, 31, 41, 51 }));
            Assert.That(_growths, Is.EqualTo(new[] { 110, 120, 130, 140, 150 }));
            Assert.That(_growth.StrengthPercent, Is.EqualTo(150));
        }

        [Test]
        public void OnDayAdvanced_PastTheLimit_StaysAtTheMaximum()
        {
            _growth.OnDayAdvanced(51);
            _growth.OnDayAdvanced(61);
            _growth.OnDayAdvanced(101);

            Assert.That(_growth.GrowthCount, Is.EqualTo(5));
            Assert.That(_growth.StrengthPercent, Is.EqualTo(150));
            Assert.That(_growths, Is.EqualTo(new[] { 150 }));
        }

        [Test]
        public void OnDayAdvanced_ZeroPercent_KeepsBaseStrength()
        {
            var growth = new EnemyGrowthPhase(new FakeEnemyGrowthSettings { EnemyGrowthPercent = 0 });

            growth.OnDayAdvanced(51);

            Assert.That(growth.StrengthPercent, Is.EqualTo(100));
        }

        [Test]
        public void OnDayAdvanced_ZeroMaxCount_NeverGrows()
        {
            var growth = new EnemyGrowthPhase(new FakeEnemyGrowthSettings { EnemyGrowthMaxCount = 0 });
            var growths = new List<int>();
            growth.Grew += strengthPercent => growths.Add(strengthPercent);

            growth.OnDayAdvanced(51);

            Assert.That(growth.StrengthPercent, Is.EqualTo(100));
            Assert.That(growths, Is.Empty);
        }

        [Test]
        public void TryGetNextGrowthDay_NewCampaign_IsDayEleven()
        {
            bool found = _growth.TryGetNextGrowthDay(out int day);

            Assert.That(found, Is.True);
            Assert.That(day, Is.EqualTo(11));
        }

        [Test]
        public void TryGetNextGrowthDay_AfterFirstGrowth_IsDayTwentyOne()
        {
            _growth.OnDayAdvanced(11);

            _growth.TryGetNextGrowthDay(out int day);

            Assert.That(day, Is.EqualTo(21));
        }

        [Test]
        public void TryGetNextGrowthDay_AtTheLimit_ReturnsFalse()
        {
            _growth.OnDayAdvanced(51);

            bool found = _growth.TryGetNextGrowthDay(out int day);

            Assert.That(found, Is.False);
            Assert.That(day, Is.EqualTo(0));
        }

        [Test]
        public void Settings_ChangedAfterCreation_AreNotRead()
        {
            _settings.EnemyGrowthPercent = 50;

            _growth.OnDayAdvanced(11);

            Assert.That(_growth.StrengthPercent, Is.EqualTo(110));
        }
    }
}
