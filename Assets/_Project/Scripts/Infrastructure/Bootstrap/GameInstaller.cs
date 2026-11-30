using System;
using System.Collections;
using System.Collections.Generic;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Presentation.HUD;
using TheFirstKing.Presentation.Village;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheFirstKing.Infrastructure.Bootstrap
{
    /// <summary>
    /// Composition Root. Builds the domain services from the balance config, sets up the
    /// starting village and army, loads the Main scene next to Bootstrap and connects its
    /// views to presenters. This is the only place that knows the concrete implementations.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameInstaller : MonoBehaviour
    {
        private const string MainSceneName = "Main";

        [SerializeField] private BalanceConfigSO _balanceConfig;

        [Tooltip("Every building the player can build, in the order of the build menu.")]
        [SerializeField] private BuildingDefinitionSO[] _buildings = Array.Empty<BuildingDefinitionSO>();

        private readonly List<IDisposable> _disposables = new List<IDisposable>();

        private IResourceWallet _wallet;
        private IGameCalendar _calendar;
        private VillageGrid _villageGrid;
        private BuildingRegistry _buildingRegistry;
        private ConstructionService _constructionService;
        private TrainingQueue _trainingQueue;
        private Reserve _reserve;
        private TrainingService _trainingService;
        private VillageSelection _villageSelection;
        private IBuildingCatalog _buildingCatalog;
        private IUnitCatalog _unitCatalog;

        private IEnumerator Start()
        {
            if (_balanceConfig == null)
            {
                throw new InvalidOperationException($"{nameof(GameInstaller)}: assign the BalanceConfig asset in the Inspector.");
            }

            CreateServices(_balanceConfig);
            PlaceStartingBuildings(_balanceConfig);
            AddStartingUnits(_balanceConfig);
            CreatePresentationModels(_balanceConfig);

            yield return LoadMainScene();

            Scene mainScene = SceneManager.GetSceneByName(MainSceneName);
            // Objects created at runtime from now on (buildings, units) belong to Main.
            SceneManager.SetActiveScene(mainScene);
            BindMainScene(FindContext(mainScene));
        }

        private void OnDestroy()
        {
            // Reverse order: the last thing connected is the first one disconnected.
            for (int i = _disposables.Count - 1; i >= 0; i--)
            {
                _disposables[i].Dispose();
            }

            _disposables.Clear();
        }

        private void CreateServices(BalanceConfigSO config)
        {
            _wallet = new ResourceWallet(config.StartingResources);

            _villageGrid = new VillageGrid(config.VillageWidth, config.VillageHeight);
            _buildingRegistry = new BuildingRegistry();
            _constructionService = new ConstructionService(
                _villageGrid,
                _buildingRegistry,
                _wallet,
                new PlacementValidator(_villageGrid),
                new BuildingCostCalculator(config));

            _trainingQueue = new TrainingQueue();
            _reserve = new Reserve();
            _trainingService = new TrainingService(_wallet, _trainingQueue);

            // The calendar sorts the phases by DayPhase, so the order of this list does not matter.
            var dayPhases = new IDayTickable[]
            {
                new ConstructionPhase(_buildingRegistry),
                new ProductionPhase(_buildingRegistry, _wallet),
                new TrainingPhase(_buildingRegistry, _trainingQueue, _reserve)
            };
            _calendar = new GameCalendar(dayPhases, config.TotalDays);
        }

        private void PlaceStartingBuildings(BalanceConfigSO config)
        {
            for (int i = 0; i < config.StartingBuildings.Count; i++)
            {
                StartingBuildingEntry entry = config.StartingBuildings[i];
                if (entry.Definition == null)
                {
                    throw new InvalidOperationException($"{config.name}: Starting Buildings element {i} has no definition.");
                }

                // Free and already finished (T39). An invalid position in the config throws here, at startup.
                _constructionService.PlaceReady(entry.Definition, entry.Origin);
            }
        }

        private void AddStartingUnits(BalanceConfigSO config)
        {
            for (int i = 0; i < config.StartingUnits.Count; i++)
            {
                UnitCountEntry entry = config.StartingUnits[i];
                if (entry.Unit == null)
                {
                    throw new InvalidOperationException($"{config.name}: Starting Units element {i} has no unit.");
                }

                _reserve.Add(entry.Unit, entry.Count);
            }
        }

        private void CreatePresentationModels(BalanceConfigSO config)
        {
            _villageSelection = new VillageSelection();
            _buildingCatalog = new BuildingCatalog(_buildings);
            _unitCatalog = new UnitCatalog(config.UnlockedUnits);
        }

        private static IEnumerator LoadMainScene()
        {
            // Main may already be open if both scenes were loaded by hand in the editor.
            if (SceneManager.GetSceneByName(MainSceneName).isLoaded)
            {
                yield break;
            }

            yield return SceneManager.LoadSceneAsync(MainSceneName, LoadSceneMode.Additive);
        }

        private void BindMainScene(MainSceneContext context)
        {
            _disposables.Add(new ResourceBarPresenter(_wallet, context.ResourceBar));
            _disposables.Add(new DayPanelPresenter(_calendar, context.DayPanel));

            _disposables.Add(new VillageBoardPresenter(_villageGrid, _buildingRegistry, _buildingCatalog, context.VillageBoard));
            _disposables.Add(new VillagePointerPresenter(_constructionService, _buildingRegistry, _villageSelection, context.VillagePointer, context.PlacementGhost));
            _disposables.Add(new BuildMenuPresenter(_buildingCatalog, _constructionService, _wallet, _buildingRegistry, _villageSelection, context.BuildMenu));
            _disposables.Add(new BuildingPanelPresenter(_villageSelection, _constructionService, _wallet, _buildingCatalog, context.BuildingPanel));
            _disposables.Add(new TrainingPanelPresenter(_villageSelection, _trainingService, _wallet, _trainingQueue, _reserve, _unitCatalog, context.TrainingPanel, context.TrainingOptions));
        }

        private static MainSceneContext FindContext(Scene scene)
        {
            // Looks only at the root objects of the scene just loaded: no global search.
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.TryGetComponent(out MainSceneContext context))
                {
                    return context;
                }
            }

            throw new InvalidOperationException($"Scene '{scene.name}' has no root GameObject with a {nameof(MainSceneContext)}.");
        }
    }
}
