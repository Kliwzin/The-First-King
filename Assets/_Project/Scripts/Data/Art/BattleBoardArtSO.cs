using UnityEngine;

namespace TheFirstKing.Data.Art
{
    /// <summary>
    /// Art of the battle board that belongs to no troop: the ground of each zone.
    /// The Battle scene's board points to one asset of this type; an empty slot keeps the placeholder colours.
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

        public Sprite AttackerZoneTile => _attackerZoneTile;

        public Sprite FieldTile => _fieldTile;

        public Sprite DefenderZoneTile => _defenderZoneTile;
    }
}
