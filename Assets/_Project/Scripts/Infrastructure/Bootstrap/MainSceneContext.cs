using System;
using TheFirstKing.Presentation.HUD;
using UnityEngine;

namespace TheFirstKing.Infrastructure.Bootstrap
{
    /// <summary>
    /// Entry point of the Main scene: it holds the scene's views so the Composition Root,
    /// which lives in the Bootstrap scene, can reach them. Unity cannot serialize
    /// references between two scenes, so this component is the bridge.
    /// Must sit on a root GameObject of the Main scene.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainSceneContext : MonoBehaviour
    {
        [SerializeField] private ResourceBarView _resourceBarView;
        [SerializeField] private DayPanelView _dayPanelView;

        public IResourceBarView ResourceBar => Require(_resourceBarView, nameof(_resourceBarView));

        public IDayPanelView DayPanel => Require(_dayPanelView, nameof(_dayPanelView));

        private T Require<T>(T reference, string fieldName) where T : UnityEngine.Object
        {
            // Unity's own null check: an empty Inspector slot is not a plain C# null.
            if (reference == null)
            {
                throw new InvalidOperationException($"{name}: field '{fieldName}' is not assigned in the Inspector.");
            }

            return reference;
        }
    }
}
