using System;
using TheFirstKing.Data.Art;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Game
{
    /// <summary>
    /// Passive view of the main menu panel. Leave it active in the scene, as the last child of the HUD (drawn over
    /// everything, and its full-screen background takes every click): the game starts on it. The title, the button
    /// labels, the credits and the how-to-play page (text and building pictures) are fixed scene content. With a logo in the <see cref="UiArtSO"/>, the logo is shown in
    /// place of the title text, at a whole multiple of its size.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuView : MonoBehaviour, IMainMenuView
    {
        [Tooltip("The object holding the menu buttons; hidden while the credits or the how-to-play page are on.")]
        [SerializeField] private GameObject _menuButtons;

        [SerializeField] private Button _playButton;
        [SerializeField] private Button _howToPlayButton;
        [SerializeField] private Button _creditsButton;
        [SerializeField] private Button _quitButton;

        [Tooltip("The credits text and its \"Voltar\" button.")]
        [SerializeField] private GameObject _creditsPanel;

        [SerializeField] private Button _creditsBackButton;

        [Tooltip("The how-to-play page (text, building pictures) and its \"Voltar\" button. Opaque and full screen.")]
        [SerializeField] private GameObject _howToPlayPanel;

        [SerializeField] private Button _howToPlayBackButton;

        [Header("Logo (optional)")]
        [Tooltip("The logo (Content/Art/UiArt). Empty = the title text.")]
        [SerializeField] private UiArtSO _art;

        [Tooltip("The Image that shows the logo.")]
        [SerializeField] private Image _logo;

        [Tooltip("The title text, hidden while the logo is shown.")]
        [SerializeField] private GameObject _title;

        public event Action PlayClicked;

        public event Action HowToPlayClicked;

        public event Action CreditsClicked;

        public event Action QuitClicked;

        public event Action CreditsBackClicked;

        public event Action HowToPlayBackClicked;

        private void Awake()
        {
            // Wired in code, not in the buttons' OnClick lists, so the connections are visible in the source.
            _playButton.onClick.AddListener(HandlePlayButtonClicked);
            _howToPlayButton.onClick.AddListener(HandleHowToPlayButtonClicked);
            _howToPlayBackButton.onClick.AddListener(HandleHowToPlayBackButtonClicked);
            _creditsButton.onClick.AddListener(HandleCreditsButtonClicked);
            _quitButton.onClick.AddListener(HandleQuitButtonClicked);
            _creditsBackButton.onClick.AddListener(HandleCreditsBackButtonClicked);
            ShowLogoOrTitle();
        }

        private void ShowLogoOrTitle()
        {
            if (_logo == null)
            {
                return;
            }

            Sprite logo = _art != null ? _art.Logo : null;
            bool hasLogo = logo != null;
            _logo.gameObject.SetActive(hasLogo);
            if (_title != null)
            {
                _title.SetActive(!hasLogo);
            }

            if (hasLogo)
            {
                _logo.sprite = logo;
                _logo.rectTransform.sizeDelta = new Vector2(logo.rect.width, logo.rect.height) * _art.LogoScale;
            }
        }

        private void OnDestroy()
        {
            _playButton.onClick.RemoveListener(HandlePlayButtonClicked);
            _howToPlayButton.onClick.RemoveListener(HandleHowToPlayButtonClicked);
            _howToPlayBackButton.onClick.RemoveListener(HandleHowToPlayBackButtonClicked);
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

        public void SetHowToPlayVisible(bool visible)
        {
            _howToPlayPanel.SetActive(visible);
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

        private void HandleHowToPlayButtonClicked()
        {
            HowToPlayClicked?.Invoke();
        }

        private void HandleHowToPlayBackButtonClicked()
        {
            HowToPlayBackClicked?.Invoke();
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
