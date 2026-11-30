using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// Reports the EventSystem's left-button drag on this object as plain C# events, with the pointer's
    /// screen position. Added by code to the objects that can be dragged (such as the reserve entries).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DragRelay : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private bool _isDragging;

        public event Action DragStarted;

        public event Action<Vector2> Dragged;

        public event Action<Vector2> DragEnded;

        public void OnBeginDrag(PointerEventData eventData)
        {
            // Only the left button drags; the right button is for "return to the reserve".
            _isDragging = eventData.button == PointerEventData.InputButton.Left;
            if (_isDragging)
            {
                DragStarted?.Invoke();
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_isDragging)
            {
                Dragged?.Invoke(eventData.position);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_isDragging)
            {
                return;
            }

            _isDragging = false;
            DragEnded?.Invoke(eventData.position);
        }
    }
}
