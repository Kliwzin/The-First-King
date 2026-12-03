using UnityEngine;

namespace TheFirstKing.Data.Art
{
    /// <summary>
    /// Art of the village grid that belongs to no building: the ground.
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

        public Sprite GroundTile => _groundTile;
    }
}
