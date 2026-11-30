using TMPro;
using UnityEngine;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Passive view of the barracks panel: queue and reserve texts. The "train" buttons are an
    /// OptionListView inside the panel. Leave the panel active in the scene: the presenter hides it
    /// while no training building is selected.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TrainingPanelView : MonoBehaviour, ITrainingPanelView
    {
        [SerializeField] private TMP_Text _queueText;
        [SerializeField] private TMP_Text _reserveText;

        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }

        public void SetQueueText(string text)
        {
            _queueText.text = text;
        }

        public void SetReserveText(string text)
        {
            _reserveText.text = text;
        }
    }
}
