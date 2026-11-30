using System;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// The result screen at the end of a battle (GDD §4): victory or defeat, the troops that came back,
    /// the losses and the reward, with a "Continuar" button that goes back to the map.
    /// </summary>
    public interface IBattleResultView
    {
        event Action ContinueClicked;

        void SetVisible(bool visible);

        void SetTitle(string text);

        void SetDetails(string text);
    }
}
