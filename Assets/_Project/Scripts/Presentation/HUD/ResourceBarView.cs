using System;
using TheFirstKing.Domain.Economy;
using TMPro;
using UnityEngine;

namespace TheFirstKing.Presentation.HUD
{
    /// <summary>
    /// Passive view: writes the texts it receives into one label per resource.
    /// It holds no game logic; ResourceBarPresenter decides what to show.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ResourceBarView : MonoBehaviour, IResourceBarView
    {
        // One named field per resource: the resource set is closed (T03),
        // and named slots make the Inspector wiring hard to get wrong.
        [SerializeField] private TMP_Text _woodText;
        [SerializeField] private TMP_Text _stoneText;
        [SerializeField] private TMP_Text _foodText;
        [SerializeField] private TMP_Text _goldText;

        public void SetResourceText(ResourceType type, string text)
        {
            GetLabel(type).text = text;
        }

        private TMP_Text GetLabel(ResourceType type)
        {
            return type switch
            {
                ResourceType.Wood => _woodText,
                ResourceType.Stone => _stoneText,
                ResourceType.Food => _foodText,
                ResourceType.Gold => _goldText,
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Resource has no label in the HUD.")
            };
        }
    }
}
