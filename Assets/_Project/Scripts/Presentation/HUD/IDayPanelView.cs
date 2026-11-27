using System;

namespace TheFirstKing.Presentation.HUD
{
    /// <summary>
    /// What the day panel presenter needs from the screen: show the day,
    /// enable or disable the button, and report clicks.
    /// </summary>
    public interface IDayPanelView
    {
        event Action PassDayClicked;

        void SetDayText(string text);

        void SetPassDayInteractable(bool interactable);
    }
}
