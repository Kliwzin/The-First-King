using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Passive view of the speed button. Leave it active in the scene: it hides itself when the scene loads
    /// (there is nothing to speed up during the deploy) and the presenter shows it when the battle starts.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class BattleSpeedView : MonoBehaviour, IBattleSpeedView
    {
        [Tooltip("The text of the button, written by the presenter (\"1x\", \"2x\").")]
        [SerializeField] private TMP_Text _label;

        private Button _button;

        public event Action Clicked;

        private void Awake()
        {
            _button = GetComponent<Button>();

            // Wired in code, not in the button's OnClick list, so the connection is visible in the source.
            _button.onClick.AddListener(HandleButtonClicked);

            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(HandleButtonClicked);
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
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
