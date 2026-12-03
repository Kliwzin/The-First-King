using System;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// A single button that triggers an action, such as "Confirmar" or "Voltar" in the battle.
    /// </summary>
    public interface IActionButtonView
    {
        event Action Clicked;

        void SetInteractable(bool interactable);

        void SetVisible(bool visible);
    }
}
