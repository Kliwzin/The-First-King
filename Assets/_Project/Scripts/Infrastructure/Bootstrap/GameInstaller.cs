using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Village;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.HUD;
using TheFirstKing.Presentation.Village;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheFirstKing.Infrastructure.Bootstrap
{
    /// <summary>
    /// Composition Root. Builds the domain services from the balance config, sets up the
    /// starting village and army, loads the Main scene next to Bootstrap and connects its
    /// views to presenters; later loads the Battle scene the same way. This is the only place
    /// that knows the concrete implementations.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameInstaller : MonoBehaviour
    {
        private const string MainSceneName = "Main";
        private const string BattleSceneName = "Battle";

        [SerializeField] private BalanceConfigSO _balanceConfig;

        [Tooltip("Every building the player can build, in the order of the build menu.")]
        [SerializeField] private BuildingDefinitionSO[] _buildings = Array.Empty<BuildingDefinitionSO>();

        [Header("Temporary: test battle until the map arrives (Combat II)")]
        [Tooltip("The Moorish garrison of the test battle, each soldier on a tile of columns 7 to 9.")]
        [SerializeField] private GarrisonEntry[] _testGarrison = Array.Empty<GarrisonEntry>();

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

        private MainSceneContext _mainContext;
        private IActionButtonView _testBattleButton;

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
            BindMainScene(FindContext<MainSceneContext>(mainScene));
        }

        private void OnDestroy()
        {
            if (_testBattleButton != null)
            {
                _testBattleButton.Clicked -= HandleTestBattleClicked;
            }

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
            return LoadSceneAdditive(MainSceneName);
        }

        private static IEnumerator LoadSceneAdditive(string sceneName)
        {
            // The scene may already be open if it was loaded by hand in the editor.
            if (SceneManager.GetSceneByName(sceneName).isLoaded)
            {
                yield break;
            }

            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }

        private void BindMainScene(MainSceneContext context)
        {
            _mainContext = context;

            _disposables.Add(new ResourceBarPresenter(_wallet, context.ResourceBar));
            _disposables.Add(new DayPanelPresenter(_calendar, context.DayPanel));

            _disposables.Add(new VillageBoardPresenter(_villageGrid, _buildingRegistry, _buildingCatalog, context.VillageBoard));
            _disposables.Add(new VillagePointerPresenter(_constructionService, _buildingRegistry, _villageSelection, context.VillagePointer, context.PlacementGhost));
            _disposables.Add(new BuildMenuPresenter(_buildingCatalog, _constructionService, _wallet, _buildingRegistry, _villageSelection, context.BuildMenu));
            _disposables.Add(new BuildingPanelPresenter(_villageSelection, _constructionService, _wallet, _buildingCatalog, context.BuildingPanel));
            _disposables.Add(new TrainingPanelPresenter(_villageSelection, _trainingService, _wallet, _trainingQueue, _reserve, _unitCatalog, context.TrainingPanel, context.TrainingOptions));

            _testBattleButton = context.TestBattleButton;
            _testBattleButton.Clicked += HandleTestBattleClicked;
        }

        private void HandleTestBattleClicked()
        {
            // One test battle per Play: going back to the village comes with the result screen (Combat II).
            _testBattleButton.SetInteractable(false);
            StartCoroutine(OpenTestBattle());
        }

        private IEnumerator OpenTestBattle()
        {
            // Built before loading: a wrong garrison in the Inspector fails before the screen changes.
            BattleDeployment deployment = CreateTestDeployment();

            yield return LoadSceneAdditive(BattleSceneName);

            Scene battleScene = SceneManager.GetSceneByName(BattleSceneName);
            // Objects created at runtime from now on (troop markers) belong to Battle.
            SceneManager.SetActiveScene(battleScene);
            _mainContext.SetSceneVisible(false);
            BindBattleScene(FindContext<BattleSceneContext>(battleScene), deployment);
        }

        private BattleDeployment CreateTestDeployment()
        {
            if (_testGarrison.Length == 0)
            {
                throw new InvalidOperationException($"{nameof(GameInstaller)}: add at least one soldier to Test Garrison in the Inspector.");
            }

            var garrison = new UnitPlacement[_testGarrison.Length];
            for (int i = 0; i < _testGarrison.Length; i++)
            {
                if (_testGarrison[i].Unit == null)
                {
                    throw new InvalidOperationException($"{nameof(GameInstaller)}: Test Garrison element {i} has no unit.");
                }

                garrison[i] = _testGarrison[i].ToDomain();
            }

            // An invalid garrison position (outside columns 7 to 9, or two on a tile) throws here.
            return new BattleDeployment(_balanceConfig, _reserve, garrison);
        }

        private void BindBattleScene(BattleSceneContext context, BattleDeployment deployment)
        {
            // The battle names every troop that can stand on the grid: the player's and the garrison's.
            IEnumerable<UnitDefinitionSO> battleUnits = _balanceConfig.UnlockedUnits
                .Concat(_testGarrison.Select(entry => entry.Unit))
                .Distinct();
            var battleCatalog = new UnitCatalog(battleUnits);

            _disposables.Add(new BattleBoardPresenter(deployment, battleCatalog, context.Board));

            // The reserve lists only the player's troops, so it uses the village catalog (unlocked troops).
            _disposables.Add(new ReserveListPresenter(_reserve, deployment, _unitCatalog, context.ReserveList));
            _disposables.Add(new DeployDragPresenter(deployment, _reserve, _unitCatalog, context.ReserveDrag, context.BoardPointer));

            // Counters arrive in Combat II as another IDamageCalculator, without touching the rest.
            var unitFactory = new BattleUnitFactory(new BaseDamageCalculator());
            var confirmPresenter = new ConfirmDeployPresenter(deployment, unitFactory, context.ConfirmButton);
            _disposables.Add(confirmPresenter);

            // The presenter belongs to this installer and is disposed with it, so the lambda never outlives it.
            confirmPresenter.Confirmed += units => StartBattle(context, units);
        }

        private void StartBattle(BattleSceneContext context, IReadOnlyList<BattleUnit> units)
        {
            var simulation = new BattleSimulation(_balanceConfig, units);
            var playback = new BattlePlayback(simulation, _balanceConfig.BattleTickSeconds);

            // Subscribed before the runner starts, so no tick is ever missed.
            _disposables.Add(new BattleReplayPresenter(units, playback, context.Replay, context.Result));
            context.Runner.Play(playback);
        }

        private static T FindContext<T>(Scene scene) where T : MonoBehaviour
        {
            // Looks only at the root objects of the scene just loaded: no global search.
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
