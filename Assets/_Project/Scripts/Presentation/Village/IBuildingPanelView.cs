using System;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// The panel of the selected building: name and level, what it does, and the upgrade button.
    /// </summary>
    public interface IBuildingPanelView
    {
        event Action UpgradeClicked;

        event Action CloseClicked;

        void SetVisible(bool visible);

        void SetTitle(string text);

        void SetDetails(string text);

        void SetUpgrade(string label, bool interactable);
    }
}
