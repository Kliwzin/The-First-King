using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Presentation.Map;
using TheFirstKing.Presentation.Village;
using TheFirstKing.Tests.EditMode.Buildings;
using TheFirstKing.Tests.EditMode.Map;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class MainScreenPresenterTests
    {
        private MainNavigation _navigation;
        private VillageSelection _villageSelection;
        private MapSelection _mapSelection;
        private FakeMainScreenView _view;
        private FakeActionButtonView _mapButton;
        private MainScreenPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _navigation = new MainNavigation();
            _villageSelection = new VillageSelection();
            _mapSelection = new MapSelection();
            _view = new FakeMainScreenView();
            _mapButton = new FakeActionButtonView();
            _presenter = new MainScreenPresenter(_navigation, _villageSelection, _mapSelection, _view, _mapButton);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new MainScreenPresenter(null, _villageSelection, _mapSelection, _view, _mapButton));
            Assert.Throws<ArgumentNullException>(() => new MainScreenPresenter(_navigation, null, _mapSelection, _view, _mapButton));
            Assert.Throws<ArgumentNullException>(() => new MainScreenPresenter(_navigation, _villageSelection, null, _view, _mapButton));
            Assert.Throws<ArgumentNullException>(() => new MainScreenPresenter(_navigation, _villageSelection, _mapSelection, null, _mapButton));
            Assert.Throws<ArgumentNullException>(() => new MainScreenPresenter(_navigation, _villageSelection, _mapSelection, _view, null));
        }

        [Test]
        public void Constructor_ShowsTheMapAndEnablesTheMapButton()
        {
            Assert.That(_view.Shown, Is.EqualTo(new[] { MainScreen.Map }));
            Assert.That(_mapButton.IsInteractable, Is.True);
        }

        [Test]
        public void NavigationToVillage_ShowsTheVillage()
        {
            _navigation.ShowVillage();

            Assert.That(_view.Current, Is.EqualTo(MainScreen.Village));
        }

        [Test]
        public void ClickMapButton_GoesBackToTheMap()
        {
            _navigation.ShowVillage();

            _mapButton.Click();

            Assert.That(_navigation.Current, Is.EqualTo(MainScreen.Map));
            Assert.That(_view.Current, Is.EqualTo(MainScreen.Map));
        }

        [Test]
        public void LeavingTheMap_ClosesTheRegionPanel()
        {
            _mapSelection.Select(new FakeRegionDefinition());

            _navigation.ShowVillage();

            Assert.That(_mapSelection.HasSelection, Is.False);
        }

        [Test]
        public void LeavingTheVillage_DropsTheBuildingInHand()
        {
            _navigation.ShowVillage();
            _villageSelection.StartPlacing(new FakeBuildingDefinition(new Footprint(2, 2), ResourceCost.Empty));

            _mapButton.Click();

            Assert.That(_villageSelection.IsPlacing, Is.False);
        }

        [Test]
        public void Dispose_StopsListening()
        {
            _presenter.Dispose();

            _navigation.ShowVillage();
            _mapButton.Click();

            Assert.That(_view.Shown.Count, Is.EqualTo(1));
            Assert.That(_navigation.Current, Is.EqualTo(MainScreen.Village));
        }
    }
}
