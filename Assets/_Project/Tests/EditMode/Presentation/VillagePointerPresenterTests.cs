using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Presentation.Village;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class VillagePointerPresenterTests
    {
        private TestVillage _village;
        private VillageSelection _selection;
        private FakeVillagePointer _pointer;
        private FakePlacementGhostView _ghost;
        private VillagePointerPresenter _presenter;
        private TestSprites _sprites;

        [SetUp]
        public void SetUp()
        {
            _sprites = new TestSprites();
            _village = new TestVillage();
            _selection = new VillageSelection();
            _pointer = new FakeVillagePointer();
            _ghost = new FakePlacementGhostView();
            _presenter = new VillagePointerPresenter(_village.ConstructionService, _village.Registry, _village.Catalog, _selection, _pointer, _ghost);
        }

        [TearDown]
        public void TearDown()
        {
            _sprites.DestroyAll();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new VillagePointerPresenter(null, _village.Registry, _village.Catalog, _selection, _pointer, _ghost));
            Assert.Throws<ArgumentNullException>(() => new VillagePointerPresenter(_village.ConstructionService, null, _village.Catalog, _selection, _pointer, _ghost));
            Assert.Throws<ArgumentNullException>(() => new VillagePointerPresenter(_village.ConstructionService, _village.Registry, null, _selection, _pointer, _ghost));
            Assert.Throws<ArgumentNullException>(() => new VillagePointerPresenter(_village.ConstructionService, _village.Registry, _village.Catalog, null, _pointer, _ghost));
            Assert.Throws<ArgumentNullException>(() => new VillagePointerPresenter(_village.ConstructionService, _village.Registry, _village.Catalog, _selection, null, _ghost));
            Assert.Throws<ArgumentNullException>(() => new VillagePointerPresenter(_village.ConstructionService, _village.Registry, _village.Catalog, _selection, _pointer, null));
        }

        [TestCase(2, 2, 5, 4, 5, 4)]
        [TestCase(3, 3, 5, 4, 4, 3)]
        public void GetOriginUnderPointer_Footprint_CentresTheBuildingOnThePointer(int width, int height, int x, int y, int expectedX, int expectedY)
        {
            GridPosition origin = VillagePointerPresenter.GetOriginUnderPointer(new GridPosition(x, y), new Footprint(width, height));

            Assert.That(origin, Is.EqualTo(new GridPosition(expectedX, expectedY)));
        }

        [Test]
        public void Hover_NotPlacing_KeepsGhostHidden()
        {
            _pointer.Hover(3, 3);

            Assert.That(_ghost.IsVisible, Is.False);
        }

        [Test]
        public void Hover_PlacingOnFreeArea_ShowsValidGhostUnderThePointer()
        {
            _selection.StartPlacing(_village.Farm);

            _pointer.Hover(1, 1);

            Assert.That(_ghost.IsVisible, Is.True);
            Assert.That(_ghost.Origin, Is.EqualTo(new GridPosition(1, 1)));
            Assert.That(_ghost.Footprint, Is.EqualTo(new Footprint(2, 2)));
            Assert.That(_ghost.IsValid, Is.True);
        }

        [Test]
        public void Hover_PlacingOverABuilding_ShowsInvalidGhost()
        {
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            _selection.StartPlacing(_village.Farm);

            _pointer.Hover(2, 2);

            Assert.That(_ghost.IsVisible, Is.True);
            Assert.That(_ghost.IsValid, Is.False);
        }

        [Test]
        public void Hover_PlacingPartlyOutsideTheGrid_ShowsInvalidGhost()
        {
            _selection.StartPlacing(_village.Farm);

            _pointer.Hover(13, 7);

            Assert.That(_ghost.IsValid, Is.False);
        }

        [Test]
        public void PointerExited_WhilePlacing_HidesGhost()
        {
            _selection.StartPlacing(_village.Farm);
            _pointer.Hover(1, 1);

            _pointer.Exit();

            Assert.That(_ghost.IsVisible, Is.False);
        }

        [Test]
        public void StartPlacing_WhilePointerIsOverTheGrid_ShowsGhostRightAway()
        {
            _pointer.Hover(1, 1);

            _selection.StartPlacing(_village.Farm);

            Assert.That(_ghost.IsVisible, Is.True);
        }

        [Test]
        public void Click_PlacingOnValidCell_BuildsChargesAndEndsPlacement()
        {
            _selection.StartPlacing(_village.Farm);
            _pointer.Hover(1, 1);

            _pointer.Click(1, 1);

            Assert.That(_village.Registry.Buildings.Count, Is.EqualTo(1));
            Building farm = _village.Registry.Buildings[0];
            Assert.That(farm.Origin, Is.EqualTo(new GridPosition(1, 1)));
            Assert.That(farm.Status, Is.EqualTo(BuildingStatus.UnderConstruction));
            Assert.That(_village.Wallet.Get(ResourceType.Wood), Is.EqualTo(110));
            Assert.That(_village.Wallet.Get(ResourceType.Stone), Is.EqualTo(90));
            Assert.That(_selection.IsPlacing, Is.False);
            Assert.That(_ghost.IsVisible, Is.False);
        }

        [Test]
        public void Click_PlacingOnInvalidCell_ChangesNothingAndKeepsPlacing()
        {
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            _selection.StartPlacing(_village.Farm);

            _pointer.Click(2, 2);

            Assert.That(_village.Registry.Buildings.Count, Is.EqualTo(1));
            Assert.That(_village.Wallet.Get(ResourceType.Wood), Is.EqualTo(150));
            Assert.That(_selection.IsPlacing, Is.True);
        }

        [Test]
        public void Click_PlacingOnInvalidCell_ReportsTheRejection()
        {
            int rejections = 0;
            _presenter.PlacementRejected += () => rejections++;
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            _selection.StartPlacing(_village.Farm);

            _pointer.Click(2, 2);

            Assert.That(rejections, Is.EqualTo(1));
        }

        [Test]
        public void Click_PlacingOnValidCellOrNotPlacing_ReportsNoRejection()
        {
            int rejections = 0;
            _presenter.PlacementRejected += () => rejections++;
            _selection.StartPlacing(_village.Farm);

            _pointer.Click(1, 1);
            _pointer.Click(9, 6);

            Assert.That(rejections, Is.EqualTo(0));
        }

        [Test]
        public void Click_NotPlacingOnABuilding_SelectsIt()
        {
            Building barracks = _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));

            _pointer.Click(7, 5);

            Assert.That(_selection.SelectedBuilding, Is.SameAs(barracks));
        }

        [Test]
        public void Click_NotPlacingOnAFreeCell_ClearsSelection()
        {
            Building barracks = _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));
            _selection.Select(barracks);

            _pointer.Click(0, 0);

            Assert.That(_selection.SelectedBuilding, Is.Null);
        }

        [Test]
        public void Cancel_WhilePlacing_EndsPlacementAndHidesGhost()
        {
            _selection.StartPlacing(_village.Farm);
            _pointer.Hover(1, 1);

            _pointer.Cancel();

            Assert.That(_selection.IsPlacing, Is.False);
            Assert.That(_ghost.IsVisible, Is.False);
        }

        [Test]
        public void Hover_PlacingBuildingWithoutArt_ShowsGhostWithoutSprite()
        {
            _selection.StartPlacing(_village.Farm);

            _pointer.Hover(1, 1);

            Assert.That(_ghost.Sprite, Is.Null);
        }

        [Test]
        public void Hover_PlacingBuildingWithArt_ShowsGhostWithTheLevelOneSprite()
        {
            Sprite levelOne = _sprites.Create("fazenda");
            _village.Catalog.WithArt(_village.Farm, new BuildingArt(new[] { new[] { levelOne, _sprites.Create("fazenda_2") }, new[] { _sprites.Create("fazenda_nv2") } }, _sprites.Create("obra")));
            _selection.StartPlacing(_village.Farm);

            _pointer.Hover(1, 1);

            Assert.That(_ghost.Sprite, Is.SameAs(levelOne));
            Assert.That(_ghost.IsValid, Is.True);
        }

        [Test]
        public void Dispose_StopsListeningToPointerAndSelection()
        {
            Building barracks = _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));

            _presenter.Dispose();
            _pointer.Click(6, 4);
            _selection.StartPlacing(_village.Farm);
            _pointer.Hover(1, 1);

            Assert.That(_selection.SelectedBuilding, Is.Null);
            Assert.That(_ghost.IsVisible, Is.False);
            Assert.That(barracks.Status, Is.EqualTo(BuildingStatus.Ready));
        }
    }
}
