using TMPro;
using UnityEngine;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Passive view: the victory or defeat text. Empty until the battle ends,
    /// whatever placeholder text the scene shows in the editor.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TextMeshProUGUI))]
    public sealed class BattleResultView : MonoBehaviour, IBattleResultView
    {
        private TMP_Text _text;

        private void Awake()
        {
            _text = GetComponent<TextMeshProUGUI>();
            _text.text = string.Empty;
        }

        public void ShowResult(string text)
        {
            _text.text = text;
        }
    }
}
