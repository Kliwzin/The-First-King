using System;
using TheFirstKing.Data.Art;
using TheFirstKing.Domain.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.HUD
{
    /// <summary>
    /// Passive view of the resource bar: one text per resource and, when the <see cref="UiArtSO"/> has its icon,
    /// an icon next to it (drawn at its own size). A resource without an icon hides its icon slot.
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

        [Header("Icons (optional)")]
        [Tooltip("Resource icons (Content/Art/UiArt). Empty = the texts keep the resource's name.")]
        [SerializeField] private UiArtSO _art;

        [Tooltip("The Image of each resource's icon, next to its text.")]
        [SerializeField] private Image _woodIcon;
        [SerializeField] private Image _stoneIcon;
        [SerializeField] private Image _foodIcon;
        [SerializeField] private Image _goldIcon;

        private void Awake()
        {
            // The presenter reads HasIcon on its first draw, which comes after the scene has woken up.
            foreach (ResourceType type in (ResourceType[])Enum.GetValues(typeof(ResourceType)))
            {
                Image slot = GetIconSlot(type);
                if (slot == null)
                {
                    continue;
                }

                Sprite icon = GetIconSprite(type);
                bool shown = icon != null;
                slot.gameObject.SetActive(shown);
                if (shown)
                {
                    slot.sprite = icon;
                    slot.rectTransform.sizeDelta = new Vector2(icon.rect.width, icon.rect.height);
                }
            }
        }

        public bool HasIcon(ResourceType type)
        {
            return GetIconSlot(type) != null && GetIconSprite(type) != null;
        }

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

        private Image GetIconSlot(ResourceType type)
        {
            return type switch
            {
                ResourceType.Wood => _woodIcon,
                ResourceType.Stone => _stoneIcon,
                ResourceType.Food => _foodIcon,
                ResourceType.Gold => _goldIcon,
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Resource has no icon slot in the HUD.")
            };
        }

        private Sprite GetIconSprite(ResourceType type)
        {
            if (_art == null)
            {
                return null;
            }

            return type switch
            {
                ResourceType.Wood => _art.WoodIcon,
                ResourceType.Stone => _art.StoneIcon,
                ResourceType.Food => _art.FoodIcon,
                ResourceType.Gold => _art.GoldIcon,
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Resource has no icon in the UI art.")
            };
        }
    }
}
