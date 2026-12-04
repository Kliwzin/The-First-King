using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Presentation.Audio;
using TheFirstKing.Presentation.Map;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class VillageSoundPresenterTests
    {
        private TestSounds _sounds;
        private FakeAudioCatalog _catalog;
        private FakeSfxPlayer _sfx;
        private TestVillage _village;
        private ProductionPhase _production;
        private GameCalendar _calendar;
        private MainNavigation _navigation;
        private FakePlacementFeedback _placement;
        private VillageSoundPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _sounds = new TestSounds();
            _catalog = new FakeAudioCatalog(_sounds);
            _sfx = new FakeSfxPlayer();
            _village = new TestVillage();
            _production = new ProductionPhase(_village.Registry, _village.Wallet);
            _calendar = new GameCalendar(new IDayTickable[] { new ConstructionPhase(_village.Registry), _production }, 60);
            _navigation = new MainNavigation();
            _navigation.ShowVillage();
            _placement = new FakePlacementFeedback();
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
            Assert.Throws<ArgumentNullException>(() => new VillageSoundPresenter(null, _production, _calendar, _navigation, _placement, _catalog, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new VillageSoundPresenter(_village.Registry, null, _calendar, _navigation, _placement, _catalog, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new VillageSoundPresenter(_village.Registry, _production, null, _navigation, _placement, _catalog, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new VillageSoundPresenter(_village.Registry, _production, _calendar, null, _placement, _catalog, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new VillageSoundPresenter(_village.Registry, _production, _calendar, _navigation, null, _catalog, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new VillageSoundPresenter(_village.Registry, _production, _calendar, _navigation, _placement, null, _catalog, _sfx));
            Assert.Throws<ArgumentNullException>(() => new VillageSoundPresenter(_village.Registry, _production, _calendar, _navigation, _placement, _catalog, null, _sfx));
            Assert.Throws<ArgumentNullException>(() => new VillageSoundPresenter(_village.Registry, _production, _calendar, _navigation, _placement, _catalog, _catalog, null));
        }

        [Test]
        public void Constructor_StartingBuildings_AreSilent()
        {
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));

            CreatePresenter();

            Assert.That(_sfx.Played, Is.Empty);
        }

        [Test]
        public void Place_PlaysBuild()
        {
            CreatePresenter();

            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(1, 1));

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _catalog.Build }));
        }

        [Test]
        public void Upgrade_PlaysBuild()
        {
            Building farm = _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            CreatePresenter();

            _village.ConstructionService.TryUpgrade(farm);

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _catalog.Build }));
        }

        [Test]
        public void PassDay_NothingFinishedNorProduced_OnlyTheBell()
        {
            CreatePresenter();

            _calendar.TryAdvanceDay();

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _catalog.PassDay }));
            Assert.That(_sfx.DelayOf(_catalog.PassDay), Is.EqualTo(0f));
        }

        [Test]
        public void PassDay_AWorkFinished_PlaysWorkDoneOnceAfterTheBell()
        {
            CreatePresenter();
            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(1, 1));
            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(4, 1));
            _sfx.Clear();

            _calendar.TryAdvanceDay();

            Assert.That(_sfx.Count(_catalog.WorkDone), Is.EqualTo(1));
            Assert.That(_sfx.DelayOf(_catalog.WorkDone), Is.EqualTo(_catalog.WorkDoneDelaySeconds));
        }

        [Test]
        public void PassDay_TheNextDay_NoWorkDoneAgain()
        {
            CreatePresenter();
            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(1, 1));
            _calendar.TryAdvanceDay();
            _sfx.Clear();

            _calendar.TryAdvanceDay();

            Assert.That(_sfx.Count(_catalog.WorkDone), Is.EqualTo(0));
        }

        [Test]
        public void PassDay_TwoFarmsOnTheVillageScreen_OneFoodCollectionAfterADelay()
        {
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(4, 1));
            CreatePresenter();

            _calendar.TryAdvanceDay();

            SoundCue food = _catalog.GetCollect(ResourceType.Food);
            Assert.That(_sfx.Count(food), Is.EqualTo(1));
            Assert.That(_sfx.DelayOf(food), Is.EqualTo(_catalog.CollectDelaySeconds));
        }

        [Test]
        public void PassDay_OnTheMap_NoCollection()
        {
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            CreatePresenter();
            _navigation.ShowMap();

            _calendar.TryAdvanceDay();

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _catalog.PassDay }));
        }

        [Test]
        public void PassDay_OnlyTheBarracks_NoCollection()
        {
            _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));
            CreatePresenter();

            _calendar.TryAdvanceDay();

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _catalog.PassDay }));
        }

        [Test]
        public void PlacementRejected_PlaysError()
        {
            CreatePresenter();

            _placement.Reject();

            Assert.That(_sfx.Played, Is.EqualTo(new[] { _catalog.Error }));
        }

        [Test]
        public void Dispose_NothingPlaysAnymore()
        {
            Building farm = _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            CreatePresenter();

            _presenter.Dispose();
            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(4, 1));
            _village.ConstructionService.TryUpgrade(farm);
            _calendar.TryAdvanceDay();
            _placement.Reject();

            Assert.That(_sfx.Played, Is.Empty);
        }

        private void CreatePresenter()
        {
            _presenter = new VillageSoundPresenter(_village.Registry, _production, _calendar, _navigation, _placement, _catalog, _catalog, _sfx);
        }
    }
}
