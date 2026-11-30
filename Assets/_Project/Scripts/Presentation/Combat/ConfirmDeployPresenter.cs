using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The "Confirmar" button of the deploy: enabled only while at least one troop is deployed;
    /// a click ends the deploy and hands the units of the battle to whoever starts it.
    /// </summary>
    public sealed class ConfirmDeployPresenter : IDisposable
    {
        private readonly BattleDeployment _deployment;
        private readonly IBattleUnitFactory _unitFactory;
        private readonly IActionButtonView _button;

        public ConfirmDeployPresenter(BattleDeployment deployment, IBattleUnitFactory unitFactory, IActionButtonView button)
        {
            _deployment = deployment ?? throw new ArgumentNullException(nameof(deployment));
            _unitFactory = unitFactory ?? throw new ArgumentNullException(nameof(unitFactory));
            _button = button ?? throw new ArgumentNullException(nameof(button));

            _button.SetInteractable(_deployment.CanConfirm);
            _deployment.Changed += HandleDeploymentChanged;
            _button.Clicked += HandleButtonClicked;
        }

        /// <summary>
        /// Raised once, when the player confirms. The argument is every unit of the battle,
        /// the player's troops first, ready for <see cref="BattleSimulation"/>.
        /// </summary>
        public event Action<IReadOnlyList<BattleUnit>> Confirmed;

        public void Dispose()
        {
            _deployment.Changed -= HandleDeploymentChanged;
            _button.Clicked -= HandleButtonClicked;
        }

        private void HandleDeploymentChanged()
        {
            _button.SetInteractable(_deployment.CanConfirm);
        }

        private void HandleButtonClicked()
        {
            // The button can still report a click in the same frame it is disabled.
            if (!_deployment.CanConfirm)
            {
                return;
            }

            IReadOnlyList<BattleUnit> units = _deployment.Confirm(_unitFactory);
            Confirmed?.Invoke(units);
        }
    }
}
