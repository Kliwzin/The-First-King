using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// Passive view of the selected region's panel. Leave the panel active in the scene:
    /// the presenter hides it while no region is selected. The attack button's label ("Escolher tropas")
    /// is a fixed scene text.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RegionPanelView : MonoBehaviour, IRegionPanelView
    {
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _detailsText;
        [SerializeField] private Button _attackButton;
        [SerializeField] private Button _closeButton;

        public event Action AttackClicked;

        public event Action CloseClicked;

        private void Awake()
        {
            // Wired in code, not in the buttons' OnClick lists, so the connection is visible in the source.
            _attackButton.onClick.AddListener(HandleAttackButtonClicked);
            _closeButton.onClick.AddListener(HandleCloseButtonClicked);
        }

        private void OnDestroy()
        {
            _attackButton.onClick.RemoveListener(HandleAttackButtonClicked);
            _closeButton.onClick.RemoveListener(HandleCloseButtonClicked);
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

        public void SetAttack(bool visible, bool interactable)
        {
            _attackButton.gameObject.SetActive(visible);
            _attackButton.interactable = interactable;
        }

        private void HandleAttackButtonClicked()
        {
            AttackClicked?.Invoke();
        }

        private void HandleCloseButtonClicked()
        {
            CloseClicked?.Invoke();
        }
    }
}
