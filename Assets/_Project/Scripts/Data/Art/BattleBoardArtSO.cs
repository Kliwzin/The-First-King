using UnityEngine;

namespace TheFirstKing.Data.Art
{
    /// <summary>
    /// Art of the battle board that belongs to no troop: the ground of each zone and the speed of the troops'
    /// standing loop. The Battle scene's board points to one asset of this type; an empty slot keeps the placeholder
    /// colours.
    /// </summary>
    /// <remarks>
    /// Each sprite is repeated (tiled) over its whole zone, so it can be one 32×32 tile or a bigger seamless piece.
    /// Import it with Mesh Type = Full Rect, or Unity warns that the tiling may look wrong.
    /// </remarks>
    [CreateAssetMenu(fileName = "BattleBoardArt", menuName = "The First King/Art/Battle Board Art")]
    public sealed class BattleBoardArtSO : ScriptableObject
    {
        [Tooltip("Ground of the player's deploy zone (left columns). Empty = placeholder colour.")]
        [SerializeField] private Sprite _attackerZoneTile;

        [Tooltip("Ground between the two zones. Empty = placeholder colour.")]
        [SerializeField] private Sprite _fieldTile;

        [Tooltip("Ground of the garrison's zone (right columns). Empty = placeholder colour.")]
        [SerializeField] private Sprite _defenderZoneTile;

        // The frames of each troop are in its asset (Battle Idle Frames); only the speed is shared by the board.
        [Header("Animation")]
        [Tooltip("How long each frame of a troop's standing loop stays on the screen, in seconds (0.5 = two frames a second).")]
        [SerializeField, Min(0.05f)] private float _idleFrameSeconds = 0.5f;

        public Sprite AttackerZoneTile => _attackerZoneTile;

        public Sprite FieldTile => _fieldTile;

        public Sprite DefenderZoneTile => _defenderZoneTile;

        /// <summary>Seconds each frame of a troop's standing loop stays on the screen.</summary>
        public float IdleFrameSeconds => _idleFrameSeconds;
    }
}
