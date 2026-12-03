using System;
using System.Linq;
using NUnit.Framework;
using TheFirstKing.Domain.Map;
using TheFirstKing.Presentation.Map;
using TheFirstKing.Tests.EditMode.Map;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class RegionMapPresenterTests
    {
        private TestMap _map;
        private ConquestService _conquest;
        private FakeRegionCatalog _catalog;
        private MapSelection _selection;
        private MainNavigation _navigation;
        private FakeRegionMapView _view;
        private RegionMapPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _map = new TestMap();
            _conquest = _map.CreateConquest();
            _catalog = new FakeRegionCatalog();
            _selection = new MapSelection();
            _navigation = new MainNavigation();
            _view = new FakeRegionMapView();

            // NUnit reuses this object for every test of the class: anything a test changes must start over here.
            _presenter = null;
        }

        [TearDown]
        public void TearDown()
        {
            _presenter?.Dispose();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new RegionMapPresenter(null, _catalog, _map.Guimaraes, _selection, _navigation, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionMapPresenter(_conquest, null, _map.Guimaraes, _selection, _navigation, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionMapPresenter(_conquest, _catalog, null, _selection, _navigation, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionMapPresenter(_conquest, _catalog, _map.Guimaraes, null, _navigation, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionMapPresenter(_conquest, _catalog, _map.Guimaraes, _selection, null, _view));
            Assert.Throws<ArgumentNullException>(() => new RegionMapPresenter(_conquest, _catalog, _map.Guimaraes, _selection, _navigation, null));
        }

        [Test]
        public void Constructor_VillageRegionNotOwned_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => new RegionMapPresenter(_conquest, _catalog, _map.Porto, _selection, _navigation, _view));
        }

        [Test]
        public void Constructor_NewCampaign_DrawsEveryRegionWithNameStatusAndPosition()
        {
            _catalog.WithPosition(_map.Porto, new Vector2(-120f, 86f));

            CreatePresenter();

            Assert.That(_view.Markers.Count, Is.EqualTo(11));
            int porto = IndexOf(_map.Porto);
            Assert.That(_view.Markers[porto].Label, Is.EqualTo(TestMap.PortoName));
            Assert.That(_view.Markers[porto].Status, Is.EqualTo(RegionStatus.Attackable));
            Assert.That(_view.Markers[porto].Position, Is.EqualTo(new Vector2(-120f, 86f)));
            Assert.That(_view.Markers[IndexOf(_map.Guimaraes)].Status, Is.EqualTo(RegionStatus.Owned));
            Assert.That(_view.Markers[IndexOf(_map.Beja)].Status, Is.EqualTo(RegionStatus.Locked));
        }

        [Test]
        public void Constructor_MapPicture_DrawsEachRegionOnItsPixel()
        {
            _catalog.WithMapPixel(_map.Porto, new Vector2Int(58, 49)).WithMapPixel(_map.Beja, new Vector2Int(79, 162));

            CreatePresenter();

            Assert.That(_view.Markers[IndexOf(_map.Porto)].MapPixel, Is.EqualTo(new Vector2Int(58, 49)));
            Assert.That(_view.Markers[IndexOf(_map.Beja)].MapPixel, Is.EqualTo(new Vector2Int(79, 162)));
        }

        [Test]
        public void Constructor_NewCampaign_OnlyTheVillageRegionHasTheVillageMarker()
        {
            CreatePresenter();

            Assert.That(_view.Markers[IndexOf(_map.Guimaraes)].Kind, Is.EqualTo(MapMarkerKind.Village));
            Assert.That(_view.Markers.Count(marker => marker.IsVillage), Is.EqualTo(1));
            Assert.That(_view.Markers[IndexOf(_map.Porto)].Kind, Is.EqualTo(MapMarkerKind.Attackable));
            Assert.That(_view.Markers[IndexOf(_map.Beja)].Kind, Is.EqualTo(MapMarkerKind.Locked));
        }

        [Test]
        public void RegionConquered_ConqueredRegionGetsTheOwnedMarkerAndTheVillageKeepsItsOwn()
        {
            CreatePresenter();

            _conquest.Conquer(_map.Porto);

            Assert.That(_view.Markers[IndexOf(_map.Porto)].Kind, Is.EqualTo(MapMarkerKind.Owned));
            Assert.That(_view.Markers[IndexOf(_map.Guimaraes)].Kind, Is.EqualTo(MapMarkerKind.Village));
        }

        [Test]
        public void RegionConquered_RedrawsWithTheNewStatuses()
        {
            CreatePresenter();

            _conquest.Conquer(_map.Porto);

            Assert.That(_view.ShowCount, Is.EqualTo(2));
            Assert.That(_view.Markers[IndexOf(_map.Porto)].Status, Is.EqualTo(RegionStatus.Owned));
            Assert.That(_view.Markers[IndexOf(_map.Coimbra)].Status, Is.EqualTo(RegionStatus.Attackable));
        }

        [Test]
        public void Click_VillageRegion_OpensTheVillageWithoutSelecting()
        {
            CreatePresenter();

            _view.Click(IndexOf(_map.Guimaraes));

            Assert.That(_navigation.Current, Is.EqualTo(MainScreen.Village));
            Assert.That(_selection.HasSelection, Is.False);
        }

        [Test]
        public void Click_AttackableRegion_SelectsIt()
        {
            CreatePresenter();

            _view.Click(IndexOf(_map.Porto));

            Assert.That(_selection.SelectedRegion, Is.SameAs(_map.Porto));
            Assert.That(_navigation.Current, Is.EqualTo(MainScreen.Map));
        }

        [Test]
        public void Click_LockedRegion_SelectsItToo()
        {
            CreatePresenter();

            _view.Click(IndexOf(_map.Beja));

            Assert.That(_selection.SelectedRegion, Is.SameAs(_map.Beja));
        }

        [Test]
        public void Dispose_StopsListening()
        {
            CreatePresenter();
            _presenter.Dispose();

            _conquest.Conquer(_map.Porto);
            _view.Click(IndexOf(_map.Porto));

            Assert.That(_view.ShowCount, Is.EqualTo(1));
            Assert.That(_selection.HasSelection, Is.False);
        }

        private void CreatePresenter()
        {
            _presenter = new RegionMapPresenter(_conquest, _catalog, _map.Guimaraes, _selection, _navigation, _view);
        }

        private int IndexOf(IRegionDefinition region)
        {
            for (int i = 0; i < _conquest.Regions.Count; i++)
            {
                if (_conquest.Regions[i] == region)
                {
                    return i;
                }
            }

            throw new ArgumentException($"Region '{region}' is not on the test map.");
        }
    }
}
