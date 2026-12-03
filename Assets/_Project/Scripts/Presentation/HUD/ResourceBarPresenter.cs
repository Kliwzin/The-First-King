using System;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.HUD
{
    /// <summary>
    /// Keeps the resource bar in sync with the wallet: "Madeira: 150", or just "150" next to the resource's icon. It only reads the wallet,
    /// so it receives the read-only interface.
    /// </summary>
    public sealed class ResourceBarPresenter : IDisposable
    {
        private readonly IReadOnlyResourceWallet _wallet;
        private readonly IResourceBarView _view;
        private bool _isDisposed;

        public ResourceBarPresenter(IReadOnlyResourceWallet wallet, IResourceBarView view)
        {
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            _wallet.AmountChanged += HandleAmountChanged;
            ShowAll();
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _wallet.AmountChanged -= HandleAmountChanged;
            _isDisposed = true;
        }

        private void ShowAll()
        {
            // The starting balances fire no event, so the first draw reads them directly.
            foreach (ResourceType type in (ResourceType[])Enum.GetValues(typeof(ResourceType)))
            {
                Show(type, _wallet.Get(type));
            }
        }

        private void HandleAmountChanged(ResourceType type, int newAmount)
        {
            Show(type, newAmount);
        }

        private void Show(ResourceType type, int amount)
        {
            // With an icon the name would be said twice: the text keeps only the amount.
            string text = _view.HasIcon(type) ? UiText.ResourceAmount(amount) : UiText.Resource(type, amount);
            _view.SetResourceText(type, text);
        }
    }
}
