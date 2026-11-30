using System;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// Shared state of the Main scene: which screen is on, the map or the village.
    /// Clicking Guimarães, the "Mapa" button and the end of a battle all ask it to change screen;
    /// only <see cref="MainScreenPresenter"/> draws the change. The game starts on the map.
    /// </summary>
    public sealed class MainNavigation
    {
        /// <summary>Raised after the screen changes.</summary>
        public event Action Changed;

        public MainScreen Current { get; private set; } = MainScreen.Map;

        public void ShowMap()
        {
            Show(MainScreen.Map);
        }

        public void ShowVillage()
        {
            Show(MainScreen.Village);
        }

        private void Show(MainScreen screen)
        {
            if (screen == Current)
            {
                return;
            }

            Current = screen;
            Changed?.Invoke();
        }
    }
}
