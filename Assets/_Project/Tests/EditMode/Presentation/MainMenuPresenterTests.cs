using System;
using NUnit.Framework;
using TheFirstKing.Presentation.Game;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class MainMenuPresenterTests
    {
        private FakeMainMenuView _view;
        private MainMenuPresenter _presenter;
        private int _quitRequests;

        [SetUp]
        public void SetUp()
        {
            _view = new FakeMainMenuView();
            CreatePresenter(canQuit: true);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
        }

        [Test]
        public void Constructor_NullView_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new MainMenuPresenter(null, true));
        }

        [Test]
        public void Constructor_ShowsTheMenuButtonsWithoutTheCredits()
        {
            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_view.AreCreditsVisible, Is.False);
        }

        [Test]
        public void Constructor_HidesTheHowToPlayPage()
        {
            Assert.That(_view.IsHowToPlayVisible, Is.False);
        }

        [Test]
        public void ClickHowToPlay_ShowsTheHowToPlayPageOnly()
        {
            _view.ClickHowToPlay();

            Assert.That(_view.IsHowToPlayVisible, Is.True);
            Assert.That(_view.AreCreditsVisible, Is.False);
            Assert.That(_view.IsVisible, Is.True);
        }

        [Test]
        public void ClickHowToPlayBack_ShowsTheMenuButtonsAgain()
        {
            _view.ClickHowToPlay();

            _view.ClickHowToPlayBack();

            Assert.That(_view.IsHowToPlayVisible, Is.False);
            Assert.That(_view.IsVisible, Is.True);
        }

        [Test]
        public void ClickCredits_WithTheHowToPlayPageOn_ShowsOnlyTheCredits()
        {
            _view.ClickHowToPlay();

            _view.ClickCredits();

            Assert.That(_view.AreCreditsVisible, Is.True);
            Assert.That(_view.IsHowToPlayVisible, Is.False);
        }

        [Test]
        public void ClickHowToPlay_WithTheCreditsOn_ShowsOnlyTheHowToPlayPage()
        {
            _view.ClickCredits();

            _view.ClickHowToPlay();

            Assert.That(_view.IsHowToPlayVisible, Is.True);
            Assert.That(_view.AreCreditsVisible, Is.False);
        }

        [Test]
        public void Constructor_GameCanQuit_ShowsQuit()
        {
            Assert.That(_view.IsQuitVisible, Is.True);
        }

        [Test]
        public void Constructor_GameCannotQuit_HidesQuit()
        {
            _presenter.Dispose();

            CreatePresenter(canQuit: false);

            Assert.That(_view.IsQuitVisible, Is.False);
        }

        [Test]
        public void ClickPlay_HidesTheMenu()
        {
            _view.ClickPlay();

            Assert.That(_view.IsVisible, Is.False);
        }

        [Test]
        public void ClickCredits_ShowsTheCredits()
        {
            _view.ClickCredits();

            Assert.That(_view.AreCreditsVisible, Is.True);
            Assert.That(_view.IsVisible, Is.True);
        }

        [Test]
        public void ClickCreditsBack_ShowsTheMenuButtonsAgain()
        {
            _view.ClickCredits();

            _view.ClickCreditsBack();

            Assert.That(_view.AreCreditsVisible, Is.False);
            Assert.That(_view.IsVisible, Is.True);
        }

        [Test]
        public void ClickQuit_GameCanQuit_RequestsToQuitOnce()
        {
            _view.ClickQuit();

            Assert.That(_quitRequests, Is.EqualTo(1));
        }

        [Test]
        public void ClickQuit_GameCannotQuit_DoesNothing()
        {
            _presenter.Dispose();
            CreatePresenter(canQuit: false);

            _view.ClickQuit();

            Assert.That(_quitRequests, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_StopsListening()
        {
            _presenter.Dispose();

            _view.ClickPlay();
            _view.ClickHowToPlay();
            _view.ClickCredits();
            _view.ClickQuit();

            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_view.IsHowToPlayVisible, Is.False);
            Assert.That(_view.AreCreditsVisible, Is.False);
            Assert.That(_quitRequests, Is.EqualTo(0));
        }

        private void CreatePresenter(bool canQuit)
        {
            _quitRequests = 0;
            _presenter = new MainMenuPresenter(_view, canQuit);
            _presenter.QuitRequested += () => _quitRequests++;
        }
    }
}
