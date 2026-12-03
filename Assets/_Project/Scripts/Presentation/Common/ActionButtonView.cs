using System;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// Passive view of one button: reports its clicks. Its label is a fixed scene text.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class ActionButtonView : MonoBehaviour, IActionButtonView
    {
        private Button _button;

        public event Action Clicked;

        private void Awake()
        {
            _button = GetComponent<Button>();

            // Wired in code, not in the button's OnClick list, so the connection is visible in the source.
            _button.onClick.AddListener(HandleButtonClicked);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(HandleButtonClicked);
        }

        public void SetInteractable(bool interactable)
        {
            _button.interactable = interactable;
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        private void HandleButtonClicked()
        {
            Clicked?.Invoke();
        }
    }
}
