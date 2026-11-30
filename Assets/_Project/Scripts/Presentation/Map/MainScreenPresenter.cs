using System;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// Shows the screen chosen in <see cref="MainNavigation"/> (map or village) and turns the "Mapa" button
    /// of the village into a request to go back to the map. Changing screen drops whatever the player had
    /// in hand: the building being placed or selected, and the selected region.
    /// </summary>
    public sealed class MainScreenPresenter : IDisposable
    {
        private readonly MainNavigation _navigation;
        private readonly VillageSelection _villageSelection;
        private readonly MapSelection _mapSelection;
        private readonly IMainScreenView _view;
        private readonly IActionButtonView _mapButton;

        public MainScreenPresenter(
            MainNavigation navigation,
            VillageSelection villageSelection,
            MapSelection mapSelection,
            IMainScreenView view,
            IActionButtonView mapButton)
        {
            _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
            _villageSelection = villageSelection ?? throw new ArgumentNullException(nameof(villageSelection));
            _mapSelection = mapSelection ?? throw new ArgumentNullException(nameof(mapSelection));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _mapButton = mapButton ?? throw new ArgumentNullException(nameof(mapButton));

            _view.Show(_navigation.Current);
            _mapButton.SetInteractable(true);
            _navigation.Changed += HandleNavigationChanged;
            _mapButton.Clicked += HandleMapButtonClicked;
        }

        public void Dispose()
        {
            _navigation.Changed -= HandleNavigationChanged;
            _mapButton.Clicked -= HandleMapButtonClicked;
        }

        private void HandleNavigationChanged()
        {
            // A ghost or a panel left open on the hidden screen would come back stale.
            _villageSelection.Clear();
            _mapSelection.Clear();
            _view.Show(_navigation.Current);
        }

        private void HandleMapButtonClicked()
        {
            _navigation.ShowMap();
        }
    }
}
