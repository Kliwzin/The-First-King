using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The barracks panel: a "train" option per unlocked troop, the training queue and the reserve.
    /// It shows up when the selected building trains troops. Like the training phase (T37),
    /// it never asks "is this the barracks?": a building trains when its level gives training capacity.
    /// </summary>
    /// <remarks>
    /// The list of troops can grow during the game (a conquered region unlocks one — T75). It is read again each time
    /// the panel is drawn, so a troop unlocked in a battle shows up the next time a barracks is selected.
    /// </remarks>
    public sealed class TrainingPanelPresenter : IDisposable
    {
        private readonly VillageSelection _selection;
        private readonly TrainingService _trainingService;
        private readonly IReadOnlyResourceWallet _wallet;
        private readonly IReadOnlyTrainingQueue _queue;
        private readonly IReadOnlyReserve _reserve;
        private readonly IUnitCatalog _catalog;
        private readonly ITrainingPanelView _view;
        private readonly IOptionListView _unitOptions;
        private int _optionCount;
        private bool _isDisposed;

        public TrainingPanelPresenter(
            VillageSelection selection,
            TrainingService trainingService,
            IReadOnlyResourceWallet wallet,
            IReadOnlyTrainingQueue queue,
            IReadOnlyReserve reserve,
            IUnitCatalog catalog,
            ITrainingPanelView view,
            IOptionListView unitOptions)
        {
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _trainingService = trainingService ?? throw new ArgumentNullException(nameof(trainingService));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _queue = queue ?? throw new ArgumentNullException(nameof(queue));
            _reserve = reserve ?? throw new ArgumentNullException(nameof(reserve));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _unitOptions = unitOptions ?? throw new ArgumentNullException(nameof(unitOptions));

            _optionCount = _catalog.Units.Count;
            _unitOptions.SetOptionCount(_optionCount);
            _unitOptions.OptionClicked += HandleOptionClicked;
            _selection.Changed += Refresh;
            _wallet.AmountChanged += HandleAmountChanged;
            _queue.Changed += Refresh;
            _reserve.CountChanged += HandleReserveCountChanged;
            Refresh();
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _unitOptions.OptionClicked -= HandleOptionClicked;
            _selection.Changed -= Refresh;
            _wallet.AmountChanged -= HandleAmountChanged;
            _queue.Changed -= Refresh;
            _reserve.CountChanged -= HandleReserveCountChanged;
            _isDisposed = true;
        }

        private bool IsTrainingBuildingSelected
        {
            get
            {
                Building selected = _selection.SelectedBuilding;
                return selected != null && selected.DailyTrainingCapacity > 0;
            }
        }

        private void HandleOptionClicked(int index)
        {
            if (index < 0 || index >= _optionCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "The barracks has no such option.");
            }

            // false = not enough resources: nothing changes. On success the queue and the wallet raise their events.
            _ = _trainingService.TryTrain(_catalog.Units[index]);
        }

        private void HandleAmountChanged(ResourceType type, int newAmount)
        {
            Refresh();
        }

        private void HandleReserveCountChanged(IUnitDefinition unit, int newCount)
        {
            Refresh();
        }

        private void Refresh()
        {
            if (!IsTrainingBuildingSelected)
            {
                _view.SetVisible(false);
                return;
            }

            _view.SetVisible(true);
            IReadOnlyList<IUnitDefinition> units = _catalog.Units;
            if (units.Count != _optionCount)
            {
                _optionCount = units.Count;
                _unitOptions.SetOptionCount(_optionCount);
            }

            for (int i = 0; i < units.Count; i++)
            {
                ResourceCost cost = units[i].TrainingCost;
                _unitOptions.SetOption(i, UiText.TrainOption(_catalog.GetDisplayName(units[i]), cost), _wallet.CanAfford(cost));
            }

            _view.SetQueueText(UiText.TrainingQueue(DescribeQueue()));
            _view.SetReserveText(UiText.Reserve(DescribeReserve()));
        }

        private IReadOnlyList<string> DescribeQueue()
        {
            // Grouped by kind, in the order each kind first appears in the queue (the order they finish).
            var kinds = new List<IUnitDefinition>();
            var counts = new Dictionary<IUnitDefinition, int>();
            foreach (IUnitDefinition unit in _queue.Pending)
            {
                if (counts.TryGetValue(unit, out int count))
                {
                    counts[unit] = count + 1;
                }
                else
                {
                    kinds.Add(unit);
                    counts[unit] = 1;
                }
            }

            var parts = new List<string>(kinds.Count);
            foreach (IUnitDefinition unit in kinds)
            {
                parts.Add(UiText.UnitCount(_catalog.GetDisplayName(unit), counts[unit]));
            }

            return parts;
        }

        private IReadOnlyList<string> DescribeReserve()
        {
            var parts = new List<string>();
            foreach (IUnitDefinition unit in _catalog.Units)
            {
                int count = _reserve.GetCount(unit);
                if (count > 0)
                {
                    parts.Add(UiText.UnitCount(_catalog.GetDisplayName(unit), count));
                }
            }

            return parts;
        }
    }
}
