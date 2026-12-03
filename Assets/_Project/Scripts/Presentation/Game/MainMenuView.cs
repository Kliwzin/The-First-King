using System;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Game
{
    /// <summary>
    /// Passive view of the main menu panel. Leave it active in the scene, as the last child of the HUD (drawn over
    /// everything, and its full-screen background takes every click): the game starts on it. The title, the button
    /// labels and the credits are fixed scene texts.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuView : MonoBehaviour, IMainMenuView
    {
        [Tooltip("The object holding the three menu buttons; hidden while the credits are on.")]
        [SerializeField] private GameObject _menuButtons;

        [SerializeField] private Button _playButton;
        [SerializeField] private Button _creditsButton;
        [SerializeField] private Button _quitButton;

        [Tooltip("The credits text and its \"Voltar\" button.")]
        [SerializeField] private GameObject _creditsPanel;

        [SerializeField] private Button _creditsBackButton;

        public event Action PlayClicked;

        public event Action CreditsClicked;

        public event Action QuitClicked;

        public event Action CreditsBackClicked;

        private void Awake()
        {
            // Wired in code, not in the buttons' OnClick lists, so the connections are visible in the source.
            _playButton.onClick.AddListener(HandlePlayButtonClicked);
            _creditsButton.onClick.AddListener(HandleCreditsButtonClicked);
            _quitButton.onClick.AddListener(HandleQuitButtonClicked);
            _creditsBackButton.onClick.AddListener(HandleCreditsBackButtonClicked);
        }

        private void OnDestroy()
        {
            _playButton.onClick.RemoveListener(HandlePlayButtonClicked);
            _creditsButton.onClick.RemoveListener(HandleCreditsButtonClicked);
            _quitButton.onClick.RemoveListener(HandleQuitButtonClicked);
            _creditsBackButton.onClick.RemoveListener(HandleCreditsBackButtonClicked);
        }

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        public void SetCreditsVisible(bool visible)
        {
            _creditsPanel.SetActive(visible);
            _menuButtons.SetActive(!visible);
        }

        public void SetQuitVisible(bool visible)
        {
            _quitButton.gameObject.SetActive(visible);
        }

        private void HandlePlayButtonClicked()
        {
            PlayClicked?.Invoke();
        }

        private void HandleCreditsButtonClicked()
        {
            CreditsClicked?.Invoke();
        }

        private void HandleQuitButtonClicked()
        {
            QuitClicked?.Invoke();
        }

        private void HandleCreditsBackButtonClicked()
        {
            CreditsBackClicked?.Invoke();
        }
    }
}
