using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Passive view of the selected building's panel. Leave the panel active in the scene:
    /// the presenter hides it while nothing is selected.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BuildingPanelView : MonoBehaviour, IBuildingPanelView
    {
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _detailsText;
        [SerializeField] private Button _upgradeButton;
        [SerializeField] private TMP_Text _upgradeButtonText;
        [SerializeField] private Button _closeButton;

        public event Action UpgradeClicked;

        public event Action CloseClicked;

        private void Awake()
        {
            // Wired in code, not in the buttons' OnClick lists, so the connection is visible in the source.
            _upgradeButton.onClick.AddListener(HandleUpgradeButtonClicked);
            _closeButton.onClick.AddListener(HandleCloseButtonClicked);
        }

        private void OnDestroy()
        {
            _upgradeButton.onClick.RemoveListener(HandleUpgradeButtonClicked);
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

        public void SetUpgrade(string label, bool interactable)
        {
            _upgradeButtonText.text = label;
            _upgradeButton.interactable = interactable;
        }

        private void HandleUpgradeButtonClicked()
        {
            UpgradeClicked?.Invoke();
        }

        private void HandleCloseButtonClicked()
        {
            CloseClicked?.Invoke();
        }
    }
}
