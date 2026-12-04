using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace TheFirstKing.Data.Art
{
    /// <summary>
    /// Art of the battle board that belongs to no troop: the ground of each zone, the speed of the troops'
    /// standing loop, the projectile of the shots and the spark of a troop that dies. The Battle scene's board points to one asset of this type; an empty slot keeps the placeholder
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

        [Header("Effects")]
        [Tooltip("Projectile of a single-target ranged shot (archers, crossbowmen), " +
                 "drawn at its own size and turned towards the target. Draw it pointing right. Empty = no projectile.")]
        [SerializeField] private Sprite _shotSprite;

        [Tooltip("How long a projectile takes to reach its target, in seconds.")]
        [SerializeField, Min(0.05f)] private float _shotSeconds = 0.2f;

        [Tooltip("Projectile of an area shot (the siege engine), drawn at its own size, not turned, flying in an arc to the main " +
                 "target. Empty = no projectile for area shots.")]
        [SerializeField] private Sprite _stoneShotSprite;

        [Tooltip("How long the stone takes to land, in seconds. Keep it equal to Area Impact Delay in the Audio Library, " +
                 "so the impact is heard when the stone lands.")]
        [SerializeField, Min(0.05f)] private float _stoneShotSeconds = 0.35f;

        [Tooltip("How high the stone's arc goes above the straight line, in tiles.")]
        [SerializeField, Min(0f)] private float _stoneArcHeight = 1.5f;

        [Tooltip("Frames of the spark shown where a troop dies, in order, played once. Empty = no spark (the troop just vanishes). " +
                 "Hits are shown by the flash alone.")]
        [FormerlySerializedAs("_hitSparkFrames")]
        [SerializeField] private Sprite[] _deathSparkFrames = new Sprite[0];

        [Tooltip("How long each frame of the death spark stays on the screen, in seconds.")]
        [FormerlySerializedAs("_hitSparkFrameSeconds")]
        [SerializeField, Min(0.02f)] private float _deathSparkFrameSeconds = 0.08f;

        public Sprite AttackerZoneTile => _attackerZoneTile;

        public Sprite FieldTile => _fieldTile;

        public Sprite DefenderZoneTile => _defenderZoneTile;

        /// <summary>Seconds each frame of a troop's standing loop stays on the screen.</summary>
        public float IdleFrameSeconds => _idleFrameSeconds;

        public Sprite ShotSprite => _shotSprite;

        /// <summary>Seconds a projectile takes to reach its target.</summary>
        public float ShotSeconds => _shotSeconds;

        /// <summary>The death spark's frames, in order. Empty slots are dropped by the view.</summary>
        public Sprite StoneShotSprite => _stoneShotSprite;

        public float StoneShotSeconds => _stoneShotSeconds;

        public float StoneArcHeight => _stoneArcHeight;

        public IReadOnlyList<Sprite> DeathSparkFrames => _deathSparkFrames;

        public float DeathSparkFrameSeconds => _deathSparkFrameSeconds;
    }
}
