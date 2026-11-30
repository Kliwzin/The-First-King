using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Passive view of the result panel. Leave the panel active in the scene: it hides itself when the scene loads
    /// and the presenter shows it when the battle ends. The button's label ("Continuar") is a fixed scene text.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BattleResultView : MonoBehaviour, IBattleResultView
    {
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _detailsText;
        [SerializeField] private Button _continueButton;

        public event Action ContinueClicked;

        private void Awake()
        {
            // Wired in code, not in the button's OnClick list, so the connection is visible in the source.
            _continueButton.onClick.AddListener(HandleContinueButtonClicked);

            // Hidden during the deploy, whatever the scene shows in the editor.
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            _continueButton.onClick.RemoveListener(HandleContinueButtonClicked);
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        public void SetTitle(string text)
        {
            _titleText.text = text;
        }

        public void SetDetails(string text)
        {
            _detailsText.text = text;
        }

        private void HandleContinueButtonClicked()
        {
            ContinueClicked?.Invoke();
        }
    }
}
