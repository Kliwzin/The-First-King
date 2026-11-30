using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Common;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Passive view of the battle grid, drawn with placeholder squares until the art arrives:
    /// tiles tinted by deploy zone and one square with a short label per troop, colored by side.
    /// During the battle the squares slide between tiles, flash when hit, show a health bar and vanish
    /// when they die. The GameObject's position is the bottom-left corner of the grid.
    /// </summary>
    /// <remarks>
    /// The BoxCollider2D covers the grid so the EventSystem reports pointer input over it
    /// (drag a troop, right-click) through the Physics 2D Raycaster on the battle camera.
    /// Drags that start in the UI (the reserve) end in screen positions, so the view also converts
    /// screen positions into cells with the battle camera.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class BattleBoardView : MonoBehaviour, IBattleBoardView, IBattleBoardPointer, IBattleReplayView,
        IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        // Drawing order inside the board: tiles at the back, troops, their labels, and the drop highlight on top.
        private const int TileSortingOrder = 0;
        private const int UnitSortingOrder = 1;
        private const int LabelSortingOrder = 2;
        private const int HealthBarSortingOrder = 2;
        private const int DropTargetSortingOrder = 3;

        [Tooltip("The camera of the Battle scene, used to turn screen positions into cells.")]
        [SerializeField] private Camera _camera;

        [Header("Layout")]
        [Tooltip("Size of one tile in world units. 32 px tiles at 32 PPU = 1.")]
        [SerializeField, Min(0.01f)] private float _cellSize = 1f;

        [Tooltip("Gap between a troop's square and the edge of its tile, in world units (0.125 = 4 px).")]
        [SerializeField, Min(0f)] private float _unitInset = 0.125f;

        [Header("Placeholder look")]
        [SerializeField] private Color _fieldTileColor = new Color(0.36f, 0.33f, 0.24f);
        [SerializeField] private Color _alternateFieldTileColor = new Color(0.32f, 0.29f, 0.21f);
        [SerializeField] private Color _attackerZoneColor = new Color(0.24f, 0.32f, 0.42f);
        [SerializeField] private Color _defenderZoneColor = new Color(0.42f, 0.26f, 0.22f);
        [SerializeField] private Color _attackerUnitColor = new Color(0.35f, 0.55f, 0.90f);
        [SerializeField] private Color _defenderUnitColor = new Color(0.85f, 0.30f, 0.20f);

        [Tooltip("How much darker every other tile of a zone is, to keep the grid readable.")]
        [SerializeField, Range(0f, 1f)] private float _alternateZoneDarkening = 0.1f;

        [Tooltip("Font size of the troop labels, in world text units (10 is about one tile high).")]
        [SerializeField, Min(0.1f)] private float _labelFontSize = 3f;

        [SerializeField] private Color _labelColor = Color.white;

        [Tooltip("Highlight of the tile where a dragged troop can land.")]
        [SerializeField] private Color _validDropColor = new Color(0.30f, 0.90f, 0.35f, 0.45f);

        [Tooltip("Highlight of a tile where a dragged troop cannot land.")]
        [SerializeField] private Color _invalidDropColor = new Color(0.95f, 0.20f, 0.20f, 0.45f);

        [Header("Battle animation")]
        [Tooltip("How fast a troop slides to its next tile, in world units per second (4 = a quarter second per tile).")]
        [SerializeField, Min(0.1f)] private float _moveSpeed = 4f;

        [Tooltip("How long a troop flashes when it is hit, in seconds.")]
        [SerializeField, Min(0f)] private float _hitFlashSeconds = 0.15f;

        [SerializeField] private Color _hitFlashColor = Color.white;

        [Tooltip("Height of the health bar under each troop, in world units (0.0625 = 2 px).")]
        [SerializeField, Min(0.01f)] private float _healthBarHeight = 0.0625f;

        [SerializeField] private Color _healthBarColor = new Color(0.30f, 0.90f, 0.35f);

        private readonly Dictionary<GridPosition, SpriteRenderer> _tiles = new Dictionary<GridPosition, SpriteRenderer>();
        // One entry per troop marker, by index (parallel lists).
        private readonly List<SpriteRenderer> _unitBodies = new List<SpriteRenderer>();
        private readonly List<TextMeshPro> _unitLabels = new List<TextMeshPro>();
        private readonly List<SpriteRenderer> _healthBars = new List<SpriteRenderer>();
        private readonly List<Color> _unitColors = new List<Color>();
        private readonly List<Vector3> _currentCorners = new List<Vector3>();
        private readonly List<Vector3> _targetCorners = new List<Vector3>();
        private readonly List<float> _flashSecondsLeft = new List<float>();

        private BoxCollider2D _pointerArea;
        private Sprite _squareSprite;
        private SpriteRenderer _dropTarget;
        private int _width;
        private int _height;
        private bool _isDragging;

        public event Action<GridPosition> DragStarted;

        public event Action<Vector2> Dragged;

        public event Action<Vector2> DragEnded;

        public event Action<GridPosition> CellRightClicked;

        private BoardLayout Layout => new BoardLayout(transform.position, _cellSize);

        private void Awake()
        {
            _pointerArea = GetComponent<BoxCollider2D>();

            // Placeholder: a one-unit white square made from Unity's built-in white texture,
            // tinted per tile and per troop. Replaced by real sprites when the art arrives.
            Texture2D white = Texture2D.whiteTexture;
            _squareSprite = Sprite.Create(white, new Rect(0f, 0f, white.width, white.height), Vector2.zero, white.width);

            _dropTarget = CreateSquare("Drop Target", DropTargetSortingOrder);
            _dropTarget.transform.localScale = new Vector3(_cellSize, _cellSize, 1f);
            _dropTarget.enabled = false;
        }

        private void OnDestroy()
        {
            Destroy(_squareSprite);
        }

        public void ShowGrid(int width, int height)
        {
            _width = width;
            _height = height;
            Vector2 size = new Vector2(width * _cellSize, height * _cellSize);
            _pointerArea.size = size;
            _pointerArea.offset = size / 2f;
        }

        public void ShowTile(GridPosition cell, BattleTileKind kind)
        {
            if (!_tiles.TryGetValue(cell, out SpriteRenderer tile))
            {
                tile = CreateSquare($"Tile {cell.X},{cell.Y}", TileSortingOrder);
                tile.transform.position = Layout.CellToWorld(cell);
                tile.transform.localScale = new Vector3(_cellSize, _cellSize, 1f);
                _tiles.Add(cell, tile);
            }

            tile.color = GetTileColor(cell, kind);
        }

        public void ShowUnits(IReadOnlyList<UnitMarker> units)
        {
            // The squares are reused: a change in the deployment only moves, recolors or hides them.
            for (int i = 0; i < units.Count; i++)
            {
                if (i == _unitBodies.Count)
                {
                    AddMarkerObjects(i);
                }

                ShowUnit(i, units[i]);
            }

            for (int i = units.Count; i < _unitBodies.Count; i++)
            {
                RemoveUnit(i);
            }
        }

        public void MoveUnit(int index, GridPosition to)
        {
            // Update slides the marker there.
            _targetCorners[index] = Layout.CellToWorld(to);
        }

        public void ShowHit(int index, float healthFraction)
        {
            _flashSecondsLeft[index] = _hitFlashSeconds;
            _unitBodies[index].color = _hitFlashColor;

            SpriteRenderer bar = _healthBars[index];
            float fullWidth = _cellSize - (2f * _unitInset);
            bar.transform.localScale = new Vector3(fullWidth * Mathf.Clamp01(healthFraction), _healthBarHeight, 1f);
            bar.enabled = true;
        }

        public void RemoveUnit(int index)
        {
            _unitBodies[index].enabled = false;
            _unitLabels[index].enabled = false;
            _healthBars[index].enabled = false;
            _flashSecondsLeft[index] = 0f;
        }

        private void Update()
        {
            // Animation only: where each troop is and what happens is decided by the simulation.
            float deltaSeconds = Time.deltaTime;
            for (int i = 0; i < _unitBodies.Count; i++)
            {
                if (!_unitBodies[i].enabled)
                {
                    continue;
                }

                if (_currentCorners[i] != _targetCorners[i])
                {
                    _currentCorners[i] = Vector3.MoveTowards(_currentCorners[i], _targetCorners[i], _moveSpeed * deltaSeconds);
                    PlaceMarker(i);
                }

                if (_flashSecondsLeft[i] > 0f)
                {
                    _flashSecondsLeft[i] -= deltaSeconds;
                    if (_flashSecondsLeft[i] <= 0f)
                    {
                        _unitBodies[i].color = _unitColors[i];
                    }
                }
            }
        }

        public bool TryGetCellAt(Vector2 screenPosition, out GridPosition cell)
        {
            if (_camera == null)
            {
                throw new InvalidOperationException($"{name}: field '{nameof(_camera)}' is not assigned in the Inspector.");
            }

            Vector3 world = _camera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, 0f));
            cell = Layout.WorldToCell(world);
            return cell.X >= 0 && cell.X < _width && cell.Y >= 0 && cell.Y < _height;
        }

        public void ShowDropTarget(GridPosition cell, bool isValid)
        {
            _dropTarget.transform.position = Layout.CellToWorld(cell);
            _dropTarget.color = isValid ? _validDropColor : _invalidDropColor;
            _dropTarget.enabled = true;
        }

        public void HideDropTarget()
        {
            _dropTarget.enabled = false;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            // Only the left button drags; the right button is for "return to the reserve".
            _isDragging = false;
            if (eventData.button != PointerEventData.InputButton.Left
                || !TryGetCellAt(eventData.pressPosition, out GridPosition startCell))
            {
                return;
            }

            _isDragging = true;
            DragStarted?.Invoke(startCell);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_isDragging)
            {
                Dragged?.Invoke(eventData.position);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_isDragging)
            {
                return;
            }

            _isDragging = false;
            DragEnded?.Invoke(eventData.position);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right && TryGetCellAt(eventData.position, out GridPosition cell))
            {
                CellRightClicked?.Invoke(cell);
            }
        }

        private void AddMarkerObjects(int index)
        {
            _unitBodies.Add(CreateSquare($"Unit {index}", UnitSortingOrder));
            _unitLabels.Add(CreateLabel($"Unit {index} Label"));

            SpriteRenderer bar = CreateSquare($"Unit {index} Health", HealthBarSortingOrder);
            bar.color = _healthBarColor;
            _healthBars.Add(bar);

            _unitColors.Add(Color.white);
            _currentCorners.Add(Vector3.zero);
            _targetCorners.Add(Vector3.zero);
            _flashSecondsLeft.Add(0f);
        }

        private void ShowUnit(int index, UnitMarker marker)
        {
            // Shown at once on its tile (no slide): this is the deploy, not the battle.
            Vector3 corner = Layout.CellToWorld(marker.Position);
            _currentCorners[index] = corner;
            _targetCorners[index] = corner;
            _flashSecondsLeft[index] = 0f;

            float size = _cellSize - (2f * _unitInset);
            Color color = marker.Side == BattleSide.Attacker ? _attackerUnitColor : _defenderUnitColor;
            _unitColors[index] = color;

            SpriteRenderer body = _unitBodies[index];
            body.transform.localScale = new Vector3(size, size, 1f);
            body.color = color;
            body.enabled = true;

            TextMeshPro label = _unitLabels[index];
            label.text = marker.Label;
            label.enabled = true;

            // The health bar appears with the first hit, so the deploy stays clean.
            _healthBars[index].enabled = false;

            PlaceMarker(index);
        }

        private void PlaceMarker(int index)
        {
            Vector3 corner = _currentCorners[index];
            _unitBodies[index].transform.position = corner + new Vector3(_unitInset, _unitInset, 0f);
            _unitLabels[index].transform.position = corner + new Vector3(_cellSize / 2f, _cellSize / 2f, 0f);

            // The bar lies along the bottom edge of the square.
            _healthBars[index].transform.position = corner + new Vector3(_unitInset, _unitInset, 0f);
        }

        private Color GetTileColor(GridPosition cell, BattleTileKind kind)
        {
            bool isAlternate = (cell.X + cell.Y) % 2 != 0;
            switch (kind)
            {
                case BattleTileKind.AttackerZone:
                    return isAlternate ? Darken(_attackerZoneColor) : _attackerZoneColor;
                case BattleTileKind.DefenderZone:
                    return isAlternate ? Darken(_defenderZoneColor) : _defenderZoneColor;
                default:
                    return isAlternate ? _alternateFieldTileColor : _fieldTileColor;
            }
        }

        private Color Darken(Color color)
        {
            float factor = 1f - _alternateZoneDarkening;
            return new Color(color.r * factor, color.g * factor, color.b * factor, color.a);
        }

        private SpriteRenderer CreateSquare(string objectName, int sortingOrder)
        {
            var square = new GameObject(objectName);
            square.transform.SetParent(transform, false);
            SpriteRenderer spriteRenderer = square.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = _squareSprite;
            spriteRenderer.sortingOrder = sortingOrder;
            return spriteRenderer;
        }

        private TextMeshPro CreateLabel(string objectName)
        {
            // A sibling of the troop's square, not a child: the square is scaled and would stretch the text.
            var labelObject = new GameObject(objectName);
            labelObject.transform.SetParent(transform, false);
            TextMeshPro label = labelObject.AddComponent<TextMeshPro>();
            label.fontSize = _labelFontSize;
            label.color = _labelColor;
            label.alignment = TextAlignmentOptions.Center;
            label.sortingOrder = LabelSortingOrder;
            label.rectTransform.sizeDelta = new Vector2(_cellSize, _cellSize);
            return label;
        }
    }
}
