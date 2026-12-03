using System;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The speed button of a battle (GDD §4): shows the current speed ("1x", "2x") and reports clicks.
    /// </summary>
    public interface IBattleSpeedView
    {
        event Action Clicked;

        void SetVisible(bool visible);

        void SetLabel(string text);
    }
}
