using System;
using System.Collections.Generic;
using TheFirstKing.Data.Art;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Common;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace TheFirstKing.Presentation.Village
{
    /// <summary>
    /// Passive view of the village grid: the ground (the <see cref="VillageBoardArtSO"/> sprite, or placeholder
    /// colours), each building with its sprite centred on its area and a small tag under it on a dark, slightly
    /// see-through plate (or, without art, a coloured square with its name), faded while under work, and the placement ghost. A building with more than
    /// one frame plays them in a loop, and plays its collection once when asked. It also reports pointer input as
    /// cells. The GameObject's position is the bottom-left corner of the grid.
    /// </summary>
    /// <remarks>
    /// Pointer events come from the EventSystem through a Physics 2D Raycaster on the camera and the
    /// BoxCollider2D on this object, so a UI panel over the grid blocks them automatically.
    /// The loops run on one clock for the whole board, each building from its own point of the loop
    /// (<see cref="FrameTimeline.LoopStartSeconds"/>); the speeds come from the <see cref="VillageBoardArtSO"/>, and
    /// without that asset the buildings show their first frame only and never collect. A collection asked while the
    /// board is hidden (the map is on the screen) is skipped, and one still playing when the board hides is stopped.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class VillageBoardView : MonoBehaviour, IVillageBoardView, IVillagePointer, IPlacementGhostView,
        IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        // Drawing order inside the board: the ground art at the back, the tiles (or the faint checker over the
        // ground), buildings, the plates behind their tags, the tags, and the ghost on top.
        private const int GroundSortingOrder = -1;
        private const int TileSortingOrder = 0;
        private const int BuildingSortingOrder = 1;
        private const int LabelBackSortingOrder = 2;
        private const int LabelSortingOrder = 3;
        private const int GhostSortingOrder = 4;

        private const string CancelBinding = "<Keyboard>/escape";

        [Header("Layout")]
        [Tooltip("Size of one tile in world units. 32 px tiles at 32 PPU = 1.")]
        [SerializeField, Min(0.01f)] private float _cellSize = 1f;

        [Header("Placeholder look")]
        [SerializeField] private Color _tileColor = new Color(0.30f, 0.38f, 0.24f);
        [SerializeField] private Color _alternateTileColor = new Color(0.27f, 0.34f, 0.21f);
        [SerializeField] private Color _validGhostColor = new Color(0.2f, 0.9f, 0.2f, 0.5f);
        [SerializeField] private Color _invalidGhostColor = new Color(0.9f, 0.2f, 0.2f, 0.5f);

        [Tooltip("Opacity of a building being upgraded, and of the placeholder of one being built " +
                 "(a building with its own \"under construction\" picture is drawn opaque).")]
        [SerializeField, Range(0f, 1f)] private float _underWorkAlpha = 0.45f;

        [Tooltip("Font size of the building labels, in world text units (10 is about one tile high).")]
        [SerializeField, Min(0.1f)] private float _labelFontSize = 2.5f;

        [SerializeField] private Color _labelColor = Color.white;

        [Header("Art")]
        [Tooltip("Ground sprite of the grid (an empty slot = the placeholder colours above) and the speed of the buildings' " +
                 "animations. Empty = placeholder colours and buildings standing on their first frame.")]
        [SerializeField] private VillageBoardArtSO _art;

        [Tooltip("Darkness of every other tile over the ground art, to keep the grid readable (0 = no checker).")]
        [SerializeField, Range(0f, 1f)] private float _artCheckerAlpha = 0.06f;

        [Tooltip("Font size of the level tag under a building drawn with its sprite, in world text units.")]
        [SerializeField, Min(0.1f)] private float _spriteLabelFontSize = 1.8f;

        [Tooltip("Outline of the level tag, so it reads over the art (0 = none).")]
        [SerializeField, Range(0f, 1f)] private float _spriteLabelOutlineWidth = 0.25f;

        [Tooltip("Plate behind the level tag, so it reads over the grass and the art (alpha 0 = no plate).")]
        [SerializeField] private Color _spriteLabelBackColor = new Color(0f, 0f, 0f, 0.55f);

        [Tooltip("Room between the level tag and the edge of its plate, in world units (x = sides, y = top and bottom; " +
                 "0.125 = 4 px).")]
        [SerializeField] private Vector2 _spriteLabelBackPadding = new Vector2(0.125f, 0.0625f);

        [Tooltip("Tint of the ghost's sprite where the building can be placed.")]
        [SerializeField] private Color _validSpriteGhostColor = new Color(0.6f, 1f, 0.6f, 0.75f);

        [Tooltip("Tint of the ghost's sprite where the building cannot be placed.")]
        [SerializeField] private Color _invalidSpriteGhostColor = new Color(1f, 0.4f, 0.4f, 0.75f);

        private readonly Dictionary<int, SpriteRenderer> _buildingBodies = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, TextMeshPro> _buildingLabels = new Dictionary<int, TextMeshPro>();
        private readonly Dictionary<int, SpriteRenderer> _buildingLabelBacks = new Dictionary<int, SpriteRenderer>();
        private readonly HashSet<int> _labelBacksToFit = new HashSet<int>();
        private readonly Dictionary<int, BuildingMarker> _buildingMarkers = new Dictionary<int, BuildingMarker>();
        private readonly Dictionary<int, float> _buildingLoopStarts = new Dictionary<int, float>();
        private readonly Dictionary<int, IReadOnlyList<Sprite>> _collectFrames = new Dictionary<int, IReadOnlyList<Sprite>>();
        private readonly Dictionary<int, float> _collectStarts = new Dictionary<int, float>();
        private readonly List<int> _collectsToStop = new List<int>();

        private BoxCollider2D _pointerArea;
        private Sprite _squareSprite;
        private SpriteRenderer _ghost;
        private InputAction _cancelAction;

        private Camera _eventCamera;
        private bool _isPointerInside;
        private bool _hasHoveredCell;
        private GridPosition _hoveredCell;
        private float _animationSeconds;

        public event Action<GridPosition> CellHovered;

        public event Action PointerExited;

        public event Action<GridPosition> CellClicked;

        public event Action CancelRequested;

        private BoardLayout Layout => new BoardLayout(transform.position, _cellSize);

        private void Awake()
        {
            _pointerArea = GetComponent<BoxCollider2D>();

            // Placeholder: a one-unit white square made from Unity's built-in white texture,
            // tinted per tile and per building. Replaced by real sprites when the art arrives.
            Texture2D white = Texture2D.whiteTexture;
            _squareSprite = Sprite.Create(white, new Rect(0f, 0f, white.width, white.height), Vector2.zero, white.width);

            _ghost = CreateSquare("PlacementGhost", transform, GhostSortingOrder);
            _ghost.enabled = false;

            _cancelAction = new InputAction("CancelVillageAction", InputActionType.Button, CancelBinding);
            _cancelAction.performed += HandleCancelPerformed;
        }

        private void OnEnable()
        {
            _cancelAction.Enable();
        }

        private void OnDisable()
        {
            _cancelAction.Disable();
            StopAllCollects();
        }

        private void OnDestroy()
        {
            _cancelAction.performed -= HandleCancelPerformed;
            _cancelAction.Dispose();
            Destroy(_squareSprite);
        }

        private void Update()
        {
            _animationSeconds += Time.deltaTime;
            foreach (int id in _buildingBodies.Keys)
            {
                if (_collectFrames.ContainsKey(id))
                {
                    ShowCollectFrame(id);
                }
                else
                {
                    ShowIdleFrame(id);
                }
            }

            // A finished collection goes back to the building's own look outside the loop above.
            foreach (int id in _collectsToStop)
            {
                StopCollect(id);
            }

            _collectsToStop.Clear();
            FitLabelBacks();
            ReportHoveredCell();
        }

        private void ReportHoveredCell()
        {
            // Only while the pointer is over the grid: reports the cell under it when it changes.
            if (!_isPointerInside || _eventCamera == null || Pointer.current == null)
            {
                return;
            }

            GridPosition cell = ScreenToCell(Pointer.current.position.ReadValue(), _eventCamera);
            if (_hasHoveredCell && cell == _hoveredCell)
            {
                return;
            }

            _hoveredCell = cell;
            _hasHoveredCell = true;
            CellHovered?.Invoke(cell);
        }

        public void ShowGrid(int width, int height)
        {
            Vector2 size = new Vector2(width * _cellSize, height * _cellSize);
            _pointerArea.size = size;
            _pointerArea.offset = size / 2f;

            Sprite ground = _art == null ? null : _art.GroundTile;
            bool hasGround = ground != null;
            if (hasGround)
            {
                SpriteRenderer groundRenderer = CreateSquare("Ground", transform, GroundSortingOrder);
                TiledSprite.Cover(groundRenderer, ground, transform.position, size);
            }

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    SpriteRenderer tile = CreateSquare($"Tile {x},{y}", transform, TileSortingOrder);
                    Place(tile.transform, new GridPosition(x, y), 1, 1);
                    bool isAlternate = (x + y) % 2 != 0;
                    if (hasGround)
                    {
                        // Over the ground art the tiles only darken every other cell a little.
                        tile.color = isAlternate ? new Color(0f, 0f, 0f, _artCheckerAlpha) : Color.clear;
                    }
                    else
                    {
                        tile.color = isAlternate ? _alternateTileColor : _tileColor;
                    }
                }
            }
        }

        public void ShowBuilding(int id, BuildingMarker marker)
        {
            if (!_buildingBodies.TryGetValue(id, out SpriteRenderer body))
            {
                body = CreateSquare($"Building {id}", transform, BuildingSortingOrder);
                _buildingBodies.Add(id, body);
                _buildingLabels.Add(id, CreateLabel(body.transform.parent));
                _buildingLabelBacks.Add(id, CreateSquare($"Building {id} Label Back", transform, LabelBackSortingOrder));
            }

            // A new look (work done, upgrade started) ends a collection still playing.
            _collectFrames.Remove(id);
            _collectStarts.Remove(id);
            _buildingMarkers[id] = marker;
            Footprint footprint = marker.Footprint;
            Color color;
            if (marker.HasSprite)
            {
                _buildingLoopStarts[id] = IsAnimated(marker)
                    ? FrameTimeline.LoopStartSeconds(id, _art.IdleFrameSeconds, marker.Frames.Count)
                    : 0f;
                PlaceSprite(body, marker.Sprite, marker.Origin, footprint);
                ShowIdleFrame(id);
                color = Color.white;
            }
            else
            {
                body.sprite = _squareSprite;
                Place(body.transform, marker.Origin, footprint.Width, footprint.Height);
                color = marker.Color;
            }

            color.a = marker.IsFaded ? _underWorkAlpha : 1f;
            body.color = color;

            // The label covers the building's area: centred over a placeholder, at the bottom under a sprite.
            TextMeshPro label = _buildingLabels[id];
            label.text = marker.Label;
            label.fontSize = marker.HasSprite ? _spriteLabelFontSize : _labelFontSize;
            label.alignment = marker.HasSprite ? TextAlignmentOptions.Bottom : TextAlignmentOptions.Center;
            label.outlineWidth = marker.HasSprite ? _spriteLabelOutlineWidth : 0f;
            label.rectTransform.sizeDelta = new Vector2(footprint.Width * _cellSize, footprint.Height * _cellSize);
            label.transform.position = AreaCentre(marker.Origin, footprint);

            // The plate behind a tag under a sprite is sized to the text once it is laid out (next Update, which only
            // runs with the board on the screen: a text hidden with the map is not laid out yet).
            SpriteRenderer back = _buildingLabelBacks[id];
            back.enabled = false;
            back.color = _spriteLabelBackColor;
            if (marker.HasSprite && _spriteLabelBackColor.a > 0f)
            {
                _labelBacksToFit.Add(id);
            }
            else
            {
                _labelBacksToFit.Remove(id);
            }
        }

        public void PlayCollect(int id, IReadOnlyList<Sprite> frames)
        {
            if (!isActiveAndEnabled || _art == null || frames.Count == 0 || !_buildingMarkers.ContainsKey(id))
            {
                return;
            }

            _collectFrames[id] = frames;
            _collectStarts[id] = _animationSeconds;
            ShowCollectFrame(id);
        }

        public void ShowGhost(GridPosition origin, Footprint footprint, Sprite sprite, bool isValid)
        {
            if (sprite == null)
            {
                _ghost.sprite = _squareSprite;
                Place(_ghost.transform, origin, footprint.Width, footprint.Height);
                _ghost.color = isValid ? _validGhostColor : _invalidGhostColor;
            }
            else
            {
                PlaceSprite(_ghost, sprite, origin, footprint);
                _ghost.color = isValid ? _validSpriteGhostColor : _invalidSpriteGhostColor;
            }

            _ghost.enabled = true;
        }

        public void HideGhost()
        {
            _ghost.enabled = false;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _eventCamera = eventData.enterEventCamera;
            _isPointerInside = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isPointerInside = false;
            _hasHoveredCell = false;
            PointerExited?.Invoke();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            switch (eventData.button)
            {
                case PointerEventData.InputButton.Left:
                    Camera eventCamera = eventData.pressEventCamera != null ? eventData.pressEventCamera : _eventCamera;
                    if (eventCamera != null)
                    {
                        CellClicked?.Invoke(ScreenToCell(eventData.position, eventCamera));
                    }

                    break;
                case PointerEventData.InputButton.Right:
                    CancelRequested?.Invoke();
                    break;
            }
        }

        private bool IsAnimated(BuildingMarker marker)
        {
            return marker.Frames.Count > 1 && _art != null;
        }

        private void ShowIdleFrame(int id)
        {
            BuildingMarker marker = _buildingMarkers[id];
            if (!IsAnimated(marker))
            {
                return;
            }

            int frame = FrameTimeline.LoopFrame(_animationSeconds + _buildingLoopStarts[id], _art.IdleFrameSeconds, marker.Frames.Count);
            SpriteRenderer body = _buildingBodies[id];
            if (!ReferenceEquals(body.sprite, marker.Frames[frame]))
            {
                PlaceSprite(body, marker.Frames[frame], marker.Origin, marker.Footprint);
            }
        }

        private void ShowCollectFrame(int id)
        {
            IReadOnlyList<Sprite> frames = _collectFrames[id];
            if (!FrameTimeline.TryGetOnceFrame(_animationSeconds - _collectStarts[id], _art.CollectFrameSeconds, frames.Count, out int frame))
            {
                _collectsToStop.Add(id);
                return;
            }

            SpriteRenderer body = _buildingBodies[id];
            if (!ReferenceEquals(body.sprite, frames[frame]))
            {
                BuildingMarker marker = _buildingMarkers[id];
                PlaceSprite(body, frames[frame], marker.Origin, marker.Footprint);
            }
        }

        private void StopCollect(int id)
        {
            if (!_collectFrames.Remove(id))
            {
                return;
            }

            _collectStarts.Remove(id);
            BuildingMarker marker = _buildingMarkers[id];
            if (marker.HasSprite)
            {
                PlaceSprite(_buildingBodies[id], marker.Sprite, marker.Origin, marker.Footprint);
                ShowIdleFrame(id);
            }
        }

        private void StopAllCollects()
        {
            _collectsToStop.AddRange(_collectFrames.Keys);
            foreach (int id in _collectsToStop)
            {
                StopCollect(id);
            }

            _collectsToStop.Clear();
        }

        private void FitLabelBacks()
        {
            if (_labelBacksToFit.Count == 0)
            {
                return;
            }

            foreach (int id in _labelBacksToFit)
            {
                FitLabelBack(id);
            }

            _labelBacksToFit.Clear();
        }

        private void FitLabelBack(int id)
        {
            TextMeshPro label = _buildingLabels[id];
            label.ForceMeshUpdate();
            Bounds text = label.textBounds;
            if (text.size.x <= 0f || text.size.y <= 0f)
            {
                return;
            }

            // The square sprite grows from its bottom-left corner, so it starts half a plate before the text's centre.
            var size = new Vector3(
                text.size.x + (2f * _spriteLabelBackPadding.x),
                text.size.y + (2f * _spriteLabelBackPadding.y),
                1f);
            Vector3 centre = label.transform.TransformPoint(text.center);
            SpriteRenderer back = _buildingLabelBacks[id];
            back.transform.localScale = size;
            back.transform.position = centre - new Vector3(size.x / 2f, size.y / 2f, 0f);
            back.enabled = true;
        }

        private void HandleCancelPerformed(InputAction.CallbackContext context)
        {
            CancelRequested?.Invoke();
        }

        private GridPosition ScreenToCell(Vector2 screenPosition, Camera eventCamera)
        {
            Vector3 world = eventCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, 0f));
            return Layout.WorldToCell(world);
        }

        private void Place(Transform square, GridPosition origin, int width, int height)
        {
            square.position = Layout.CellToWorld(origin);
            square.localScale = new Vector3(width * _cellSize, height * _cellSize, 1f);
        }

        private void PlaceSprite(SpriteRenderer spriteRenderer, Sprite sprite, GridPosition origin, Footprint footprint)
        {
            // Native size (64 px at 32 PPU = 2 tiles), centred on the building's area whatever its pivot:
            // a 64 px picture in a 3×3 area keeps its pixels and gets a 16 px border (D05).
            spriteRenderer.sprite = sprite;
            spriteRenderer.transform.localScale = Vector3.one;
            spriteRenderer.transform.position = AreaCentre(origin, footprint) - sprite.bounds.center;
        }

        private Vector3 AreaCentre(GridPosition origin, Footprint footprint)
        {
            return Layout.CellToWorld(origin) + new Vector3(footprint.Width * _cellSize / 2f, footprint.Height * _cellSize / 2f, 0f);
        }

        private SpriteRenderer CreateSquare(string objectName, Transform parent, int sortingOrder)
        {
            var square = new GameObject(objectName);
            square.transform.SetParent(parent, false);
            SpriteRenderer spriteRenderer = square.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = _squareSprite;
            spriteRenderer.sortingOrder = sortingOrder;
            return spriteRenderer;
        }

        private TextMeshPro CreateLabel(Transform parent)
        {
            // A sibling of the body, not a child: the body is scaled to the footprint and would stretch the text.
            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(parent, false);
            TextMeshPro label = labelObject.AddComponent<TextMeshPro>();
            label.fontSize = _labelFontSize;
            label.color = _labelColor;
            label.alignment = TextAlignmentOptions.Center;
            label.sortingOrder = LabelSortingOrder;
            return label;
        }
    }
}
