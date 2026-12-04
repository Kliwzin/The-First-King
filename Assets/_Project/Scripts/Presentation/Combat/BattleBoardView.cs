using System;
using System.Collections.Generic;
using TheFirstKing.Data.Art;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Common;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Passive view of the battle grid. Each troop is drawn with its sprite, standing on its feet at the bottom of the
    /// tile and playing its standing loop when it has more than one frame (also while it slides), or, while it has no
    /// art, with a placeholder square of its side's colour and a short label. The zones are
    /// drawn with the ground sprites of the <see cref="BattleBoardArtSO"/>, or tinted by zone while a slot is empty;
    /// once the battle starts the presenter paints every tile as field.
    /// During the battle the troops slide between tiles, ranged troops send a projectile, hit troops flash and
    /// show a health bar, and dead troops vanish (in a spark, when there is art for it). The GameObject's position is the bottom-left corner of the grid.
    /// </summary>
    /// <remarks>
    /// The BoxCollider2D covers the grid so the EventSystem reports pointer input over it
    /// (drag a troop, right-click) through the Physics 2D Raycaster on the battle camera.
    /// Drags that start in the UI (the reserve) end in screen positions, so the view also converts
    /// screen positions into cells with the battle camera.
    /// The standing loop runs on one clock for the whole board; each troop starts at its own point of the loop
    /// (<see cref="FrameTimeline.LoopStartSeconds"/>), so the army does not move in step. Its speed comes from the
    /// <see cref="BattleBoardArtSO"/>; without that asset the troops show their first frame only.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class BattleBoardView : MonoBehaviour, IBattleBoardView, IBattleBoardPointer, IBattleReplayView,
        IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        // Drawing order inside the board: zone ground at the back, the tiles (or the faint checker over the ground),
        // troops, their labels and health bars, and the drop highlight on top.
        private const int ZoneGroundSortingOrder = -1;
        private const int TileSortingOrder = 0;
        private const int UnitSortingOrder = 1;
        private const int LabelSortingOrder = 2;
        private const int HealthBarSortingOrder = 2;
        private const int DropTargetSortingOrder = 3;
        private const int EffectSortingOrder = 4;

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

        [Header("Art")]
        [Tooltip("Ground sprites of the zones (an empty slot = the placeholder colours above) and the speed of the troops' " +
                 "standing loop. Empty = placeholder colours and troops standing on their first frame.")]
        [SerializeField] private BattleBoardArtSO _art;

        [Tooltip("Darkness of every other tile over the ground art, to keep the grid readable (0 = no checker).")]
        [SerializeField, Range(0f, 1f)] private float _artCheckerAlpha = 0.1f;

        [Tooltip("Tint of a troop sprite when it is hit. White does not show on a sprite (it multiplies the colours).")]
        [SerializeField] private Color _spriteHitFlashColor = new Color(1f, 0.45f, 0.45f);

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
        private readonly Dictionary<BattleTileKind, SpriteRenderer> _zoneGrounds = new Dictionary<BattleTileKind, SpriteRenderer>();
        private readonly Dictionary<BattleTileKind, (GridPosition Min, GridPosition Max)> _zoneBounds =
            new Dictionary<BattleTileKind, (GridPosition Min, GridPosition Max)>();
        // One entry per troop marker, by index (parallel lists).
        private readonly List<SpriteRenderer> _unitBodies = new List<SpriteRenderer>();
        private readonly List<TextMeshPro> _unitLabels = new List<TextMeshPro>();
        private readonly List<SpriteRenderer> _healthBars = new List<SpriteRenderer>();
        private readonly List<Color> _unitColors = new List<Color>();
        private readonly List<bool> _unitHasSprite = new List<bool>();
        private readonly List<Vector3> _currentCorners = new List<Vector3>();
        private readonly List<Vector3> _targetCorners = new List<Vector3>();
        private readonly List<float> _flashSecondsLeft = new List<float>();
        private readonly List<IReadOnlyList<Sprite>> _unitFrames = new List<IReadOnlyList<Sprite>>();
        private readonly List<float> _unitLoopStarts = new List<float>();

        // Effects are pooled: a finished projectile or spark is hidden and reused by the next one.
        private readonly List<SpriteRenderer> _shots = new List<SpriteRenderer>();
        private readonly List<Vector3> _shotFrom = new List<Vector3>();
        private readonly List<Vector3> _shotTo = new List<Vector3>();
        private readonly List<float> _shotSeconds = new List<float>();
        private readonly List<ShotKind> _shotKinds = new List<ShotKind>();
        private readonly List<SpriteRenderer> _sparks = new List<SpriteRenderer>();
        private readonly List<float> _sparkSeconds = new List<float>();
        private readonly List<Sprite> _sparkFrames = new List<Sprite>();

        private BoxCollider2D _pointerArea;
        private Sprite _squareSprite;
        private SpriteRenderer _dropTarget;
        private int _width;
        private int _height;
        private bool _isDragging;
        private float _animationSeconds;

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

            if (_art != null)
            {
                foreach (Sprite frame in _art.DeathSparkFrames)
                {
                    // Unity's own null check: an empty Inspector slot is not a plain C# null.
                    if (frame != null)
                    {
                        _sparkFrames.Add(frame);
                    }
                }
            }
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

            // A new drawing of the tiles (the battle after the deploy): each zone's ground is laid out again
            // from the tiles that follow, and a zone with no tile left stays hidden.
            _zoneBounds.Clear();
            foreach (SpriteRenderer ground in _zoneGrounds.Values)
            {
                ground.enabled = false;
            }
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

            Sprite ground = GetGroundSprite(kind);
            if (ground == null)
            {
                tile.color = GetTileColor(cell, kind);
                return;
            }

            // The ground art is drawn once per zone; the tile itself only darkens every other cell a little.
            tile.color = (cell.X + cell.Y) % 2 != 0 ? new Color(0f, 0f, 0f, _artCheckerAlpha) : Color.clear;
            ShowZoneGround(kind, cell, ground);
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

        public void ShowShot(int attackerIndex, int targetIndex, ShotKind kind)
        {
            Sprite sprite = ShotSprite(kind);
            if (sprite == null)
            {
                return;
            }

            // From the middle of the shooter's tile to the middle of the target's.
            Vector3 from = TileCentre(attackerIndex);
            Vector3 to = TileCentre(targetIndex);
            int shot = FreeEffect(_shots, "Shot");
            if (shot == _shotFrom.Count)
            {
                _shotFrom.Add(from);
                _shotTo.Add(to);
                _shotSeconds.Add(0f);
                _shotKinds.Add(kind);
            }

            _shotFrom[shot] = from;
            _shotTo[shot] = to;
            _shotSeconds[shot] = 0f;
            _shotKinds[shot] = kind;
            SpriteRenderer renderer = _shots[shot];
            renderer.sprite = sprite;
            renderer.transform.position = from;

            // An arrow points at its target; a stone is drawn as it is (T120).
            float degrees = kind == ShotKind.Arrow ? Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg : 0f;
            renderer.transform.rotation = Quaternion.Euler(0f, 0f, degrees);
            renderer.enabled = true;
        }

        public void ShowHit(int index, float healthFraction)
        {
            _flashSecondsLeft[index] = _hitFlashSeconds;
            _unitBodies[index].color = _unitHasSprite[index] ? _spriteHitFlashColor : _hitFlashColor;

            SpriteRenderer bar = _healthBars[index];
            float fullWidth = _cellSize - (2f * _unitInset);
            bar.transform.localScale = new Vector3(fullWidth * Mathf.Clamp01(healthFraction), _healthBarHeight, 1f);
            bar.enabled = true;
        }

        public void RemoveUnit(int index)
        {
            ShowSpark(index);
            _unitBodies[index].enabled = false;
            _unitLabels[index].enabled = false;
            _healthBars[index].enabled = false;
            _flashSecondsLeft[index] = 0f;
        }

        private void Update()
        {
            // Animation only: where each troop is and what happens is decided by the simulation.
            float deltaSeconds = Time.deltaTime;
            _animationSeconds += deltaSeconds;
            for (int i = 0; i < _unitBodies.Count; i++)
            {
                if (!_unitBodies[i].enabled)
                {
                    continue;
                }

                ShowIdleFrame(i);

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

            AnimateShots(deltaSeconds);
            AnimateSparks(deltaSeconds);
        }

        private void ShowSpark(int index)
        {
            if (_sparkFrames.Count == 0)
            {
                return;
            }

            int spark = FreeEffect(_sparks, "Spark");
            if (spark == _sparkSeconds.Count)
            {
                _sparkSeconds.Add(0f);
            }

            _sparkSeconds[spark] = 0f;
            SpriteRenderer renderer = _sparks[spark];
            renderer.sprite = _sparkFrames[0];
            renderer.transform.position = TileCentre(index);
            renderer.enabled = true;
        }

        private void AnimateShots(float deltaSeconds)
        {
            for (int i = 0; i < _shots.Count; i++)
            {
                if (!_shots[i].enabled)
                {
                    continue;
                }

                _shotSeconds[i] += deltaSeconds;
                bool isStone = _shotKinds[i] == ShotKind.Stone;
                float progress = _shotSeconds[i] / (isStone ? _art.StoneShotSeconds : _art.ShotSeconds);
                if (progress >= 1f)
                {
                    _shots[i].enabled = false;
                    continue;
                }

                Vector3 position = Vector3.Lerp(_shotFrom[i], _shotTo[i], progress);
                if (isStone)
                {
                    // A parabola over the straight line: 0 at both ends, the full height halfway.
                    position.y += 4f * _art.StoneArcHeight * _cellSize * progress * (1f - progress);
                }

                _shots[i].transform.position = position;
            }
        }

        private Sprite ShotSprite(ShotKind kind)
        {
            if (_art == null)
            {
                return null;
            }

            Sprite sprite = kind == ShotKind.Stone ? _art.StoneShotSprite : _art.ShotSprite;

            // A slot left empty in the Inspector is not a C# null (T91): the Unity comparison catches it.
            return sprite == null ? null : sprite;
        }

        private void AnimateSparks(float deltaSeconds)
        {
            for (int i = 0; i < _sparks.Count; i++)
            {
                if (!_sparks[i].enabled)
                {
                    continue;
                }

                _sparkSeconds[i] += deltaSeconds;
                if (!FrameTimeline.TryGetOnceFrame(_sparkSeconds[i], _art.DeathSparkFrameSeconds, _sparkFrames.Count, out int frame))
                {
                    _sparks[i].enabled = false;
                    continue;
                }

                _sparks[i].sprite = _sparkFrames[frame];
            }
        }

        private int FreeEffect(List<SpriteRenderer> pool, string objectName)
        {
            for (int i = 0; i < pool.Count; i++)
            {
                if (!pool[i].enabled)
                {
                    return i;
                }
            }

            SpriteRenderer renderer = CreateSquare($"{objectName} {pool.Count}", EffectSortingOrder);
            renderer.enabled = false;
            pool.Add(renderer);
            return pool.Count - 1;
        }

        private Vector3 TileCentre(int index)
        {
            // Where the troop is drawn now (it may be sliding), at the middle of its tile.
            return _currentCorners[index] + new Vector3(_cellSize / 2f, _cellSize / 2f, 0f);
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
            _unitHasSprite.Add(false);
            _unitFrames.Add(Array.Empty<Sprite>());
            _unitLoopStarts.Add(0f);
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

            // The same objects serve a troop with art and one without (markers are reused by index).
            SpriteRenderer body = _unitBodies[index];
            TextMeshPro label = _unitLabels[index];
            _unitHasSprite[index] = marker.HasSprite;
            if (marker.HasSprite)
            {
                // Native size (32 px at 32 PPU = one tile), untinted; the drawing itself tells the sides apart.
                // Every frame has its pivot at the feet, so changing frames never moves the troop.
                _unitFrames[index] = marker.IdleFrames;
                _unitLoopStarts[index] = IsAnimated(index)
                    ? FrameTimeline.LoopStartSeconds(index, _art.IdleFrameSeconds, marker.IdleFrames.Count)
                    : 0f;
                body.sprite = marker.Sprite;
                ShowIdleFrame(index);
                body.flipX = marker.FlipX;
                body.transform.localScale = Vector3.one;
                _unitColors[index] = Color.white;
                label.enabled = false;
            }
            else
            {
                float size = _cellSize - (2f * _unitInset);
                _unitFrames[index] = Array.Empty<Sprite>();
                body.sprite = _squareSprite;
                body.flipX = false;
                body.transform.localScale = new Vector3(size, size, 1f);
                _unitColors[index] = marker.Side == BattleSide.Attacker ? _attackerUnitColor : _defenderUnitColor;
                label.text = marker.Label;
                label.enabled = true;
            }

            body.color = _unitColors[index];
            body.enabled = true;

            // The health bar appears with the first hit, so the deploy stays clean.
            _healthBars[index].enabled = false;

            PlaceMarker(index);
        }

        private bool IsAnimated(int index)
        {
            return _unitFrames[index].Count > 1 && _art != null;
        }

        private void ShowIdleFrame(int index)
        {
            if (!IsAnimated(index))
            {
                return;
            }

            IReadOnlyList<Sprite> frames = _unitFrames[index];
            int frame = FrameTimeline.LoopFrame(_animationSeconds + _unitLoopStarts[index], _art.IdleFrameSeconds, frames.Count);
            SpriteRenderer body = _unitBodies[index];
            if (!ReferenceEquals(body.sprite, frames[frame]))
            {
                body.sprite = frames[frame];
            }
        }

        private void PlaceMarker(int index)
        {
            Vector3 corner = _currentCorners[index];

            // A sprite stands on its pivot (its feet) at the middle of the tile's bottom edge;
            // the placeholder square starts at its corner, inside the margin.
            _unitBodies[index].transform.position = _unitHasSprite[index]
                ? corner + new Vector3(_cellSize / 2f, 0f, 0f)
                : corner + new Vector3(_unitInset, _unitInset, 0f);
            _unitLabels[index].transform.position = corner + new Vector3(_cellSize / 2f, _cellSize / 2f, 0f);

            // The bar lies along the bottom edge of the square.
            _healthBars[index].transform.position = corner + new Vector3(_unitInset, _unitInset, 0f);
        }

        private Sprite GetGroundSprite(BattleTileKind kind)
        {
            if (_art == null)
            {
                return null;
            }

            switch (kind)
            {
                case BattleTileKind.AttackerZone:
                    return _art.AttackerZoneTile;
                case BattleTileKind.DefenderZone:
                    return _art.DefenderZoneTile;
                default:
                    return _art.FieldTile;
            }
        }

        private void ShowZoneGround(BattleTileKind kind, GridPosition cell, Sprite ground)
        {
            // The zone's rectangle grows with each of its tiles; one tiled sprite covers it, so the art repeats
            // seamlessly whatever its size (a 32 px tile or a bigger piece).
            (GridPosition Min, GridPosition Max) bounds = _zoneBounds.TryGetValue(kind, out var known)
                ? (new GridPosition(Math.Min(known.Min.X, cell.X), Math.Min(known.Min.Y, cell.Y)),
                   new GridPosition(Math.Max(known.Max.X, cell.X), Math.Max(known.Max.Y, cell.Y)))
                : (cell, cell);
            _zoneBounds[kind] = bounds;

            if (!_zoneGrounds.TryGetValue(kind, out SpriteRenderer renderer))
            {
                renderer = CreateSquare($"Ground {kind}", ZoneGroundSortingOrder);
                _zoneGrounds.Add(kind, renderer);
            }

            renderer.enabled = true;

            var size = new Vector2(
                (bounds.Max.X - bounds.Min.X + 1) * _cellSize,
                (bounds.Max.Y - bounds.Min.Y + 1) * _cellSize);
            TiledSprite.Cover(renderer, ground, Layout.CellToWorld(bounds.Min), size);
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
