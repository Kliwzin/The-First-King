using UnityEngine;

namespace TheFirstKing.Presentation.Common
{
    /// <summary>
    /// Covers a rectangle of the world with a sprite repeated at its own pixel size (ground of the village
    /// and of the battle zones), so the art is never stretched whatever the size of the area.
    /// </summary>
    public static class TiledSprite
    {
        /// <summary>
        /// Turns <paramref name="renderer"/> into a tiled sprite that covers the rectangle.
        /// </summary>
        /// <param name="renderer">The renderer; its scale is set back to 1.</param>
        /// <param name="sprite">The ground; import it with Mesh Type = Full Rect.</param>
        /// <param name="bottomLeft">World position of the rectangle's bottom-left corner.</param>
        /// <param name="size">Size of the rectangle in world units.</param>
        public static void Cover(SpriteRenderer renderer, Sprite sprite, Vector3 bottomLeft, Vector2 size)
        {
            renderer.sprite = sprite;
            renderer.drawMode = SpriteDrawMode.Tiled;

            // Switching to Tiled makes Unity scale the transform by the sprite's size (a 64 px ground = 2×2):
            // the size alone must say how much is covered.
            renderer.transform.localScale = Vector3.one;
            renderer.size = size;

            // A tiled sprite is laid out around its pivot, so the corner is moved by the pivot's share of the size.
            var pivot = new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height);
            renderer.transform.position = bottomLeft + new Vector3(size.x * pivot.x, size.y * pivot.y, 0f);
        }
    }
}
