using System;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.HUD;
using TheFirstKing.Presentation.Village;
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
        [Header("HUD")]
        [SerializeField] private ResourceBarView _resourceBarView;
        [SerializeField] private DayPanelView _dayPanelView;

        [Header("Village")]
        [SerializeField] private VillageBoardView _villageBoardView;
        [SerializeField] private OptionListView _buildMenuView;
        [SerializeField] private BuildingPanelView _buildingPanelView;
        [SerializeField] private TrainingPanelView _trainingPanelView;
        [SerializeField] private OptionListView _trainingOptionsView;

        public IResourceBarView ResourceBar => Require(_resourceBarView, nameof(_resourceBarView));

        public IDayPanelView DayPanel => Require(_dayPanelView, nameof(_dayPanelView));

        public IVillageBoardView VillageBoard => Require(_villageBoardView, nameof(_villageBoardView));

        public IVillagePointer VillagePointer => Require(_villageBoardView, nameof(_villageBoardView));

        public IPlacementGhostView PlacementGhost => Require(_villageBoardView, nameof(_villageBoardView));

        public IOptionListView BuildMenu => Require(_buildMenuView, nameof(_buildMenuView));

        public IBuildingPanelView BuildingPanel => Require(_buildingPanelView, nameof(_buildingPanelView));

        public ITrainingPanelView TrainingPanel => Require(_trainingPanelView, nameof(_trainingPanelView));

        public IOptionListView TrainingOptions => Require(_trainingOptionsView, nameof(_trainingOptionsView));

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
