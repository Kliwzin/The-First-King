using System.Collections.Generic;
using UnityEngine;

namespace TheFirstKing.Tests.EditMode.Presentation
{
    /// <summary>
    /// Test helper: makes small real sprites for the tests that pass art around, and destroys them afterwards
    /// (call <see cref="DestroyAll"/> in the [TearDown]).
    /// </summary>
    internal sealed class TestSprites
    {
        private readonly List<Object> _created = new List<Object>();

        public Sprite Create(string name)
        {
            var texture = new Texture2D(1, 1);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0f), 32f);
            sprite.name = name;
            _created.Add(sprite);
            _created.Add(texture);
            return sprite;
        }

        public void DestroyAll()
        {
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }
    }
}
