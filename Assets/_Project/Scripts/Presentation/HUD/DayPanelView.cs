using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.HUD
{
    /// <summary>
    /// Passive view: shows the day text and reports clicks on the "pass the day" button.
    /// It holds no game logic; DayPanelPresenter decides what to show.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DayPanelView : MonoBehaviour, IDayPanelView
    {
        [SerializeField] private TMP_Text _dayText;
        [SerializeField] private Button _passDayButton;

        public event Action PassDayClicked;

        private void Awake()
        {
            // Wired in code, not in the button's OnClick list, so the connection is visible
            // in the source and cannot be lost silently in the Inspector.
            _passDayButton.onClick.AddListener(HandlePassDayButtonClicked);
        }

        private void OnDestroy()
        {
            _passDayButton.onClick.RemoveListener(HandlePassDayButtonClicked);
        }

        public void SetDayText(string text)
        {
            _dayText.text = text;
        }

        public void SetPassDayInteractable(bool interactable)
        {
            _passDayButton.interactable = interactable;
        }

        private void HandlePassDayButtonClicked()
        {
            PassDayClicked?.Invoke();
        }
    }
}
