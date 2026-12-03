using UnityEngine;

namespace TheFirstKing.Data.Art
{
    /// <summary>
    /// Art of the village grid that belongs to no building: the ground and the speed of the buildings' animations.
    /// The Main scene's village board points to one asset of this type; an empty slot keeps the placeholder colours.
    /// </summary>
    /// <remarks>
    /// The sprite is repeated (tiled) over the whole grid, so it can be one 32×32 tile or a bigger seamless piece.
    /// Import it with Mesh Type = Full Rect, or Unity warns that the tiling may look wrong.
    /// </remarks>
    [CreateAssetMenu(fileName = "VillageBoardArt", menuName = "The First King/Art/Village Board Art")]
    public sealed class VillageBoardArtSO : ScriptableObject
    {
        [Tooltip("Ground of the village grid. Empty = placeholder colours.")]
        [SerializeField] private Sprite _groundTile;

        // The frames of each building are in its asset (Levels → Frames); only the speed is shared by the board.
        [Header("Animation")]
        [Tooltip("How long each frame of a building's standing loop stays on the screen, in seconds.")]
        [SerializeField, Min(0.05f)] private float _idleFrameSeconds = 0.5f;

        [Tooltip("How long each frame of a building's collection (played once when the day passes) stays on the screen, in seconds.")]
        [SerializeField, Min(0.05f)] private float _collectFrameSeconds = 0.2f;

        public Sprite GroundTile => _groundTile;

        /// <summary>Seconds each frame of a building's standing loop stays on the screen.</summary>
        public float IdleFrameSeconds => _idleFrameSeconds;

        /// <summary>Seconds each frame of a building's collection stays on the screen.</summary>
        public float CollectFrameSeconds => _collectFrameSeconds;
    }
}
