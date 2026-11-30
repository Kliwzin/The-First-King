using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class VillageBoardPresenterTests
    {
        private TestVillage _village;
        private FakeVillageBoardView _view;

        [SetUp]
        public void SetUp()
        {
            _village = new TestVillage();
            _view = new FakeVillageBoardView();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new VillageBoardPresenter(null, _village.Registry, _village.Catalog, _view));
            Assert.Throws<ArgumentNullException>(() => new VillageBoardPresenter(_village.Grid, null, _village.Catalog, _view));
            Assert.Throws<ArgumentNullException>(() => new VillageBoardPresenter(_village.Grid, _village.Registry, null, _view));
            Assert.Throws<ArgumentNullException>(() => new VillageBoardPresenter(_village.Grid, _village.Registry, _village.Catalog, null));
        }

        [Test]
        public void Constructor_ShowsGridWithTheVillageSize()
        {
            CreatePresenter();

            Assert.That(_view.GridWidth, Is.EqualTo(14));
            Assert.That(_view.GridHeight, Is.EqualTo(8));
        }

        [Test]
        public void Constructor_StartingBuildings_DrawsThemReady()
        {
            _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));

            CreatePresenter();

            Assert.That(_view.Markers.Count, Is.EqualTo(2));
            BuildingMarker farm = _view.Markers[1];
            Assert.That(farm.Origin, Is.EqualTo(new GridPosition(1, 1)));
            Assert.That(farm.Footprint, Is.EqualTo(new Footprint(2, 2)));
            Assert.That(farm.Label, Is.EqualTo(UiText.BuildingMarker("Fazenda", 1, BuildingStatus.Ready)));
            Assert.That(farm.Color, Is.EqualTo(TestVillage.FarmColor));
            Assert.That(farm.IsUnderWork, Is.False);
        }

        [Test]
        public void BuildingPlaced_DrawsItUnderConstruction()
        {
            CreatePresenter();

            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(3, 3));

            BuildingMarker marker = _view.Markers[0];
            Assert.That(marker.Origin, Is.EqualTo(new GridPosition(3, 3)));
            Assert.That(marker.IsUnderWork, Is.True);
            Assert.That(marker.Label, Is.EqualTo(UiText.BuildingMarker("Fazenda", 1, BuildingStatus.UnderConstruction)));
        }

        [Test]
        public void WorkCompleted_RedrawsTheSameMarkerReady()
        {
            CreatePresenter();
            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(3, 3));

            _village.Registry.Buildings[0].CompleteWork();

            Assert.That(_view.Markers.Count, Is.EqualTo(1));
            Assert.That(_view.Markers[0].IsUnderWork, Is.False);
            Assert.That(_view.Markers[0].Label, Is.EqualTo(UiText.BuildingMarker("Fazenda", 1, BuildingStatus.Ready)));
        }

        [Test]
        public void UpgradeStarted_RedrawsItUnderWork()
        {
            Building farm = _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            CreatePresenter();

            _village.ConstructionService.TryUpgrade(farm);

            Assert.That(_view.Markers[0].IsUnderWork, Is.True);
            Assert.That(_view.Markers[0].Label, Is.EqualTo(UiText.BuildingMarker("Fazenda", 1, BuildingStatus.Upgrading)));
        }

        [Test]
        public void Dispose_StopsDrawingNewAndChangedBuildings()
        {
            Building farm = _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            VillageBoardPresenter presenter = CreatePresenter();
            int callsBefore = _view.ShowBuildingCallCount;

            presenter.Dispose();
            _village.ConstructionService.TryUpgrade(farm);
            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(5, 5));

            Assert.That(_view.ShowBuildingCallCount, Is.EqualTo(callsBefore));
        }

        private VillageBoardPresenter CreatePresenter()
        {
            return new VillageBoardPresenter(_village.Grid, _village.Registry, _village.Catalog, _view);
        }
    }
}
