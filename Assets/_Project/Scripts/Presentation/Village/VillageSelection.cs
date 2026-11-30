using System;
using TheFirstKing.Domain.Buildings;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// What the player has "in hand" on the village screen: a building being placed
    /// (chosen in the build menu) or a building selected on the grid, never both.
    /// Shared by the village presenters so none of them needs to know the others.
    /// </summary>
    public sealed class VillageSelection
    {
        /// <summary>Raised after the selection changes.</summary>
        public event Action Changed;

        /// <summary>The building chosen on the grid, or <c>null</c>.</summary>
        public Building SelectedBuilding { get; private set; }

        /// <summary>The kind of building being placed, or <c>null</c>.</summary>
        public IBuildingDefinition PlacingDefinition { get; private set; }

        public bool IsPlacing => PlacingDefinition != null;

        /// <summary>Starts placing a building; any selected building is deselected.</summary>
        public void StartPlacing(IBuildingDefinition definition)
        {
            PlacingDefinition = definition ?? throw new ArgumentNullException(nameof(definition));
            SelectedBuilding = null;
            Changed?.Invoke();
        }

        /// <summary>Selects a building on the grid; any placement in progress is cancelled.</summary>
        public void Select(Building building)
        {
            SelectedBuilding = building ?? throw new ArgumentNullException(nameof(building));
            PlacingDefinition = null;
            Changed?.Invoke();
        }

        /// <summary>Deselects everything. Does nothing (and raises no event) when nothing is selected.</summary>
        public void Clear()
        {
            if (SelectedBuilding == null && PlacingDefinition == null)
            {
                return;
            }

            SelectedBuilding = null;
            PlacingDefinition = null;
            Changed?.Invoke();
        }
    }
}
