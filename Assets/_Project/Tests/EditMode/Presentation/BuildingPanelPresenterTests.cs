using System;
using NUnit.Framework;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class BuildingPanelPresenterTests
    {
        private TestVillage _village;
        private VillageSelection _selection;
        private FakeBuildingPanelView _view;

        [SetUp]
        public void SetUp()
        {
            _village = new TestVillage();
            _selection = new VillageSelection();
            _view = new FakeBuildingPanelView();
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new BuildingPanelPresenter(null, _village.ConstructionService, _village.Wallet, _village.Catalog, _view));
            Assert.Throws<ArgumentNullException>(() => new BuildingPanelPresenter(_selection, null, _village.Wallet, _village.Catalog, _view));
            Assert.Throws<ArgumentNullException>(() => new BuildingPanelPresenter(_selection, _village.ConstructionService, null, _village.Catalog, _view));
            Assert.Throws<ArgumentNullException>(() => new BuildingPanelPresenter(_selection, _village.ConstructionService, _village.Wallet, null, _view));
            Assert.Throws<ArgumentNullException>(() => new BuildingPanelPresenter(_selection, _village.ConstructionService, _village.Wallet, _village.Catalog, null));
        }

        [Test]
        public void Constructor_NothingSelected_HidesPanel()
        {
            CreatePresenter();

            Assert.That(_view.IsVisible, Is.False);
        }

        [Test]
        public void SelectReadyFarm_ShowsTitleProductionAndUpgradePrice()
        {
            Building farm = PlaceReadyFarm();
            CreatePresenter();

            _selection.Select(farm);

            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_view.Title, Is.EqualTo(UiText.BuildingTitle("Fazenda", 1)));
            Assert.That(_view.Details, Is.EqualTo(UiText.DailyProduction(new[] { new ResourceAmount(ResourceType.Food, 25) })));
            Assert.That(_view.UpgradeLabel, Is.EqualTo(UiText.Upgrade(Cost(80, 20))));
            Assert.That(_view.IsUpgradeInteractable, Is.True);
        }

        [Test]
        public void SelectBarracks_ShowsDailyTrainingCapacity()
        {
            Building barracks = _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));
            CreatePresenter();

            _selection.Select(barracks);

            Assert.That(_view.Details, Is.EqualTo(UiText.DailyTraining(3)));
        }

        [Test]
        public void UpgradeNotAffordable_DisablesTheButton()
        {
            _village = new TestVillage(wood: 79);
            Building farm = PlaceReadyFarm();
            CreatePresenter();

            _selection.Select(farm);

            Assert.That(_view.IsUpgradeInteractable, Is.False);
        }

        [Test]
        public void SelectBuildingUnderConstruction_ShowsWorkAndDisablesUpgrade()
        {
            _village.ConstructionService.TryPlace(_village.Farm, new GridPosition(1, 1));
            CreatePresenter();

            _selection.Select(_village.Registry.Buildings[0]);

            Assert.That(_view.Details, Is.EqualTo(UiText.ConstructionWork));
            Assert.That(_view.UpgradeLabel, Is.EqualTo(UiText.UpgradeBlockedByWork));
            Assert.That(_view.IsUpgradeInteractable, Is.False);
        }

        [Test]
        public void ClickUpgrade_StartsUpgradeChargesAndShowsTheWork()
        {
            Building farm = PlaceReadyFarm();
            CreatePresenter();
            _selection.Select(farm);

            _view.ClickUpgrade();

            Assert.That(farm.Status, Is.EqualTo(BuildingStatus.Upgrading));
            Assert.That(_village.Wallet.Get(ResourceType.Wood), Is.EqualTo(70));
            Assert.That(_village.Wallet.Get(ResourceType.Stone), Is.EqualTo(80));
            Assert.That(_view.Details, Is.EqualTo(UiText.UpgradeWork(2)));
            Assert.That(_view.IsUpgradeInteractable, Is.False);
        }

        [Test]
        public void ClickUpgrade_NotAffordable_ChangesNothing()
        {
            _village = new TestVillage(wood: 79);
            Building farm = PlaceReadyFarm();
            CreatePresenter();
            _selection.Select(farm);

            _view.ClickUpgrade();

            Assert.That(farm.Status, Is.EqualTo(BuildingStatus.Ready));
            Assert.That(_village.Wallet.Get(ResourceType.Wood), Is.EqualTo(79));
        }

        [Test]
        public void UpgradeCompleted_ShowsTheNewLevelAndProduction()
        {
            Building farm = PlaceReadyFarm();
            CreatePresenter();
            _selection.Select(farm);
            _view.ClickUpgrade();

            farm.CompleteWork();

            Assert.That(_view.Title, Is.EqualTo(UiText.BuildingTitle("Fazenda", 2)));
            Assert.That(_view.Details, Is.EqualTo(UiText.DailyProduction(new[] { new ResourceAmount(ResourceType.Food, 40) })));
        }

        [Test]
        public void MaxLevel_ShowsMaxLevelAndDisablesTheButton()
        {
            _village = new TestVillage(wood: 500, stone: 500);
            Building farm = PlaceReadyFarm();
            CreatePresenter();
            _selection.Select(farm);

            _view.ClickUpgrade();
            farm.CompleteWork();
            _view.ClickUpgrade();
            farm.CompleteWork();

            Assert.That(farm.Level, Is.EqualTo(3));
            Assert.That(_view.UpgradeLabel, Is.EqualTo(UiText.MaxLevelReached));
            Assert.That(_view.IsUpgradeInteractable, Is.False);
        }

        [Test]
        public void ResourcesGained_EnablesTheUpgrade()
        {
            _village = new TestVillage(wood: 79);
            Building farm = PlaceReadyFarm();
            CreatePresenter();
            _selection.Select(farm);

            _village.Wallet.Add(ResourceType.Wood, 1);

            Assert.That(_view.IsUpgradeInteractable, Is.True);
        }

        [Test]
        public void ClickClose_ClearsSelectionAndHidesPanel()
        {
            Building farm = PlaceReadyFarm();
            CreatePresenter();
            _selection.Select(farm);

            _view.ClickClose();

            Assert.That(_selection.SelectedBuilding, Is.Null);
            Assert.That(_view.IsVisible, Is.False);
        }

        [Test]
        public void SelectAnotherBuilding_StopsFollowingThePreviousOne()
        {
            Building farm = PlaceReadyFarm();
            Building barracks = _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));
            CreatePresenter();
            _selection.Select(farm);
            _selection.Select(barracks);

            farm.StartUpgrade();

            Assert.That(_view.Details, Is.EqualTo(UiText.DailyTraining(3)));
        }

        [Test]
        public void Dispose_StopsListening()
        {
            Building farm = PlaceReadyFarm();
            BuildingPanelPresenter presenter = CreatePresenter();
            _selection.Select(farm);

            presenter.Dispose();
            _view.ClickUpgrade();
            _view.ClickClose();
            farm.StartUpgrade();

            Assert.That(_village.Wallet.Get(ResourceType.Wood), Is.EqualTo(150));
            Assert.That(_selection.SelectedBuilding, Is.SameAs(farm));
            Assert.That(_view.Details, Is.EqualTo(UiText.DailyProduction(new[] { new ResourceAmount(ResourceType.Food, 25) })));
        }

        private Building PlaceReadyFarm()
        {
            return _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
        }

        private static ResourceCost Cost(int wood, int stone)
        {
            return new ResourceCost(new ResourceAmount(ResourceType.Wood, wood), new ResourceAmount(ResourceType.Stone, stone));
        }

        private BuildingPanelPresenter CreatePresenter()
        {
            return new BuildingPanelPresenter(_selection, _village.ConstructionService, _village.Wallet, _village.Catalog, _view);
        }
    }
}
