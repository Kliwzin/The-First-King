using TMPro;
using UnityEngine;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// Passive view: a TextMeshPro label on this same object whose text is set by a presenter.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    public sealed class TextView : MonoBehaviour, ITextView
    {
        private TMP_Text _text;

        public void SetText(string text)
        {
            // Read on first use as well as in Awake: a presenter may write before this object wakes up.
            if (_text == null)
            {
                _text = GetComponent<TMP_Text>();
            }

            _text.text = text;
        }

        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
        }
    }
}
