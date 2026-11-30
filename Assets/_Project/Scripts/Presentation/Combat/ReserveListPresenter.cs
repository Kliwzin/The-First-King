using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Units;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Shows the reserve during the deploy: one entry per troop the player can have ("Espadachim ×4"),
    /// in catalog order. An entry with no troop left, or any entry after the deploy is confirmed,
    /// is greyed out. Dragging the entries is handled by <see cref="DeployDragPresenter"/>.
    /// </summary>
    public sealed class ReserveListPresenter : IDisposable
    {
        private readonly IReadOnlyReserve _reserve;
        private readonly BattleDeployment _deployment;
        private readonly IUnitCatalog _playerUnits;
        private readonly IOptionListView _view;

        public ReserveListPresenter(IReadOnlyReserve reserve, BattleDeployment deployment, IUnitCatalog playerUnits, IOptionListView view)
        {
            _reserve = reserve ?? throw new ArgumentNullException(nameof(reserve));
            _deployment = deployment ?? throw new ArgumentNullException(nameof(deployment));
            _playerUnits = playerUnits ?? throw new ArgumentNullException(nameof(playerUnits));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            _view.SetOptionCount(_playerUnits.Units.Count);
            ShowEntries();

            _reserve.CountChanged += HandleReserveCountChanged;
            _deployment.Changed += HandleDeploymentChanged;
        }

        public void Dispose()
        {
            _reserve.CountChanged -= HandleReserveCountChanged;
            _deployment.Changed -= HandleDeploymentChanged;
        }

        private void HandleReserveCountChanged(IUnitDefinition unit, int newCount)
        {
            ShowEntries();
        }

        private void HandleDeploymentChanged()
        {
            ShowEntries();
        }

        private void ShowEntries()
        {
            IReadOnlyList<IUnitDefinition> units = _playerUnits.Units;
            for (int i = 0; i < units.Count; i++)
            {
                int count = _reserve.GetCount(units[i]);
                string label = UiText.UnitCount(_playerUnits.GetDisplayName(units[i]), count);
                _view.SetOption(i, label, count > 0 && !_deployment.IsConfirmed);
            }
        }
    }
}
