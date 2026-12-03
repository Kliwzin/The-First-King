using System;
using UnityEngine;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// The arithmetic of drawing markers on the map picture, pixel for pixel (1 pixel of the picture = 1 reference
    /// pixel of the screen, never scaled). Pure, so it is tested without the screen.
    /// </summary>
    /// <remarks>
    /// The picture is drawn centred; a region is one of its pixels, counted from its top-left corner (as an image
    /// editor shows it). A marker is placed so that its anchor pixel (counted from its bottom-left corner) covers the
    /// region's pixel exactly, so the marker's pixels line up with the picture's.
    /// </remarks>
    public static class MapPixelLayout
    {
        /// <summary>
        /// Centre of a pixel of the picture, in reference pixels from the centre of the picture (Y up).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the picture is empty or the pixel is outside it.</exception>
        public static Vector2 PixelCentre(Vector2Int pictureSize, Vector2Int pixel)
        {
            RequireSize(pictureSize, nameof(pictureSize));
            if (pixel.x < 0 || pixel.y < 0 || pixel.x >= pictureSize.x || pixel.y >= pictureSize.y)
            {
                throw new ArgumentOutOfRangeException(nameof(pixel), pixel, $"The pixel is outside the {pictureSize.x}×{pictureSize.y} picture.");
            }

            return new Vector2(
                pixel.x + 0.5f - (pictureSize.x / 2f),
                (pictureSize.y / 2f) - (pixel.y + 0.5f));
        }

        /// <summary>
        /// How far the centre of a marker is from the centre of its anchor pixel, in reference pixels (Y up).
        /// Adding it to the region's pixel centre gives the centre of the marker.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the marker is empty or the anchor is outside it.</exception>
        public static Vector2 AnchorToCentre(Vector2Int markerSize, Vector2Int anchor)
        {
            RequireSize(markerSize, nameof(markerSize));
            if (anchor.x < 0 || anchor.y < 0 || anchor.x >= markerSize.x || anchor.y >= markerSize.y)
            {
                throw new ArgumentOutOfRangeException(nameof(anchor), anchor, $"The anchor is outside the {markerSize.x}×{markerSize.y} marker.");
            }

            return new Vector2(
                (markerSize.x / 2f) - (anchor.x + 0.5f),
                (markerSize.y / 2f) - (anchor.y + 0.5f));
        }

        private static void RequireSize(Vector2Int size, string name)
        {
            if (size.x < 1 || size.y < 1)
            {
                throw new ArgumentOutOfRangeException(name, size, "A picture needs at least one pixel.");
            }
        }
    }
}
