using System;
using TheFirstKing.Domain.Map;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// Shared state of the map screen: the region whose panel is open, if any.
    /// The map sets it on a click; the region panel only reads it. Same idea as <c>VillageSelection</c> (T43).
    /// </summary>
    public sealed class MapSelection
    {
        /// <summary>Raised after the selected region changes.</summary>
        public event Action Changed;

        /// <summary>The selected region, or <c>null</c> when none is.</summary>
        public IRegionDefinition SelectedRegion { get; private set; }

        public bool HasSelection => SelectedRegion != null;

        /// <exception cref="ArgumentNullException">Thrown when <paramref name="region"/> is null.</exception>
        public void Select(IRegionDefinition region)
        {
            if (region == null)
            {
                throw new ArgumentNullException(nameof(region));
            }

            if (region == SelectedRegion)
            {
                return;
            }

            SelectedRegion = region;
            Changed?.Invoke();
        }

        public void Clear()
        {
            if (SelectedRegion == null)
            {
                return;
            }

            SelectedRegion = null;
            Changed?.Invoke();
        }
    }
}
