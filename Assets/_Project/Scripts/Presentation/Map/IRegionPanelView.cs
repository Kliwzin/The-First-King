using System;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// The panel of the selected region: its name, what defends it and what it gives,
    /// and the "Escolher tropas" button when it can be attacked.
    /// </summary>
    public interface IRegionPanelView
    {
        event Action AttackClicked;

        event Action CloseClicked;

        void SetVisible(bool visible);

        void SetTitle(string text);

        void SetDetails(string text);

        void SetAttack(bool visible, bool interactable);
    }
}
