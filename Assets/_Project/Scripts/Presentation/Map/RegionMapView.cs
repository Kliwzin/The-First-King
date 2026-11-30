using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Map;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// Passive view of the map: one button per region, created as children of this object at the position of
    /// its marker and coloured by status. Placeholders until the art arrives (one PNG per region, GDD §13).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class RegionMapView : MonoBehaviour, IRegionMapView
    {
        [Tooltip("Button prefab with a TextMeshPro label as a child (the same OptionButton of the lists).")]
        [SerializeField] private Button _regionPrefab;

        [Tooltip("Size of each region's placeholder, in reference pixels.")]
        [SerializeField] private Vector2 _regionSize = new Vector2(96f, 24f);

        [Header("Colours by status")]
        [SerializeField] private Color _ownedColor = new Color(0.55f, 0.75f, 1f);
        [SerializeField] private Color _attackableColor = new Color(1f, 0.85f, 0.35f);
        [SerializeField] private Color _lockedColor = new Color(0.6f, 0.6f, 0.6f);

        private readonly List<Button> _buttons = new List<Button>();
        private readonly List<TMP_Text> _labels = new List<TMP_Text>();

        public event Action<int> RegionClicked;

        public void ShowRegions(IReadOnlyList<RegionMarker> markers)
        {
            if (markers == null)
            {
                throw new ArgumentNullException(nameof(markers));
            }

            if (_buttons.Count == 0)
            {
                CreateRegions(markers.Count);
            }
            else if (_buttons.Count != markers.Count)
            {
                throw new InvalidOperationException($"{name}: the map has {_buttons.Count} regions, not {markers.Count}.");
            }

            for (int i = 0; i < markers.Count; i++)
            {
                _labels[i].text = markers[i].Label;
                _buttons[i].image.color = ColorOf(markers[i].Status);
                ((RectTransform)_buttons[i].transform).anchoredPosition = markers[i].Position;
            }
        }

        private void CreateRegions(int count)
        {
            if (_regionPrefab == null)
            {
                throw new InvalidOperationException($"{name}: field '{nameof(_regionPrefab)}' is not assigned in the Inspector.");
            }

            for (int i = 0; i < count; i++)
            {
                Button button = Instantiate(_regionPrefab, transform);
                TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
                if (label == null || button.image == null)
                {
                    throw new InvalidOperationException($"{name}: the region prefab needs an Image on the button and a TextMeshPro label as a child.");
                }

                // Anchored to the centre of the map area: the marker positions are measured from there.
                var rect = (RectTransform)button.transform;
                rect.anchorMin = new Vector2(0.5f, 0.5f);
                rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = _regionSize;

                // Each button reports its own index; the presenter maps it back to the region.
                int index = i;
                button.onClick.AddListener(() => RegionClicked?.Invoke(index));

                _buttons.Add(button);
                _labels.Add(label);
            }
        }

        private Color ColorOf(RegionStatus status)
        {
            switch (status)
            {
                case RegionStatus.Owned:
                    return _ownedColor;
                case RegionStatus.Attackable:
                    return _attackableColor;
                default:
                    return _lockedColor;
            }
        }

        private void OnDestroy()
        {
            // These buttons were created here, so all their listeners are ours.
            foreach (Button button in _buttons)
            {
                if (button != null)
                {
                    button.onClick.RemoveAllListeners();
                }
            }
        }
    }
}
