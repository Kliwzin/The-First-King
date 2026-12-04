using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// The generic click of the buttons of one scene (T116). The Composition Root (or the battle flow) attaches it to the
    /// root objects of a scene it just loaded — never a global search — after the presenters drew their lists, so the
    /// buttons created by code (build menu, map) are there too. Buttons with <see cref="NoClickSound"/> are skipped.
    /// </summary>
    public sealed class ButtonClickSounds : IDisposable
    {
        private readonly ISfxPlayer _player;
        private readonly SoundCue _click;
        private readonly List<Button> _buttons = new List<Button>();

        public ButtonClickSounds(ISfxPlayer player, SoundCue click)
        {
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _click = click ?? throw new ArgumentNullException(nameof(click));
        }

        /// <summary>Every button under <paramref name="root"/>, active or not, plays the click.</summary>
        public void Attach(GameObject root)
        {
            if (root == null)
            {
                throw new ArgumentNullException(nameof(root));
            }

            foreach (Button button in root.GetComponentsInChildren<Button>(true))
            {
                if (button.GetComponent<NoClickSound>() != null || _buttons.Contains(button))
                {
                    continue;
                }

                button.onClick.AddListener(PlayClick);
                _buttons.Add(button);
            }
        }

        public void Dispose()
        {
            foreach (Button button in _buttons)
            {
                // Unity's own null check: the button may already be gone with its scene.
                if (button != null)
                {
                    button.onClick.RemoveListener(PlayClick);
                }
            }

            _buttons.Clear();
        }

        private void PlayClick()
        {
            _player.Play(_click);
        }
    }
}
