using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// Reports the EventSystem's pointer entering and leaving this object as plain C# events.
    /// Added by code to the objects that show something on hover (such as the regions of the map).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PointerHoverRelay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public event Action Entered;

        public event Action Exited;

        public void OnPointerEnter(PointerEventData eventData)
        {
            Entered?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Exited?.Invoke();
        }
    }
}
