using System.Collections.Generic;
using UnityEngine;

namespace TheFirstKing.Data.Art
{
    /// <summary>
    /// Art of the map screen: the picture of Portugal, one marker per kind of region, the frame shown around the
    /// region under the pointer and the little hop of the regions the player can attack. The Main scene's region map
    /// points to one asset of this type; without a map picture the map keeps its placeholder buttons.
    /// </summary>
    /// <remarks>
    /// Everything is drawn at its own size times Map Scale (1 = 1 pixel of the picture is 1 pixel of the 640×360
    /// reference screen); markers, hover frame and click areas grow with the picture, the hover name does not. Where each region stands on the picture is not here: it is in each region asset (Map Pixel), written
    /// by the art tool from RegionArt.csv. Each marker has an anchor: the pixel of the marker that stands exactly on
    /// the region (the foot of a flag's pole), counted from the bottom-left corner of the marker.
    /// </remarks>
    [CreateAssetMenu(fileName = "MapArt", menuName = "The First King/Art/Map Art")]
    public sealed class MapArtSO : ScriptableObject
    {
        [Header("Map")]
        [Tooltip("The picture of Portugal, drawn at its own size in the middle of the map area. Empty = placeholder buttons.")]
        [SerializeField] private Sprite _mapImage;

        [Tooltip("Size of the picture on the screen. 1 = its own size; 1.5 = each pixel of the picture becomes 3 screen " +
                 "pixels in the 1280×720 window (still square). Markers, hover frame and click areas grow with it.")]
        [SerializeField, Min(1f)] private float _mapScale = 1f;

        [Header("Markers (anchor = pixel of the marker on the region, from its bottom-left corner)")]
        [Tooltip("Marker of the region with the village (Guimarães). Clicking it opens the village.")]
        [SerializeField] private Sprite _villageMarker;

        [SerializeField] private Vector2Int _villageMarkerAnchor;

        [Tooltip("Marker of the other regions the player owns.")]
        [SerializeField] private Sprite _ownedMarker;

        [SerializeField] private Vector2Int _ownedMarkerAnchor;

        [Tooltip("Marker of the enemy regions the player can attack now.")]
        [SerializeField] private Sprite _attackableMarker;

        [SerializeField] private Vector2Int _attackableMarkerAnchor;

        [Tooltip("Marker of the enemy regions the player cannot attack yet.")]
        [SerializeField] private Sprite _lockedMarker;

        [SerializeField] private Vector2Int _lockedMarkerAnchor;

        [Header("Pointer")]
        [Tooltip("Size of the area around each marker that answers the mouse, in reference pixels (bigger than the marker, so it is easy to hit).")]
        [SerializeField] private Vector2Int _clickArea = new Vector2Int(20, 20);

        [Tooltip("Frames of the frame drawn around the region under the pointer, in order (one = still). Empty = no frame, only the name.")]
        [SerializeField] private Sprite[] _hoverFrames = new Sprite[0];

        [Tooltip("How long each frame of the hover frame stays on the screen, in seconds.")]
        [SerializeField, Min(0.05f)] private float _hoverFrameSeconds = 0.4f;

        [Header("Attackable regions")]
        [Tooltip("How many pixels the markers of the attackable regions hop, so the player sees where to go. 0 = still.")]
        [SerializeField, Min(0)] private int _attackableHopPixels = 1;

        [Tooltip("How long the marker stays up and then down, in seconds.")]
        [SerializeField, Min(0.05f)] private float _attackableHopSeconds = 0.5f;

        public Sprite MapImage => _mapImage;

        public float MapScale => _mapScale;

        public Sprite VillageMarker => _villageMarker;

        public Vector2Int VillageMarkerAnchor => _villageMarkerAnchor;

        public Sprite OwnedMarker => _ownedMarker;

        public Vector2Int OwnedMarkerAnchor => _ownedMarkerAnchor;

        public Sprite AttackableMarker => _attackableMarker;

        public Vector2Int AttackableMarkerAnchor => _attackableMarkerAnchor;

        public Sprite LockedMarker => _lockedMarker;

        public Vector2Int LockedMarkerAnchor => _lockedMarkerAnchor;

        public Vector2Int ClickArea => _clickArea;

        /// <summary>The hover frame's frames, in order. Empty slots are dropped by the view.</summary>
        public IReadOnlyList<Sprite> HoverFrames => _hoverFrames;

        public float HoverFrameSeconds => _hoverFrameSeconds;

        public int AttackableHopPixels => _attackableHopPixels;

        public float AttackableHopSeconds => _attackableHopSeconds;
    }
}
