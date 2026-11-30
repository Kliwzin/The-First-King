using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheFirstKing.Infrastructure.Bootstrap
{
    /// <summary>
    /// Loads and unloads scenes next to Bootstrap, and finds the entry point of a scene among its root objects.
    /// Shared by the Composition Root (Main) and the battle flow (Battle).
    /// </summary>
    internal static class AdditiveScenes
    {
        /// <summary>Loads a scene next to the open ones. Does nothing if it is already open (loaded by hand in the editor).</summary>
        public static IEnumerator Load(string sceneName)
        {
            if (SceneManager.GetSceneByName(sceneName).isLoaded)
            {
                yield break;
            }

            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }

        /// <summary>Closes a scene opened with <see cref="Load"/>. Does nothing if it is not open.</summary>
        public static IEnumerator Unload(string sceneName)
        {
            if (!SceneManager.GetSceneByName(sceneName).isLoaded)
            {
                yield break;
            }

            yield return SceneManager.UnloadSceneAsync(sceneName);
        }

        /// <summary>
        /// Finds the component on a root object of the scene. Looks only at the scene's roots: no global search.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when no root object has the component.</exception>
        public static T FindRoot<T>(Scene scene) where T : MonoBehaviour
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.TryGetComponent(out T context))
                {
                    return context;
                }
            }

            throw new InvalidOperationException($"Scene '{scene.name}' has no root GameObject with a {typeof(T).Name}.");
        }
    }
}
