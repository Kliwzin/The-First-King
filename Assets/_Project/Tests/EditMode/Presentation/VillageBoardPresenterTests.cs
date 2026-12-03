using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Village;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class VillageBoardPresenterTests
    {
        private TestVillage _village;
        private FakeVillageBoardView _view;
        private TestSprites _sprites;
        private ProductionPhase _production;

        [SetUp]
        public void SetUp()
        {
            _village = new TestVillage();
            _view = new FakeVillageBoardView();
            _sprites = new TestSprites();
            _production = new ProductionPhase(_village.Registry, _village.Wallet);
        }

        [TearDown]
        public void TearDown()
        {
            _sprites.DestroyAll();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new VillageBoardPresenter(null, _village.Registry, _village.Catalog, _production, _view));
            Assert.Throws<ArgumentNullException>(() => new VillageBoardPresenter(_village.Grid, null, _village.Catalog, _production, _view));
            Assert.Throws<ArgumentNullException>(() => new VillageBoardPresenter(_village.Grid, _village.Registry, null, _production, _view));
            Assert.Throws<ArgumentNullException>(() => new VillageBoardPresenter(_village.Grid, _village.Registry, _village.Catalog, null, _view));
            Assert.Throws<ArgumentNullException>(() => new VillageBoardPresenter(_village.Grid, _village.Registry, _village.Catalog, _production, null));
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
            Assert.That(farm.IsFaded, Is.False);
        }

        [Test]
        public void BuildingPlaced_DrawsItUnderConstruction()
        {
            CreatePresenter();

            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(3, 3));

            BuildingMarker marker = _view.Markers[0];
            Assert.That(marker.Origin, Is.EqualTo(new GridPosition(3, 3)));
            Assert.That(marker.IsFaded, Is.True);
            Assert.That(marker.Label, Is.EqualTo(UiText.BuildingMarker("Fazenda", 1, BuildingStatus.UnderConstruction)));
        }

        [Test]
        public void WorkCompleted_RedrawsTheSameMarkerReady()
        {
            CreatePresenter();
            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(3, 3));

            _village.Registry.Buildings[0].CompleteWork();

            Assert.That(_view.Markers.Count, Is.EqualTo(1));
            Assert.That(_view.Markers[0].IsFaded, Is.False);
            Assert.That(_view.Markers[0].Label, Is.EqualTo(UiText.BuildingMarker("Fazenda", 1, BuildingStatus.Ready)));
        }

        [Test]
        public void UpgradeStarted_RedrawsItUnderWork()
        {
            Building farm = _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            CreatePresenter();

            _village.ConstructionService.TryUpgrade(farm);

            Assert.That(_view.Markers[0].IsFaded, Is.True);
            Assert.That(_view.Markers[0].Label, Is.EqualTo(UiText.BuildingMarker("Fazenda", 1, BuildingStatus.Upgrading)));
        }

        [Test]
        public void Constructor_BuildingWithoutArt_HasNoSpriteAndTheFullLabel()
        {
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));

            CreatePresenter();

            Assert.That(_view.Markers[0].HasSprite, Is.False);
            Assert.That(_view.Markers[0].Label, Is.EqualTo(UiText.BuildingMarker("Fazenda", 1, BuildingStatus.Ready)));
        }

        [Test]
        public void Constructor_BuildingWithArt_DrawsItsLevelSpriteWithTheLevelTag()
        {
            Sprite farmSprite = GiveFarmArt(withUnderConstructionSprite: true);
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));

            CreatePresenter();

            BuildingMarker marker = _view.Markers[0];
            Assert.That(marker.Sprite, Is.SameAs(farmSprite));
            Assert.That(marker.Label, Is.EqualTo(UiText.BuildingLevelTag(1, BuildingStatus.Ready)));
            Assert.That(marker.IsFaded, Is.False);
        }

        [Test]
        public void BuildingPlaced_WithConstructionArt_DrawsTheConstructionSprite()
        {
            GiveFarmArt(withUnderConstructionSprite: true);
            CreatePresenter();

            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(3, 3));

            BuildingMarker marker = _view.Markers[0];
            Assert.That(marker.Sprite.name, Is.EqualTo("obra"));
            Assert.That(marker.Label, Is.EqualTo(UiText.BuildingLevelTag(1, BuildingStatus.UnderConstruction)));
        }

        [Test]
        public void BuildingPlaced_WithConstructionArt_DrawsTheConstructionSpriteNotFaded()
        {
            // Decision of Arte oficial, bloco 1: the "under construction" picture already says it is not ready.
            GiveFarmArt(withUnderConstructionSprite: true);
            CreatePresenter();

            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(3, 3));

            Assert.That(_view.Markers[0].IsFaded, Is.False);
        }

        [Test]
        public void BuildingPlaced_WithoutConstructionArt_DrawsThePlaceholderFaded()
        {
            GiveFarmArt(withUnderConstructionSprite: false);
            CreatePresenter();

            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(3, 3));

            Assert.That(_view.Markers[0].IsFaded, Is.True);
        }

        [Test]
        public void BuildingPlaced_WithoutConstructionArt_KeepsThePlaceholderAndItsLabel()
        {
            GiveFarmArt(withUnderConstructionSprite: false);
            CreatePresenter();

            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(3, 3));

            Assert.That(_view.Markers[0].HasSprite, Is.False);
            Assert.That(_view.Markers[0].Label, Is.EqualTo(UiText.BuildingMarker("Fazenda", 1, BuildingStatus.UnderConstruction)));
        }

        [Test]
        public void UpgradeStarted_WithArt_KeepsTheCurrentLevelSpriteUnderWork()
        {
            Sprite farmSprite = GiveFarmArt(withUnderConstructionSprite: true);
            Building farm = _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            CreatePresenter();

            _village.ConstructionService.TryUpgrade(farm);

            Assert.That(_view.Markers[0].Sprite, Is.SameAs(farmSprite));
            Assert.That(_view.Markers[0].IsFaded, Is.True);
            Assert.That(_view.Markers[0].Label, Is.EqualTo(UiText.BuildingLevelTag(1, BuildingStatus.Upgrading)));
        }

        [Test]
        public void UpgradeCompleted_LevelWithoutItsOwnSprite_KeepsTheLevelOneSpriteWithTheNewLevel()
        {
            // Decision of Arte, bloco 1: only level 1 has art for now; level 2 shows it with "Nv 2" under it.
            Sprite farmSprite = GiveFarmArt(withUnderConstructionSprite: true);
            Building farm = _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            CreatePresenter();
            _village.ConstructionService.TryUpgrade(farm);

            farm.CompleteWork();

            Assert.That(_view.Markers[0].Sprite, Is.SameAs(farmSprite));
            Assert.That(_view.Markers[0].Label, Is.EqualTo(UiText.BuildingLevelTag(2, BuildingStatus.Ready)));
            Assert.That(_view.Markers[0].IsFaded, Is.False);
        }

        [Test]
        public void Constructor_LevelWithAStandingLoop_PassesEveryFrameInOrder()
        {
            Sprite first = _sprites.Create("fazenda");
            Sprite second = _sprites.Create("fazenda_2");
            _village.Catalog.WithArt(_village.Farm, new BuildingArt(new[] { new[] { first, second } }, null));
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));

            CreatePresenter();

            Assert.That(_view.Markers[0].Frames, Is.EqualTo(new[] { first, second }));
            Assert.That(_view.Markers[0].Sprite, Is.SameAs(first));
            Assert.That(_view.Markers[0].Label, Is.EqualTo(UiText.BuildingLevelTag(1, BuildingStatus.Ready)));
        }

        [Test]
        public void BuildingPlaced_LevelWithAStandingLoop_UnderConstructionShowsOnlyTheConstructionPicture()
        {
            Sprite construction = _sprites.Create("obra");
            _village.Catalog.WithArt(_village.Farm, new BuildingArt(new[] { new[] { _sprites.Create("a"), _sprites.Create("b") } }, construction));
            CreatePresenter();

            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(3, 3));

            Assert.That(_view.Markers[0].Frames, Is.EqualTo(new[] { construction }));
        }

        [Test]
        public void DayPassed_ProducingBuildingWithCollectArt_PlaysItsCollectionOnItsMarker()
        {
            Sprite[] collect = GiveFarmCollectArt(withLevelArt: true);
            _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            CreatePresenter();

            _production.OnDayAdvanced(2);

            Assert.That(_view.Collects.Count, Is.EqualTo(1));
            Assert.That(_view.Collects[0].Id, Is.EqualTo(1));
            Assert.That(_view.Collects[0].Frames, Is.EqualTo(collect));
        }

        [Test]
        public void DayPassed_TwoProducingBuildings_PlaysEachOnItsOwnMarker()
        {
            GiveFarmCollectArt(withLevelArt: true);
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(4, 1));
            CreatePresenter();

            _production.OnDayAdvanced(2);

            Assert.That(_view.Collects.Count, Is.EqualTo(2));
            Assert.That(_view.Collects[0].Id, Is.EqualTo(0));
            Assert.That(_view.Collects[1].Id, Is.EqualTo(1));
        }

        [Test]
        public void DayPassed_BuildingWithoutCollectArt_PlaysNothing()
        {
            GiveFarmArt(withUnderConstructionSprite: false);
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            CreatePresenter();

            _production.OnDayAdvanced(2);

            Assert.That(_view.Collects, Is.Empty);
        }

        [Test]
        public void DayPassed_BuildingDrawnAsPlaceholder_PlaysNothing()
        {
            // A coloured square does not turn into a picture for a moment.
            GiveFarmCollectArt(withLevelArt: false);
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            CreatePresenter();

            _production.OnDayAdvanced(2);

            Assert.That(_view.Collects, Is.Empty);
        }

        [Test]
        public void DayPassed_BuildingThatProducesNothing_PlaysNothing()
        {
            _village.Catalog.WithArt(_village.Barracks, new BuildingArt(
                new[] { new[] { _sprites.Create("quartel") } }, null, new[] { _sprites.Create("a"), _sprites.Create("b") }));
            _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));
            CreatePresenter();

            _production.OnDayAdvanced(2);

            Assert.That(_view.Collects, Is.Empty);
        }

        [Test]
        public void DayPassed_BuildingOfAnotherVillage_PlaysNothing()
        {
            // The production reports the buildings of its own registry, which this board does not show.
            GiveFarmCollectArt(withLevelArt: true);
            var otherRegistry = new BuildingRegistry();
            otherRegistry.Add(Building.CreateReady(_village.Farm, new GridPosition(1, 1)));
            var otherProduction = new ProductionPhase(otherRegistry, new ResourceWallet());
            _ = new VillageBoardPresenter(_village.Grid, _village.Registry, _village.Catalog, otherProduction, _view);

            otherProduction.OnDayAdvanced(2);

            Assert.That(_view.Collects, Is.Empty);
        }

        [Test]
        public void Dispose_StopsPlayingCollections()
        {
            GiveFarmCollectArt(withLevelArt: true);
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
            VillageBoardPresenter presenter = CreatePresenter();

            presenter.Dispose();
            _production.OnDayAdvanced(2);

            Assert.That(_view.Collects, Is.Empty);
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

        // The farm gets a level-1 sprite only (levels 2 and 3 empty) and, if asked, a construction sprite.
        private Sprite GiveFarmArt(bool withUnderConstructionSprite)
        {
            Sprite levelOne = _sprites.Create("fazenda");
            Sprite construction = withUnderConstructionSprite ? _sprites.Create("obra") : null;
            _village.Catalog.WithArt(_village.Farm, new BuildingArt(new[] { new[] { levelOne }, null, null }, construction));
            return levelOne;
        }

        // The farm gets a collection of three frames and, if asked, a level-1 picture. Returns the collection.
        private Sprite[] GiveFarmCollectArt(bool withLevelArt)
        {
            Sprite[] collect = { _sprites.Create("cheio"), _sprites.Create("coletando"), _sprites.Create("vazio") };
            Sprite[][] levels = withLevelArt ? new[] { new[] { _sprites.Create("fazenda") } } : new Sprite[0][];
            _village.Catalog.WithArt(_village.Farm, new BuildingArt(levels, null, collect));
            return collect;
        }

        private VillageBoardPresenter CreatePresenter()
        {
            return new VillageBoardPresenter(_village.Grid, _village.Registry, _village.Catalog, _production, _view);
        }
    }
}
