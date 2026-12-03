using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Game
{
    /// <summary>
    /// Passive view of the end of the game panel. Leave it active in the scene, near the end of the HUD (only the
    /// main menu comes after it: drawn over the screens, and its full-screen background takes every click): it hides
    /// itself when the scene loads and the presenter shows it when the campaign ends. The button's label ("Jogar de novo") is a fixed
    /// scene text.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameOverView : MonoBehaviour, IGameOverView
    {
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _detailsText;
        [SerializeField] private Button _playAgainButton;

        public event Action PlayAgainClicked;

        private void Awake()
        {
            // Wired in code, not in the button's OnClick list, so the connection is visible in the source.
            _playAgainButton.onClick.AddListener(HandlePlayAgainButtonClicked);

            // Hidden while the campaign runs, whatever the scene shows in the editor.
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            _playAgainButton.onClick.RemoveListener(HandlePlayAgainButtonClicked);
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

        private void HandlePlayAgainButtonClicked()
        {
            PlayAgainClicked?.Invoke();
        }
    }
}
