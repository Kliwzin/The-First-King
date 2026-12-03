using UnityEngine;

namespace TheFirstKing.Data.Art
{
    /// <summary>
    /// Art of the screens' interface that belongs to no content asset: the resource icons of the HUD and the logo of
    /// the main menu. The HUD's resource bar and the main menu point to one asset of this type; an empty slot keeps
    /// the text (the resource's name, the menu title).
    /// </summary>
    /// <remarks>
    /// Icons are drawn at their own size (1 pixel = 1 reference pixel of the 640×360 screen); the logo is drawn at
    /// a whole multiple of its size (<see cref="LogoScale"/>), never at a fraction, so its pixels stay square.
    /// </remarks>
    [CreateAssetMenu(fileName = "UiArt", menuName = "The First King/Art/UI Art")]
    public sealed class UiArtSO : ScriptableObject
    {
        [Header("Resource icons (empty = the resource's name in the text)")]
        [SerializeField] private Sprite _woodIcon;
        [SerializeField] private Sprite _stoneIcon;
        [SerializeField] private Sprite _foodIcon;
        [SerializeField] private Sprite _goldIcon;

        [Header("Main menu")]
        [Tooltip("The game's logo, shown in place of the title text. Empty = the title text.")]
        [SerializeField] private Sprite _logo;

        [Tooltip("How many times bigger the logo is drawn (whole numbers only, so the pixels stay square).")]
        [SerializeField, Min(1)] private int _logoScale = 3;

        public Sprite WoodIcon => _woodIcon;

        public Sprite StoneIcon => _stoneIcon;

        public Sprite FoodIcon => _foodIcon;

        public Sprite GoldIcon => _goldIcon;

        public Sprite Logo => _logo;

        public int LogoScale => _logoScale;
    }
}
