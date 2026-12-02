using System;
using NUnit.Framework;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Game;
using TheFirstKing.Domain.Map;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Game;
using TheFirstKing.Tests.EditMode.Map;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class GameOverPresenterTests
    {
        // Doc 03: the campaign lasts 60 days; the map has 11 regions.
        private const int TotalDays = 60;

        private TestMap _map;
        private ConquestService _conquest;
        private GameSession _session;
        private EndConditionsPhase _endConditions;
        private GameCalendar _calendar;
        private FakeGameOverView _view;
        private GameOverPresenter _presenter;
        private int _playAgainRequests;

        [SetUp]
        public void SetUp()
        {
            _map = new TestMap();
            _conquest = _map.CreateConquest();
            _session = new GameSession();
            _endConditions = new EndConditionsPhase(_conquest, _session, TotalDays);
            _calendar = new GameCalendar(new IDayTickable[] { _endConditions }, TotalDays);
            _view = new FakeGameOverView();
            _playAgainRequests = 0;
        }

        [TearDown]
        public void TearDown()
        {
            _presenter?.Dispose();
            _presenter = null;
            _endConditions.Dispose();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new GameOverPresenter(null, _conquest, _calendar, _view));
            Assert.Throws<ArgumentNullException>(() => new GameOverPresenter(_session, null, _calendar, _view));
            Assert.Throws<ArgumentNullException>(() => new GameOverPresenter(_session, _conquest, null, _view));
            Assert.Throws<ArgumentNullException>(() => new GameOverPresenter(_session, _conquest, _calendar, null));
        }

        [Test]
        public void Constructor_CampaignInProgress_HidesThePanel()
        {
            CreatePresenter();

            Assert.That(_view.IsVisible, Is.False);
        }

        [Test]
        public void Ended_Victory_ShowsTheRegionsAndTheDays()
        {
            CreatePresenter();
            PassDays(36);

            ConquerAll();

            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_view.Title, Is.EqualTo(UiText.GameOverTitle(GameOutcome.Victory)));
            Assert.That(_view.Details, Is.EqualTo(UiText.GameOverVictoryDetails(11, 37)));
        }

        [Test]
        public void Ended_Defeat_ShowsHowManyRegionsWereConquered()
        {
            CreatePresenter();
            _conquest.Conquer(_map.Porto);
            _conquest.Conquer(_map.Braganca);

            PassDays(TotalDays);

            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_view.Title, Is.EqualTo(UiText.GameOverTitle(GameOutcome.Defeat)));
            Assert.That(_view.Details, Is.EqualTo(UiText.GameOverDefeatDetails(3, 11, TotalDays)));
        }

        [Test]
        public void Constructor_CampaignAlreadyOver_ShowsThePanel()
        {
            PassDays(TotalDays);

            CreatePresenter();

            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_view.Title, Is.EqualTo(UiText.GameOverTitle(GameOutcome.Defeat)));
        }

        [Test]
        public void PlayAgainClicked_CampaignOver_RequestsANewCampaignOnce()
        {
            CreatePresenter();
            PassDays(TotalDays);

            _view.ClickPlayAgain();

            Assert.That(_playAgainRequests, Is.EqualTo(1));
        }

        [Test]
        public void PlayAgainClicked_CampaignInProgress_DoesNothing()
        {
            CreatePresenter();

            _view.ClickPlayAgain();

            Assert.That(_playAgainRequests, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_ThenEnded_KeepsThePanelHidden()
        {
            CreatePresenter();
            _presenter.Dispose();

            PassDays(TotalDays);
            _view.ClickPlayAgain();

            Assert.That(_view.IsVisible, Is.False);
            Assert.That(_playAgainRequests, Is.EqualTo(0));
        }

        private void CreatePresenter()
        {
            _presenter = new GameOverPresenter(_session, _conquest, _calendar, _view);
            _presenter.PlayAgainRequested += () => _playAgainRequests++;
        }

        private void PassDays(int days)
        {
            for (int i = 0; i < days; i++)
            {
                _calendar.TryAdvanceDay();
            }
        }

        private void ConquerAll()
        {
            // From north to south, each region next to one already conquered (GDD §5).
            IRegionDefinition[] order =
            {
                _map.Braganca, _map.Porto, _map.Viseu, _map.Coimbra, _map.Leiria,
                _map.Santarem, _map.Lisboa, _map.Evora, _map.AlcacerDoSal, _map.Beja
            };

            foreach (IRegionDefinition region in order)
            {
                _conquest.Conquer(region);
            }
        }
    }
}
