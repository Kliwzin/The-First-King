using System;
using UnityEngine;

namespace TheFirstKing.Presentation.Map
{
    /// <summary>
    /// Passive view that switches the screens of the Main scene by turning their container objects on and off.
    /// Use containers (MapScreen, VillageScreen, VillageBoard), never the panels inside them:
    /// the panels are shown and hidden by their own presenters, and switching screens must keep that.
    /// Leave every container active in the scene, so their views wake up when the scene loads.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainScreenView : MonoBehaviour, IMainScreenView
    {
        [Tooltip("Containers of the map screen (MapScreen).")]
        [SerializeField] private GameObject[] _mapObjects = Array.Empty<GameObject>();

        [Tooltip("Containers of the village screen (VillageScreen and the VillageBoard).")]
        [SerializeField] private GameObject[] _villageObjects = Array.Empty<GameObject>();

        public void Show(MainScreen screen)
        {
            SetActive(_mapObjects, nameof(_mapObjects), screen == MainScreen.Map);
            SetActive(_villageObjects, nameof(_villageObjects), screen == MainScreen.Village);
        }

        private void SetActive(GameObject[] objects, string fieldName, bool active)
        {
            for (int i = 0; i < objects.Length; i++)
            {
                // Unity's own null check: an empty Inspector slot is not a plain C# null.
                if (objects[i] == null)
                {
                    throw new InvalidOperationException($"{name}: element {i} of '{fieldName}' is empty.");
                }

                objects[i].SetActive(active);
            }
        }
    }
}
