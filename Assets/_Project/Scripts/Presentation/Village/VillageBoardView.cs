using System;
using System.Collections.Generic;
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
    /// Passive view of the village grid, drawn with placeholder squares until the art arrives:
    /// the tiles, a square with a label for each building (faded while under work) and the
    /// placement ghost. It also reports pointer input as cells.
    /// The GameObject's position is the bottom-left corner of the grid.
    /// </summary>
    /// <remarks>
    /// Pointer events come from the EventSystem through a Physics 2D Raycaster on the camera and the
    /// BoxCollider2D on this object, so a UI panel over the grid blocks them automatically.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class VillageBoardView : MonoBehaviour, IVillageBoardView, IVillagePointer, IPlacementGhostView,
        IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        // Drawing order inside the board: tiles at the back, buildings, their labels, and the ghost on top.
        private const int TileSortingOrder = 0;
        private const int BuildingSortingOrder = 1;
        private const int LabelSortingOrder = 2;
        private const int GhostSortingOrder = 3;

        private const string CancelBinding = "<Keyboard>/escape";

        [Header("Layout")]
        [Tooltip("Size of one tile in world units. 32 px tiles at 32 PPU = 1.")]
        [SerializeField, Min(0.01f)] private float _cellSize = 1f;

        [Header("Placeholder look")]
        [SerializeField] private Color _tileColor = new Color(0.30f, 0.38f, 0.24f);
        [SerializeField] private Color _alternateTileColor = new Color(0.27f, 0.34f, 0.21f);
        [SerializeField] private Color _validGhostColor = new Color(0.2f, 0.9f, 0.2f, 0.5f);
        [SerializeField] private Color _invalidGhostColor = new Color(0.9f, 0.2f, 0.2f, 0.5f);

        [Tooltip("Opacity of a building while a construction or an upgrade is going on.")]
        [SerializeField, Range(0f, 1f)] private float _underWorkAlpha = 0.45f;

        [Tooltip("Font size of the building labels, in world text units (10 is about one tile high).")]
        [SerializeField, Min(0.1f)] private float _labelFontSize = 2.5f;

        [SerializeField] private Color _labelColor = Color.white;

        private readonly Dictionary<int, SpriteRenderer> _buildingBodies = new Dictionary<int, SpriteRenderer>();
        private readonly Dictionary<int, TextMeshPro> _buildingLabels = new Dictionary<int, TextMeshPro>();

        private BoxCollider2D _pointerArea;
        private Sprite _squareSprite;
        private SpriteRenderer _ghost;
        private InputAction _cancelAction;

        private Camera _eventCamera;
        private bool _isPointerInside;
        private bool _hasHoveredCell;
        private GridPosition _hoveredCell;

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
        }

        private void OnDestroy()
        {
            _cancelAction.performed -= HandleCancelPerformed;
            _cancelAction.Dispose();
            Destroy(_squareSprite);
        }

        private void Update()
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

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    SpriteRenderer tile = CreateSquare($"Tile {x},{y}", transform, TileSortingOrder);
                    Place(tile.transform, new GridPosition(x, y), 1, 1);
                    tile.color = (x + y) % 2 == 0 ? _tileColor : _alternateTileColor;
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
            }

            Footprint footprint = marker.Footprint;
            Place(body.transform, marker.Origin, footprint.Width, footprint.Height);

            Color color = marker.Color;
            color.a = marker.IsUnderWork ? _underWorkAlpha : 1f;
            body.color = color;

            TextMeshPro label = _buildingLabels[id];
            label.text = marker.Label;
            label.rectTransform.sizeDelta = new Vector2(footprint.Width * _cellSize, footprint.Height * _cellSize);
            label.transform.position = body.transform.position + new Vector3(footprint.Width * _cellSize / 2f, footprint.Height * _cellSize / 2f, 0f);
        }

        public void ShowGhost(GridPosition origin, Footprint footprint, bool isValid)
        {
            Place(_ghost.transform, origin, footprint.Width, footprint.Height);
            _ghost.color = isValid ? _validGhostColor : _invalidGhostColor;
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
