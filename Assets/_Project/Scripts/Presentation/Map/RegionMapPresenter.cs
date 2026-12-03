using System;
using TheFirstKing.Domain.Map;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// Draws the 11 regions by status (the village, owned, attackable, locked) and turns a click into
    /// what the GDD asks (§5): the village region opens the village; any other region opens its panel.
    /// Redraws when a region is conquered.
    /// </summary>
    public sealed class RegionMapPresenter : IDisposable
    {
        private readonly IReadOnlyConquest _conquest;
        private readonly IRegionCatalog _catalog;
        private readonly IRegionDefinition _villageRegion;
        private readonly MapSelection _selection;
        private readonly MainNavigation _navigation;
        private readonly IRegionMapView _view;

        /// <param name="villageRegion">The region where the village is (Guimarães). It must be the player's.</param>
        public RegionMapPresenter(
            IReadOnlyConquest conquest,
            IRegionCatalog catalog,
            IRegionDefinition villageRegion,
            MapSelection selection,
            MainNavigation navigation,
            IRegionMapView view)
        {
            _conquest = conquest ?? throw new ArgumentNullException(nameof(conquest));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _villageRegion = villageRegion ?? throw new ArgumentNullException(nameof(villageRegion));
            _selection = selection ?? throw new ArgumentNullException(nameof(selection));
            _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            if (!conquest.IsOwned(villageRegion))
            {
                throw new ArgumentException($"The village region '{villageRegion}' must be one of the player's regions.", nameof(villageRegion));
            }

            ShowRegions();
            _conquest.RegionConquered += HandleRegionConquered;
            _view.RegionClicked += HandleRegionClicked;
        }

        public void Dispose()
        {
            _conquest.RegionConquered -= HandleRegionConquered;
            _view.RegionClicked -= HandleRegionClicked;
        }

        private void ShowRegions()
        {
            var markers = new RegionMarker[_conquest.Regions.Count];
            for (int i = 0; i < markers.Length; i++)
            {
                IRegionDefinition region = _conquest.Regions[i];
                markers[i] = new RegionMarker(
                    _catalog.GetDisplayName(region),
                    _conquest.GetStatus(region),
                    _catalog.GetMapPosition(region),
                    _catalog.GetMapPixel(region),
                    region == _villageRegion);
            }

            _view.ShowRegions(markers);
        }

        private void HandleRegionConquered(IRegionDefinition region)
        {
            ShowRegions();
        }

        private void HandleRegionClicked(int index)
        {
            IRegionDefinition region = _conquest.Regions[index];
            if (region == _villageRegion)
            {
                _navigation.ShowVillage();
                return;
            }

            _selection.Select(region);
        }
    }
}
