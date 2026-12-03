using System;
using System.Collections.Generic;
using TheFirstKing.Data.Art;
using TheFirstKing.Domain.Map;
using TheFirstKing.Presentation.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// Passive view of the map. With a <see cref="MapArtSO"/> that has a map picture: the picture of Portugal drawn
    /// at its own size times the art's Map Scale, one marker per region on its pixel (village, owned, attackable, locked), a bigger invisible
    /// area around each marker that answers the mouse, the region's name and a frame on hover, and a little hop on
    /// the attackable regions. Without it: one placeholder button per region, coloured by status.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class RegionMapView : MonoBehaviour, IRegionMapView
    {
        // Gap between the top of the marker and the name shown on hover, in reference pixels.
        private const float HoverLabelGap = 2f;

        [Tooltip("Button prefab with a TextMeshPro label as a child (the same OptionButton of the lists). Used only without map art.")]
        [SerializeField] private Button _regionPrefab;

        [Tooltip("Size of each region's placeholder, in reference pixels.")]
        [SerializeField] private Vector2 _regionSize = new Vector2(96f, 24f);

        [Header("Colours by status")]
        [SerializeField] private Color _ownedColor = new Color(0.55f, 0.75f, 1f);
        [SerializeField] private Color _attackableColor = new Color(1f, 0.85f, 0.35f);
        [SerializeField] private Color _lockedColor = new Color(0.6f, 0.6f, 0.6f);

        [Header("Art")]
        [Tooltip("Map picture, markers and hover frame (Content/Art/MapArt). Empty, or without a map picture = placeholder buttons.")]
        [SerializeField] private MapArtSO _art;

        [Tooltip("Font size of the region's name shown on hover.")]
        [SerializeField, Min(1f)] private float _hoverLabelFontSize = 11f;

        [SerializeField] private Color _hoverLabelColor = new Color(1f, 0.92f, 0.6f);

        [SerializeField] private Color _hoverLabelBackground = new Color(0.08f, 0.08f, 0.12f, 0.85f);

        [Tooltip("Space around the name, in reference pixels: X = left and right, Y = top and bottom.")]
        [SerializeField] private Vector2Int _hoverLabelPadding = new Vector2Int(3, 1);

        private readonly List<Button> _buttons = new List<Button>();
        private readonly List<TMP_Text> _labels = new List<TMP_Text>();
        private readonly List<PointerHoverRelay> _relays = new List<PointerHoverRelay>();
        private readonly List<RectTransform> _regionAreas = new List<RectTransform>();
        private readonly List<Image> _markerImages = new List<Image>();
        private readonly List<Sprite> _hoverFrames = new List<Sprite>();

        private RegionMarker[] _markers = Array.Empty<RegionMarker>();
        private RectTransform _mapRect;
        private Vector2Int _mapSize;
        private Image _hoverFrameImage;
        private RectTransform _hoverLabelRect;
        private TMP_Text _hoverLabelText;
        private int _hovered = -1;
        private float _animationSeconds;

        public event Action<int> RegionClicked;

        private bool UsesArt => _art != null && _art.MapImage != null;

        public void ShowRegions(IReadOnlyList<RegionMarker> markers)
        {
            if (markers == null)
            {
                throw new ArgumentNullException(nameof(markers));
            }

            bool created = _buttons.Count > 0;
            if (created && _buttons.Count != markers.Count)
            {
                throw new InvalidOperationException($"{name}: the map has {_buttons.Count} regions, not {markers.Count}.");
            }

            _markers = new RegionMarker[markers.Count];
            for (int i = 0; i < markers.Count; i++)
            {
                _markers[i] = markers[i];
            }

            if (UsesArt)
            {
                if (!created)
                {
                    CreateMap(markers.Count);
                }

                for (int i = 0; i < markers.Count; i++)
                {
                    DrawMarker(i);
                }

                if (_hovered >= 0)
                {
                    ShowHover(_hovered);
                }

                return;
            }

            if (!created)
            {
                CreatePlaceholders(markers.Count);
            }

            for (int i = 0; i < markers.Count; i++)
            {
                _labels[i].text = markers[i].Label;
                _buttons[i].image.color = ColorOf(markers[i].Status);
                ((RectTransform)_buttons[i].transform).anchoredPosition = markers[i].Position;
            }
        }

        private void Update()
        {
            if (_mapRect == null)
            {
                return;
            }

            _animationSeconds += Time.deltaTime;
            AnimateHops();
            AnimateHoverFrame();
        }

        private void OnDisable()
        {
            // Hiding the map screen does not send "pointer exit": drop the hover so it does not come back stale.
            HideHover();
        }

        // ---------- map picture ----------

        private void CreateMap(int count)
        {
            Sprite picture = _art.MapImage;
            _mapSize = SizeOf(picture);
            Image mapImage = CreateImage("MapPicture", transform, picture, _mapSize);
            mapImage.raycastTarget = false;
            _mapRect = mapImage.rectTransform;
            _mapRect.localScale = new Vector3(_art.MapScale, _art.MapScale, 1f);

            for (int i = 0; i < count; i++)
            {
                var area = new GameObject($"Region {i}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(PointerHoverRelay));
                var areaRect = (RectTransform)area.transform;
                areaRect.SetParent(_mapRect, false);
                Center(areaRect);
                areaRect.sizeDelta = _art.ClickArea;

                // The area is invisible but takes the mouse: easier to hit than the marker alone.
                var hitImage = area.GetComponent<Image>();
                hitImage.color = Color.clear;
                var button = area.GetComponent<Button>();
                button.transition = Selectable.Transition.None;
                button.targetGraphic = hitImage;

                Image marker = CreateImage("Marker", areaRect, null, Vector2Int.one);
                marker.raycastTarget = false;

                int index = i;
                button.onClick.AddListener(() => RegionClicked?.Invoke(index));
                var relay = area.GetComponent<PointerHoverRelay>();
                relay.Entered += () => ShowHover(index);
                relay.Exited += () => HandleExited(index);

                _buttons.Add(button);
                _relays.Add(relay);
                _regionAreas.Add(areaRect);
                _markerImages.Add(marker);
            }

            CreateHoverFrame();
            CreateHoverLabel();
        }

        private void DrawMarker(int index)
        {
            RegionMarker marker = _markers[index];
            (Sprite sprite, Vector2Int anchor) = MarkerArtOf(marker.Kind);
            if (sprite == null)
            {
                throw new InvalidOperationException($"{name}: the Map Art '{_art.name}' has no {marker.Kind} marker.");
            }

            Vector2Int markerSize = SizeOf(sprite);
            Vector2 regionCentre;
            Vector2 anchorToCentre;
            try
            {
                regionCentre = MapPixelLayout.PixelCentre(_mapSize, marker.MapPixel);
                anchorToCentre = MapPixelLayout.AnchorToCentre(markerSize, anchor);
            }
            catch (ArgumentOutOfRangeException exception)
            {
                throw new InvalidOperationException(
                    $"{name}: cannot place '{marker.Label}' (map pixel {marker.MapPixel}, {marker.Kind} anchor {anchor}). " +
                    "Check RegionArt.csv (then Import Art Tables) and the anchors of the Map Art.", exception);
            }

            _regionAreas[index].anchoredPosition = regionCentre + anchorToCentre;
            Image image = _markerImages[index];
            image.sprite = sprite;
            image.rectTransform.sizeDelta = markerSize;
            image.rectTransform.anchoredPosition = Vector2.zero;
        }

        private (Sprite sprite, Vector2Int anchor) MarkerArtOf(MapMarkerKind kind)
        {
            switch (kind)
            {
                case MapMarkerKind.Village:
                    return (_art.VillageMarker, _art.VillageMarkerAnchor);
                case MapMarkerKind.Owned:
                    return (_art.OwnedMarker, _art.OwnedMarkerAnchor);
                case MapMarkerKind.Attackable:
                    return (_art.AttackableMarker, _art.AttackableMarkerAnchor);
                default:
                    return (_art.LockedMarker, _art.LockedMarkerAnchor);
            }
        }

        private void AnimateHops()
        {
            int hop = _art.AttackableHopPixels;
            if (hop <= 0)
            {
                return;
            }

            // Every attackable marker hops together: one clear signal of where the player can go next.
            bool up = FrameTimeline.LoopFrame(_animationSeconds, _art.AttackableHopSeconds, 2) == 1;
            for (int i = 0; i < _markers.Length; i++)
            {
                float y = up && _markers[i].Kind == MapMarkerKind.Attackable ? hop : 0f;
                _markerImages[i].rectTransform.anchoredPosition = new Vector2(0f, y);
            }
        }

        // ---------- hover: name and frame ----------

        private void CreateHoverFrame()
        {
            _hoverFrames.Clear();
            foreach (Sprite frame in _art.HoverFrames)
            {
                // Unity's own null check: an empty Inspector slot is not a plain C# null.
                if (frame != null)
                {
                    _hoverFrames.Add(frame);
                }
            }

            _hoverFrameImage = CreateImage("HoverFrame", _mapRect, null, Vector2Int.one);
            _hoverFrameImage.raycastTarget = false;
            _hoverFrameImage.gameObject.SetActive(false);
        }

        private void CreateHoverLabel()
        {
            var labelObject = new GameObject("HoverLabel", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            _hoverLabelRect = (RectTransform)labelObject.transform;
            _hoverLabelRect.SetParent(_mapRect, false);
            _hoverLabelRect.anchorMin = new Vector2(0.5f, 0.5f);
            _hoverLabelRect.anchorMax = new Vector2(0.5f, 0.5f);
            _hoverLabelRect.pivot = new Vector2(0.5f, 0f);

            // The name keeps its font size whatever the map's scale.
            _hoverLabelRect.localScale = new Vector3(1f / _art.MapScale, 1f / _art.MapScale, 1f);

            var background = labelObject.GetComponent<Image>();
            background.color = _hoverLabelBackground;
            background.raycastTarget = false;

            var layout = labelObject.GetComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(_hoverLabelPadding.x, _hoverLabelPadding.x, _hoverLabelPadding.y, _hoverLabelPadding.y);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            var fitter = labelObject.GetComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var textObject = new GameObject("Name", typeof(RectTransform));
            textObject.transform.SetParent(_hoverLabelRect, false);
            TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
            text.fontSize = _hoverLabelFontSize;
            text.color = _hoverLabelColor;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            _hoverLabelText = text;

            labelObject.SetActive(false);
        }

        private void ShowHover(int index)
        {
            if (_mapRect == null || index < 0 || index >= _markers.Length)
            {
                return;
            }

            _hovered = index;
            Vector2 centre = _regionAreas[index].anchoredPosition;
            float markerHeight = _markerImages[index].rectTransform.sizeDelta.y;

            _hoverLabelText.text = _markers[index].Label;
            _hoverLabelRect.anchoredPosition = centre + new Vector2(0f, (markerHeight / 2f) + HoverLabelGap);
            _hoverLabelRect.gameObject.SetActive(true);
            _hoverLabelRect.SetAsLastSibling();

            if (_hoverFrames.Count > 0)
            {
                _hoverFrameImage.rectTransform.anchoredPosition = centre;
                _hoverFrameImage.gameObject.SetActive(true);
                AnimateHoverFrame();
            }
        }

        private void HandleExited(int index)
        {
            if (_hovered == index)
            {
                HideHover();
            }
        }

        private void HideHover()
        {
            _hovered = -1;
            if (_hoverLabelRect != null)
            {
                _hoverLabelRect.gameObject.SetActive(false);
            }

            if (_hoverFrameImage != null)
            {
                _hoverFrameImage.gameObject.SetActive(false);
            }
        }

        private void AnimateHoverFrame()
        {
            if (_hovered < 0 || _hoverFrames.Count == 0)
            {
                return;
            }

            Sprite frame = _hoverFrames[FrameTimeline.LoopFrame(_animationSeconds, _art.HoverFrameSeconds, _hoverFrames.Count)];
            if (!ReferenceEquals(_hoverFrameImage.sprite, frame))
            {
                _hoverFrameImage.sprite = frame;
                _hoverFrameImage.rectTransform.sizeDelta = SizeOf(frame);
            }
        }

        // ---------- placeholders (no map art) ----------

        private void CreatePlaceholders(int count)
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
                Center(rect);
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

        // ---------- helpers ----------

        private static Image CreateImage(string objectName, Transform parent, Sprite sprite, Vector2Int size)
        {
            var imageObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)imageObject.transform;
            rect.SetParent(parent, false);
            Center(rect);
            rect.sizeDelta = size;
            var image = imageObject.GetComponent<Image>();
            image.sprite = sprite;
            return image;
        }

        private static void Center(RectTransform rect)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
        }

        private static Vector2Int SizeOf(Sprite sprite)
        {
            // 1 pixel of the sprite = 1 reference pixel of the 640×360 screen; only the whole map picture is scaled.
            return new Vector2Int(Mathf.RoundToInt(sprite.rect.width), Mathf.RoundToInt(sprite.rect.height));
        }

        private void OnDestroy()
        {
            // These buttons and relays were created here, so all their listeners are ours.
            foreach (Button button in _buttons)
            {
                if (button != null)
                {
                    button.onClick.RemoveAllListeners();
                }
            }

            _relays.Clear();
        }
    }
}
