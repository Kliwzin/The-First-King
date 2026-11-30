using System;
using NUnit.Framework;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class BuildMenuPresenterTests
    {
        // Menu order in the TestVillage catalog.
        private const int FarmOption = 0;
        private const int BarracksOption = 1;

        private TestVillage _village;
        private VillageSelection _selection;
        private FakeOptionListView _view;

        [SetUp]
        public void SetUp()
        {
            _village = new TestVillage();
            _selection = new VillageSelection();
            _view = new FakeOptionListView();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BuildMenuPresenter(null, _village.ConstructionService, _village.Wallet, _village.Registry, _selection, _view));
            Assert.Throws<ArgumentNullException>(() => new BuildMenuPresenter(_village.Catalog, null, _village.Wallet, _village.Registry, _selection, _view));
            Assert.Throws<ArgumentNullException>(() => new BuildMenuPresenter(_village.Catalog, _village.ConstructionService, null, _village.Registry, _selection, _view));
            Assert.Throws<ArgumentNullException>(() => new BuildMenuPresenter(_village.Catalog, _village.ConstructionService, _village.Wallet, null, _selection, _view));
            Assert.Throws<ArgumentNullException>(() => new BuildMenuPresenter(_village.Catalog, _village.ConstructionService, _village.Wallet, _village.Registry, null, _view));
            Assert.Throws<ArgumentNullException>(() => new BuildMenuPresenter(_village.Catalog, _village.ConstructionService, _village.Wallet, _village.Registry, _selection, null));
        }

        [Test]
        public void Constructor_CreatesOneOptionPerCatalogBuilding()
        {
            CreatePresenter();

            Assert.That(_view.OptionCount, Is.EqualTo(2));
        }

        [Test]
        public void Constructor_AffordableBuilding_ShowsNameAndBaseCostEnabled()
        {
            CreatePresenter();

            Assert.That(_view.LabelOf(FarmOption), Is.EqualTo(UiText.BuildOption("Fazenda", Cost(40, 10))));
            Assert.That(_view.IsInteractable(FarmOption), Is.True);
        }

        [Test]
        public void Constructor_NotAffordable_DisablesTheOption()
        {
            _village = new TestVillage(wood: 30);

            CreatePresenter();

            Assert.That(_view.IsInteractable(FarmOption), Is.False);
        }

        [Test]
        public void UniqueBuildingAlreadyBuilt_ShowsItAsBuiltAndDisabled()
        {
            _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));

            CreatePresenter();

            Assert.That(_view.LabelOf(BarracksOption), Is.EqualTo(UiText.BuildOptionAlreadyBuilt("Quartel")));
            Assert.That(_view.IsInteractable(BarracksOption), Is.False);
        }

        [Test]
        public void BuildingAdded_ShowsThePriceOfTheNextCopy()
        {
            CreatePresenter();

            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));

            // Second copy: +25% → 50 wood, 12.5 stone rounded up to 13.
            Assert.That(_view.LabelOf(FarmOption), Is.EqualTo(UiText.BuildOption("Fazenda", Cost(50, 13))));
        }

        [Test]
        public void ResourcesGained_EnablesAnOptionThatBecameAffordable()
        {
            _village = new TestVillage(wood: 30);
            CreatePresenter();

            _village.Wallet.Add(ResourceType.Wood, 10);

            Assert.That(_view.IsInteractable(FarmOption), Is.True);
        }

        [Test]
        public void ClickAvailableOption_StartsPlacingThatBuilding()
        {
            CreatePresenter();

            _view.Click(FarmOption);

            Assert.That(_selection.PlacingDefinition, Is.SameAs(_village.Farm));
        }

        [Test]
        public void ClickUnavailableOption_DoesNotStartPlacing()
        {
            _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));
            CreatePresenter();

            _view.Click(BarracksOption);

            Assert.That(_selection.IsPlacing, Is.False);
        }

        [Test]
        public void ClickOptionOutOfRange_ThrowsArgumentOutOfRange()
        {
            CreatePresenter();

            Assert.Throws<ArgumentOutOfRangeException>(() => _view.Click(2));
        }

        [Test]
        public void Dispose_StopsListening()
        {
            BuildMenuPresenter presenter = CreatePresenter();
            int callsBefore = _view.SetOptionCallCount;

            presenter.Dispose();
            _view.Click(FarmOption);
            _village.Wallet.Add(ResourceType.Wood, 10);
            _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));

            Assert.That(_selection.IsPlacing, Is.False);
            Assert.That(_view.SetOptionCallCount, Is.EqualTo(callsBefore));
        }

        private static ResourceCost Cost(int wood, int stone)
        {
            return new ResourceCost(new ResourceAmount(ResourceType.Wood, wood), new ResourceAmount(ResourceType.Stone, stone));
        }

        private BuildMenuPresenter CreatePresenter()
        {
            return new BuildMenuPresenter(_village.Catalog, _village.ConstructionService, _village.Wallet, _village.Registry, _selection, _view);
        }
    }
}
