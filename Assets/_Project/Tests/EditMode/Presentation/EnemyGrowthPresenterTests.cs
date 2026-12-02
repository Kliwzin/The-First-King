using System;
using NUnit.Framework;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Game;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.HUD;
using TheFirstKing.Tests.EditMode.Game;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class EnemyGrowthPresenterTests
    {
        // Doc 03: 60 days; the fake settings grow +10% every 10 days, at most 5 times.
        private const int TotalDays = 60;

        private EnemyGrowthPhase _growth;
        private GameCalendar _calendar;
        private FakeTextView _view;
        private EnemyGrowthPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            CreateCampaign(TotalDays);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new EnemyGrowthPresenter(null, _growth, _view));
            Assert.Throws<ArgumentNullException>(() => new EnemyGrowthPresenter(_calendar, null, _view));
            Assert.Throws<ArgumentNullException>(() => new EnemyGrowthPresenter(_calendar, _growth, null));
        }

        [Test]
        public void Constructor_FirstDay_CountsDownToDayEleven()
        {
            Assert.That(_view.Text, Is.EqualTo(UiText.EnemyGrowthCountdown(100, 10)));
        }

        [Test]
        public void DayAdvanced_DayTen_SaysTomorrow()
        {
            PassDays(9);

            Assert.That(_view.Text, Is.EqualTo(UiText.EnemyGrowthCountdown(100, 1)));
        }

        [Test]
        public void DayAdvanced_DayEleven_ShowsTheGrowthAndTheNextCountdown()
        {
            PassDays(10);

            Assert.That(_view.Text, Is.EqualTo(UiText.EnemyGrowthCountdown(110, 10)));
        }

        [Test]
        public void DayAdvanced_AfterTheLastGrowth_ShowsTheFinalStrength()
        {
            PassDays(50);

            Assert.That(_view.Text, Is.EqualTo(UiText.EnemyGrowthFinal(150)));
        }

        [Test]
        public void DayAdvanced_NextGrowthAfterTheLastDay_ShowsTheFinalStrength()
        {
            _presenter.Dispose();
            CreateCampaign(15);

            PassDays(10);

            Assert.That(_view.Text, Is.EqualTo(UiText.EnemyGrowthFinal(110)));
        }

        [Test]
        public void Dispose_ThenDayAdvanced_KeepsTheOldText()
        {
            _presenter.Dispose();

            PassDays(10);

            Assert.That(_view.Text, Is.EqualTo(UiText.EnemyGrowthCountdown(100, 10)));
        }

        private void CreateCampaign(int totalDays)
        {
            _growth = new EnemyGrowthPhase(new FakeEnemyGrowthSettings());
            _calendar = new GameCalendar(new IDayTickable[] { _growth }, totalDays);
            _view = new FakeTextView();
            _presenter = new EnemyGrowthPresenter(_calendar, _growth, _view);
        }

        private void PassDays(int days)
        {
            for (int i = 0; i < days; i++)
            {
                _calendar.TryAdvanceDay();
            }
        }
    }
}
