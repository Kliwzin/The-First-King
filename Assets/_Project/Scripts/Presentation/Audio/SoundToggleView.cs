using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Passive view of the sound on/off button. The label is written by the presenter.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class SoundToggleView : MonoBehaviour, ISoundToggleView
    {
        [Tooltip("The text of the button (\"Som: ligado\" / \"Som: desligado\").")]
        [SerializeField] private TMP_Text _label;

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

        public void SetLabel(string text)
        {
            _label.text = text;
        }

        private void HandleButtonClicked()
        {
            Clicked?.Invoke();
        }
    }
}
