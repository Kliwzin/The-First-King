using System;
using System.Collections.Generic;
using TheFirstKing.Presentation.Audio;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Game;
using TheFirstKing.Presentation.HUD;
using TheFirstKing.Presentation.Map;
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

        [Tooltip("The enemy growth countdown, under the day panel.")]
        [SerializeField] private TextView _enemyGrowthText;

        [Tooltip("The end of the game panel, near the end of the HUD, so it covers the screens.")]
        [SerializeField] private GameOverView _gameOverView;

        [Tooltip("The main menu panel: the last child of the HUD, so it covers everything when the game starts.")]
        [SerializeField] private MainMenuView _mainMenuView;

        [Tooltip("The sound on/off button, in the HUD's top bar.")]
        [SerializeField] private SoundToggleView _soundToggleView;

        [Header("Screens")]
        [Tooltip("Switches between the map and the village. Sits on this same [MainScene] object.")]
        [SerializeField] private MainScreenView _mainScreenView;

        [Header("Map")]
        [SerializeField] private RegionMapView _regionMapView;
        [SerializeField] private RegionPanelView _regionPanelView;

        [Header("Village")]
        [Tooltip("The \"Mapa\" button of the village screen.")]
        [SerializeField] private ActionButtonView _mapButton;

        [SerializeField] private VillageBoardView _villageBoardView;
        [SerializeField] private OptionListView _buildMenuView;
        [SerializeField] private BuildingPanelView _buildingPanelView;
        [SerializeField] private TrainingPanelView _trainingPanelView;
        [SerializeField] private OptionListView _trainingOptionsView;

        private readonly List<GameObject> _hiddenRoots = new List<GameObject>();

        public IResourceBarView ResourceBar => Require(_resourceBarView, nameof(_resourceBarView));

        public IDayPanelView DayPanel => Require(_dayPanelView, nameof(_dayPanelView));

        public ITextView EnemyGrowth => Require(_enemyGrowthText, nameof(_enemyGrowthText));

        public IGameOverView GameOver => Require(_gameOverView, nameof(_gameOverView));

        public IMainMenuView MainMenu => Require(_mainMenuView, nameof(_mainMenuView));

        public ISoundToggleView SoundToggle => Require(_soundToggleView, nameof(_soundToggleView));

        public IMainScreenView Screens => Require(_mainScreenView, nameof(_mainScreenView));

        public IRegionMapView RegionMap => Require(_regionMapView, nameof(_regionMapView));

        public IRegionPanelView RegionPanel => Require(_regionPanelView, nameof(_regionPanelView));

        public IActionButtonView MapButton => Require(_mapButton, nameof(_mapButton));

        public IVillageBoardView VillageBoard => Require(_villageBoardView, nameof(_villageBoardView));

        public IVillagePointer VillagePointer => Require(_villageBoardView, nameof(_villageBoardView));

        public IPlacementGhostView PlacementGhost => Require(_villageBoardView, nameof(_villageBoardView));

        public IOptionListView BuildMenu => Require(_buildMenuView, nameof(_buildMenuView));

        public IBuildingPanelView BuildingPanel => Require(_buildingPanelView, nameof(_buildingPanelView));

        public ITrainingPanelView TrainingPanel => Require(_trainingPanelView, nameof(_trainingPanelView));

        public IOptionListView TrainingOptions => Require(_trainingOptionsView, nameof(_trainingOptionsView));

        /// <summary>
        /// Hides the whole scene (camera, HUD, village board) while another scene is on screen, keeping this
        /// object active, and later shows it again exactly as it was. Hiding only the camera is not enough:
        /// the HUD canvas is Screen Space – Overlay and would still be drawn, and the village board would still
        /// take clicks. Only the roots that were active come back, so a screen hidden by <see cref="MainScreenView"/>
        /// (e.g. the village board while the map is on) stays hidden.
        /// </summary>
        public void SetSceneVisible(bool visible)
        {
            if (visible)
            {
                foreach (GameObject root in _hiddenRoots)
                {
                    if (root != null)
                    {
                        root.SetActive(true);
                    }
                }

                _hiddenRoots.Clear();
                return;
            }

            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            {
                if (root != gameObject && root.activeSelf)
                {
                    _hiddenRoots.Add(root);
                    root.SetActive(false);
                }
            }
        }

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
