using System;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The "Voltar" button of the deploy: gives every deployed troop back to the reserve and asks to leave the
    /// battle without fighting. Nothing else changes (no result, no conquest). Hidden once the battle is confirmed.
    /// </summary>
    /// <remarks>
    /// Closing the Battle scene is not its job: it raises <see cref="Cancelled"/>, like "Continuar" raises
    /// <see cref="BattleResultPresenter.Continued"/>.
    /// </remarks>
    public sealed class CancelDeployPresenter : IDisposable
    {
        private readonly BattleDeployment _deployment;
        private readonly IActionButtonView _button;
        private bool _isCancelled;

        public CancelDeployPresenter(BattleDeployment deployment, IActionButtonView button)
        {
            _deployment = deployment ?? throw new ArgumentNullException(nameof(deployment));
            _button = button ?? throw new ArgumentNullException(nameof(button));

            Refresh();
            _deployment.Changed += Refresh;
            _button.Clicked += HandleButtonClicked;
        }

        /// <summary>
        /// Raised once, after the troops are back in the reserve.
        /// </summary>
        public event Action Cancelled;

        public void Dispose()
        {
            _deployment.Changed -= Refresh;
            _button.Clicked -= HandleButtonClicked;
        }

        private void Refresh()
        {
            _button.SetVisible(!_deployment.IsConfirmed);
            _button.SetInteractable(!_isCancelled);
        }

        private void HandleButtonClicked()
        {
            // A second click before the scene closes, or a click in the frame the battle was confirmed.
            if (_isCancelled || _deployment.IsConfirmed)
            {
                return;
            }

            _isCancelled = true;
            _deployment.ReturnAllToReserve();
            Refresh();
            Cancelled?.Invoke();
        }
    }
}
