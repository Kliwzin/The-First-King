using System;
using NUnit.Framework;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Village;
using TheFirstKing.Tests.EditMode.Units;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    public sealed class TrainingPanelPresenterTests
    {
        // Menu order in the unit catalog below.
        private const int SwordsmanOption = 0;
        private const int ArcherOption = 1;

        private TestVillage _village;
        private VillageSelection _selection;
        private TrainingQueue _queue;
        private Reserve _reserve;
        private TrainingService _trainingService;
        private FakeUnitDefinition _swordsman;
        private FakeUnitDefinition _archer;
        private FakeUnitCatalog _catalog;
        private FakeTrainingPanelView _view;
        private FakeOptionListView _options;
        private Building _barracks;
        private Building _farm;

        [SetUp]
        public void SetUp()
        {
            CreateVillage(new TestVillage());
        }

        [Test]
        public void Constructor_NullArgument_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new TrainingPanelPresenter(null, _trainingService, _village.Wallet, _queue, _reserve, _catalog, _view, _options));
            Assert.Throws<ArgumentNullException>(() => new TrainingPanelPresenter(_selection, null, _village.Wallet, _queue, _reserve, _catalog, _view, _options));
            Assert.Throws<ArgumentNullException>(() => new TrainingPanelPresenter(_selection, _trainingService, null, _queue, _reserve, _catalog, _view, _options));
            Assert.Throws<ArgumentNullException>(() => new TrainingPanelPresenter(_selection, _trainingService, _village.Wallet, null, _reserve, _catalog, _view, _options));
            Assert.Throws<ArgumentNullException>(() => new TrainingPanelPresenter(_selection, _trainingService, _village.Wallet, _queue, null, _catalog, _view, _options));
            Assert.Throws<ArgumentNullException>(() => new TrainingPanelPresenter(_selection, _trainingService, _village.Wallet, _queue, _reserve, null, _view, _options));
            Assert.Throws<ArgumentNullException>(() => new TrainingPanelPresenter(_selection, _trainingService, _village.Wallet, _queue, _reserve, _catalog, null, _options));
            Assert.Throws<ArgumentNullException>(() => new TrainingPanelPresenter(_selection, _trainingService, _village.Wallet, _queue, _reserve, _catalog, _view, null));
        }

        [Test]
        public void Constructor_CreatesOneOptionPerUnlockedUnit()
        {
            CreatePresenter();

            Assert.That(_options.OptionCount, Is.EqualTo(2));
        }

        [Test]
        public void NothingSelected_HidesPanel()
        {
            CreatePresenter();

            Assert.That(_view.IsVisible, Is.False);
        }

        [Test]
        public void BuildingThatDoesNotTrainSelected_HidesPanel()
        {
            CreatePresenter();

            _selection.Select(_farm);

            Assert.That(_view.IsVisible, Is.False);
        }

        [Test]
        public void BarracksSelected_ShowsUnitsWithTheirPrice()
        {
            CreatePresenter();

            _selection.Select(_barracks);

            Assert.That(_view.IsVisible, Is.True);
            Assert.That(_options.LabelOf(SwordsmanOption), Is.EqualTo(UiText.TrainOption("Espadachim", _swordsman.TrainingCost)));
            Assert.That(_options.IsInteractable(SwordsmanOption), Is.True);
        }

        [Test]
        public void UnitNotAffordable_DisablesItsOption()
        {
            CreateVillage(new TestVillage(gold: 11));
            CreatePresenter();

            _selection.Select(_barracks);

            Assert.That(_options.IsInteractable(SwordsmanOption), Is.True);
            Assert.That(_options.IsInteractable(ArcherOption), Is.False);
        }

        [Test]
        public void ClickOption_ChargesQueuesAndShowsTheQueue()
        {
            CreatePresenter();
            _selection.Select(_barracks);

            _options.Click(SwordsmanOption);

            Assert.That(_queue.Pending.Count, Is.EqualTo(1));
            Assert.That(_village.Wallet.Get(ResourceType.Food), Is.EqualTo(100));
            Assert.That(_village.Wallet.Get(ResourceType.Gold), Is.EqualTo(70));
            Assert.That(_view.QueueText, Is.EqualTo(UiText.TrainingQueue(new[] { UiText.UnitCount("Espadachim", 1) })));
        }

        [Test]
        public void Queue_GroupsTroopsByKindInTheOrderTheyFinish()
        {
            CreatePresenter();
            _selection.Select(_barracks);

            _options.Click(SwordsmanOption);
            _options.Click(ArcherOption);
            _options.Click(SwordsmanOption);

            string expected = UiText.TrainingQueue(new[] { UiText.UnitCount("Espadachim", 2), UiText.UnitCount("Arqueiro", 1) });
            Assert.That(_view.QueueText, Is.EqualTo(expected));
        }

        [Test]
        public void EmptyQueueAndReserve_ShowEmptyTexts()
        {
            CreatePresenter();

            _selection.Select(_barracks);

            Assert.That(_view.QueueText, Is.EqualTo(UiText.EmptyTrainingQueue));
            Assert.That(_view.ReserveText, Is.EqualTo(UiText.EmptyReserve));
        }

        [Test]
        public void ReserveChanged_ShowsTheNewCounts()
        {
            CreatePresenter();
            _selection.Select(_barracks);

            _reserve.Add(_swordsman, 4);
            _reserve.Add(_archer, 2);

            string expected = UiText.Reserve(new[] { UiText.UnitCount("Espadachim", 4), UiText.UnitCount("Arqueiro", 2) });
            Assert.That(_view.ReserveText, Is.EqualTo(expected));
        }

        [Test]
        public void TrainingPhase_MovesTroopsFromQueueToReserveText()
        {
            CreatePresenter();
            _selection.Select(_barracks);
            _options.Click(SwordsmanOption);

            new TrainingPhase(_village.Registry, _queue, _reserve).OnDayAdvanced(2);

            Assert.That(_view.QueueText, Is.EqualTo(UiText.EmptyTrainingQueue));
            Assert.That(_view.ReserveText, Is.EqualTo(UiText.Reserve(new[] { UiText.UnitCount("Espadachim", 1) })));
        }

        [Test]
        public void ClickOptionOutOfRange_ThrowsArgumentOutOfRange()
        {
            CreatePresenter();

            Assert.Throws<ArgumentOutOfRangeException>(() => _options.Click(2));
        }

        [Test]
        public void Dispose_StopsListening()
        {
            TrainingPanelPresenter presenter = CreatePresenter();

            presenter.Dispose();
            _options.Click(SwordsmanOption);
            _selection.Select(_barracks);

            Assert.That(_queue.Pending.Count, Is.EqualTo(0));
            Assert.That(_view.IsVisible, Is.False);
        }

        [Test]
        public void TroopUnlockedWhileClosed_NextBarracksSelection_AddsItsOptionAtTheEnd()
        {
            CreatePresenter();
            var knight = new FakeUnitDefinition(new ResourceCost(new ResourceAmount(ResourceType.Food, 40), new ResourceAmount(ResourceType.Gold, 40)));

            _catalog.Add(knight, "Cavaleiro");
            _selection.Select(_barracks);

            Assert.That(_options.OptionCount, Is.EqualTo(3));
            Assert.That(_options.LabelOf(0), Is.EqualTo(UiText.TrainOption("Espadachim", _swordsman.TrainingCost)));
            Assert.That(_options.LabelOf(2), Is.EqualTo(UiText.TrainOption("Cavaleiro", knight.TrainingCost)));
        }

        [Test]
        public void TroopUnlocked_ClickOnItsOption_TrainsIt()
        {
            CreatePresenter();
            var knight = new FakeUnitDefinition(new ResourceCost(new ResourceAmount(ResourceType.Food, 1)));
            _catalog.Add(knight, "Cavaleiro");
            _selection.Select(_barracks);

            _options.Click(2);

            Assert.That(_queue.Pending, Is.EqualTo(new[] { knight }));
        }

        [Test]
        public void SameTroops_Refresh_DoesNotRecreateTheOptions()
        {
            CreatePresenter();

            _selection.Select(_barracks);
            _selection.Clear();
            _selection.Select(_barracks);

            Assert.That(_options.SetOptionCountCallCount, Is.EqualTo(1));
        }

        private void CreateVillage(TestVillage village)
        {
            _village = village;
            _selection = new VillageSelection();
            _queue = new TrainingQueue();
            _reserve = new Reserve();
            _trainingService = new TrainingService(_village.Wallet, _queue);

            // Doc 03: Espadachim 20 food + 10 gold; Arqueiro 15 food + 12 gold.
            _swordsman = new FakeUnitDefinition(new ResourceCost(new ResourceAmount(ResourceType.Food, 20), new ResourceAmount(ResourceType.Gold, 10)));
            _archer = new FakeUnitDefinition(new ResourceCost(new ResourceAmount(ResourceType.Food, 15), new ResourceAmount(ResourceType.Gold, 12)));
            _catalog = new FakeUnitCatalog().Add(_swordsman, "Espadachim").Add(_archer, "Arqueiro");

            _view = new FakeTrainingPanelView();
            _options = new FakeOptionListView();
            _barracks = _village.ConstructionService.PlaceReady(_village.Barracks, new GridPosition(5, 3));
            _farm = _village.ConstructionService.PlaceReady(_village.Farm, new GridPosition(1, 1));
        }

        private TrainingPanelPresenter CreatePresenter()
        {
            return new TrainingPanelPresenter(_selection, _trainingService, _village.Wallet, _queue, _reserve, _catalog, _view, _options);
        }
    }
}
