using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TheFirstKing.Data.Audio;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Buildings;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Game;
using TheFirstKing.Domain.Map;
using TheFirstKing.Domain.Village;
using TheFirstKing.Presentation.Audio;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Game;
using TheFirstKing.Presentation.HUD;
using TheFirstKing.Presentation.Map;
using TheFirstKing.Presentation.Village;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheFirstKing.Infrastructure.Bootstrap
{
    /// <summary>
    /// Composition Root. Builds the domain services from the balance config, sets up the
    /// starting village, army and map, the rules of the campaign (rewards, enemy growth, end of the game),
    /// loads the Main scene next to Bootstrap and connects its views to presenters.
    /// Each battle is opened and closed by a <see cref="BattleFlow"/> made here. The game starts on the main menu.
    /// Together with it, the only place that knows the concrete implementations.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameInstaller : MonoBehaviour
    {
        private const string MainSceneName = "Main";

        [SerializeField] private BalanceConfigSO _balanceConfig;

        [Tooltip("Every building the player can build, in the order of the build menu.")]
        [SerializeField] private BuildingDefinitionSO[] _buildings = Array.Empty<BuildingDefinitionSO>();

        [Tooltip("The 11 regions of the map. The order does not matter: each region carries its own position.")]
        [SerializeField] private RegionDefinitionSO[] _regions = Array.Empty<RegionDefinitionSO>();

        [Header("Audio")]
        [Tooltip("Every sound of the game (Content/Audio/AudioLibrary).")]
        [SerializeField] private AudioLibrarySO _audioLibrary;

        [Tooltip("The child [Bootstrap]/Music, with its AudioSource.")]
        [SerializeField] private MusicPlayer _musicPlayer;

        [Tooltip("The child [Bootstrap]/Sfx: plays the effects.")]
        [SerializeField] private SfxPlayer _sfxPlayer;

        [Tooltip("On this same [Bootstrap] object, next to the Audio Listener: mutes the whole game.")]
        [SerializeField] private AudioListenerOutput _soundOutput;

        private readonly List<IDisposable> _disposables = new List<IDisposable>();

        private IResourceWallet _wallet;
        private IGameCalendar _calendar;
        private VillageGrid _villageGrid;
        private BuildingRegistry _buildingRegistry;
        private ConstructionService _constructionService;
        private TrainingQueue _trainingQueue;
        private Reserve _reserve;
        private TrainingService _trainingService;
        private UnitUnlocks _unitUnlocks;
        private VillageSelection _villageSelection;
        private IBuildingCatalog _buildingCatalog;
        private IUnitCatalog _unitCatalog;
        private ConquestService _conquest;
        private IRegionCatalog _regionCatalog;
        private IBattleUnitCatalog _battleUnitCatalog;
        private BattleResultService _battleResults;
        private EnemyGrowthPhase _enemyGrowth;
        private ProductionPhase _production;
        private GameSession _session;
        private MapSelection _mapSelection;
        private MainNavigation _navigation;
        private BattleSpeed _battleSpeed;
        private AudioCatalog _audioCatalog;
        private GameMusic _music;

        private IEnumerator Start()
        {
            if (_balanceConfig == null)
            {
                throw new InvalidOperationException($"{nameof(GameInstaller)}: assign the BalanceConfig asset in the Inspector.");
            }

            CreateServices(_balanceConfig);
            CreateMap(_balanceConfig);
            CreateCampaignRules(_balanceConfig);
            PlaceStartingBuildings(_balanceConfig);
            AddStartingUnits(_balanceConfig);
            CreatePresentationModels(_balanceConfig);
            CreateAudio();

            yield return AdditiveScenes.Load(MainSceneName);

            Scene mainScene = SceneManager.GetSceneByName(MainSceneName);
            // Objects created at runtime from now on (buildings, units) belong to Main.
            SceneManager.SetActiveScene(mainScene);
            BindMainScene(AdditiveScenes.FindRoot<MainSceneContext>(mainScene));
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

            for (int i = 0; i < config.UnlockedUnits.Count; i++)
            {
                // Unity's own null check: an empty Inspector slot is not a plain C# null.
                if (config.UnlockedUnits[i] == null)
                {
                    throw new InvalidOperationException($"{config.name}: Unlocked Units element {i} is empty.");
                }
            }

            _unitUnlocks = new UnitUnlocks(config.UnlockedUnits);
        }

        private void CreateMap(BalanceConfigSO config)
        {
            for (int i = 0; i < _regions.Length; i++)
            {
                // Unity's own null check: an empty Inspector slot is not a plain C# null.
                if (_regions[i] == null)
                {
                    throw new InvalidOperationException($"{nameof(GameInstaller)}: Regions element {i} is empty.");
                }
            }

            if (config.StartingRegion == null)
            {
                throw new InvalidOperationException($"{config.name}: assign the Starting Region (Guimarães) in the Inspector.");
            }

            // Wrong borders (one-sided, outside the map, map in pieces) or a starting region missing from
            // the list throw here, at startup, with the name of the asset.
            var graph = new RegionGraph(_regions);
            _conquest = new ConquestService(graph, config.StartingRegion);
            _battleResults = new BattleResultService(_reserve, _conquest);
            ValidateGarrisons(config);
            ValidateRewards();
        }

        private void CreateCampaignRules(BalanceConfigSO config)
        {
            // Rewards (T65): whoever gives them listens to RegionConquered, so the ConquestService never changes.
            var regionIncome = new RegionIncomePhase(_wallet);
            _disposables.Add(new ConquestRewards(_conquest, new RegionRewardTarget(regionIncome, _unitUnlocks)));

            // End of the game (T10, T28): victory when the last region falls, defeat after the last day.
            _session = new GameSession();
            var endConditions = new EndConditionsPhase(_conquest, _session, config.TotalDays);
            _disposables.Add(endConditions);

            // Enemy growth (GDD §8): the strength of the day is applied when a battle opens (BattleFlow).
            _enemyGrowth = new EnemyGrowthPhase(config);

            // The village board listens to the production to play each building's collection.
            _production = new ProductionPhase(_buildingRegistry, _wallet);

            // The calendar sorts the phases by DayPhase, so the order of this list does not matter.
            var dayPhases = new IDayTickable[]
            {
                new ConstructionPhase(_buildingRegistry),
                _production,
                regionIncome,
                new TrainingPhase(_buildingRegistry, _trainingQueue, _reserve),
                _enemyGrowth,
                endConditions
            };
            _calendar = new GameCalendar(dayPhases, config.TotalDays);
        }

        private void ValidateGarrisons(BalanceConfigSO config)
        {
            // The same rules as a real battle (defender zone, one soldier per tile, at least one),
            // checked once for every region the player can attack, so a typo fails now and not mid-game.
            foreach (RegionDefinitionSO region in _regions)
            {
                if (region == config.StartingRegion)
                {
                    continue;
                }

                try
                {
                    _ = new BattleDeployment(config, new Reserve(), region.Garrison);
                }
                catch (ArgumentException exception)
                {
                    throw new InvalidOperationException($"{region.name}: invalid garrison. {exception.Message}", exception);
                }
            }
        }

        private void ValidateRewards()
        {
            // Reading the rewards checks them (amount 0, empty troop slot), so a typo fails now, with the name of the
            // region, and not when the region falls.
            foreach (RegionDefinitionSO region in _regions)
            {
                _ = region.Rewards;
            }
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

            // Every troop the player can ever have: the starting ones and those the regions unlock.
            UnitDefinitionSO[] playerUnits = config.UnlockedUnits
                .Concat(_regions.SelectMany(region => region.UnlockedUnits))
                .Distinct()
                .ToArray();

            // The barracks and the reserve list the unlocked troops only; the list grows with the conquests (T75).
            _unitCatalog = new UnlockedUnitCatalog(_unitUnlocks, new UnitCatalog(playerUnits));

            // Every troop that can stand on a battle grid: the player's and those of every garrison.
            _battleUnitCatalog = new UnitCatalog(playerUnits.Concat(_regions.SelectMany(region => region.GarrisonUnits)).Distinct());
            _regionCatalog = new RegionCatalog(_regions);
            _mapSelection = new MapSelection();
            _navigation = new MainNavigation();

            try
            {
                _battleSpeed = new BattleSpeed(config.BattleSpeeds);
            }
            catch (ArgumentException exception)
            {
                throw new InvalidOperationException($"{config.name}: invalid Battle Speeds. {exception.Message}", exception);
            }
        }

        private void CreateAudio()
        {
            // Unity's own null check: an empty Inspector slot is not a plain C# null.
            if (_audioLibrary == null || _musicPlayer == null || _sfxPlayer == null || _soundOutput == null)
            {
                throw new InvalidOperationException($"{nameof(GameInstaller)}: assign Audio Library, Music Player, Sfx Player and Sound Output in the Inspector.");
            }

            // A mistake in the library (empty troop slot, troop twice) fails here, at startup, with the asset's name.
            _audioCatalog = new AudioCatalog(_audioLibrary);

            // Only the screen is random (which variation, which pitch); the game rules never are (T117).
            _sfxPlayer.Initialize(new SoundVariationPicker(new SystemRandomProvider(Environment.TickCount)));
            _music = new GameMusic(_musicPlayer, _audioCatalog);
        }

        private void BindMainScene(MainSceneContext context)
        {
            _disposables.Add(new ResourceBarPresenter(_wallet, context.ResourceBar));
            _disposables.Add(new DayPanelPresenter(_calendar, context.DayPanel));
            _disposables.Add(new EnemyGrowthPresenter(_calendar, _enemyGrowth, context.EnemyGrowth));

            _disposables.Add(new VillageBoardPresenter(_villageGrid, _buildingRegistry, _buildingCatalog, _production, context.VillageBoard));
            var villagePointerPresenter = new VillagePointerPresenter(_constructionService, _buildingRegistry, _buildingCatalog, _villageSelection, context.VillagePointer, context.PlacementGhost);
            _disposables.Add(villagePointerPresenter);
            _disposables.Add(new BuildMenuPresenter(_buildingCatalog, _constructionService, _wallet, _buildingRegistry, _villageSelection, context.BuildMenu));
            _disposables.Add(new BuildingPanelPresenter(_villageSelection, _constructionService, _wallet, _buildingCatalog, context.BuildingPanel));
            _disposables.Add(new TrainingPanelPresenter(_villageSelection, _trainingService, _wallet, _trainingQueue, _reserve, _unitCatalog, context.TrainingPanel, context.TrainingOptions));

            _disposables.Add(new RegionMapPresenter(_conquest, _regionCatalog, _balanceConfig.StartingRegion, _mapSelection, _navigation, context.RegionMap));
            var battleAudio = new BattleAudio(_music, _sfxPlayer, _audioCatalog, _audioCatalog, _audioCatalog);
            var battleFlow = new BattleFlow(this, _balanceConfig, _reserve, _battleResults, _enemyGrowth, _battleSpeed, _unitCatalog, _battleUnitCatalog, _regionCatalog, context, _navigation, battleAudio);
            _disposables.Add(battleFlow);

            var regionPanelPresenter = new RegionPanelPresenter(_mapSelection, _conquest, _regionCatalog, _battleUnitCatalog, _enemyGrowth, _reserve, _unitCatalog, context.RegionPanel);
            _disposables.Add(regionPanelPresenter);

            // The presenter is disposed with this installer, so the subscription never outlives it.
            regionPanelPresenter.AttackRequested += battleFlow.Open;

            var gameOverPresenter = new GameOverPresenter(_session, _conquest, _calendar, context.GameOver);
            _disposables.Add(gameOverPresenter);

            // Disposed with this installer, so the subscription never outlives it.
            gameOverPresenter.PlayAgainRequested += StartNewCampaign;

            // The game starts on the menu (GDD §4). A browser tab cannot be closed by the game, so no "Sair" on the web.
            var mainMenuPresenter = new MainMenuPresenter(context.MainMenu, Application.platform != RuntimePlatform.WebGLPlayer);
            _disposables.Add(mainMenuPresenter);

            // Disposed with this installer, so the subscription never outlives it.
            mainMenuPresenter.QuitRequested += QuitGame;

            // Last: every view of both screens has already been drawn while the whole scene was active.
            _disposables.Add(new MainScreenPresenter(_navigation, _villageSelection, _mapSelection, context.Screens, context.MapButton));

            BindMainAudio(context, villagePointerPresenter);
        }

        private void BindMainAudio(MainSceneContext context, IPlacementFeedback placementFeedback)
        {
            _disposables.Add(new SoundTogglePresenter(_soundOutput, context.SoundToggle));

            // The sound presenters only listen to events the domain (and the pointer) already raise (T118, T119).
            _disposables.Add(new VillageSoundPresenter(_buildingRegistry, _production, _calendar, _navigation, placementFeedback, _audioCatalog, _audioCatalog, _sfxPlayer));
            _disposables.Add(new TrainingSoundPresenter(_trainingQueue, _audioCatalog, _sfxPlayer));
            _disposables.Add(new GameOverSoundPresenter(_session, _music, _audioCatalog, _sfxPlayer));

            // After every presenter: the buttons the presenters create (build menu, map) already exist (T116).
            var clicks = new ButtonClickSounds(_sfxPlayer, _audioCatalog.Click);
            foreach (GameObject root in context.gameObject.scene.GetRootGameObjects())
            {
                clicks.Attach(root);
            }

            _disposables.Add(clicks);

            // On the web the browser lets sound out only after the first click (the menu's); Unity starts it then.
            _music.PlayCampaign();
        }

        private void StartNewCampaign()
        {
            // Loading the Bootstrap scene alone unloads Main (and Battle, if open) and destroys this installer, which
            // disposes everything; the new installer builds a new campaign from the assets, on the main menu again.
            // No state is static (doc 02 §7).
            SceneManager.LoadScene(gameObject.scene.buildIndex);
        }

        private static void QuitGame()
        {
#if UNITY_EDITOR
            // Application.Quit is ignored in the editor: leaving Play Mode lets the button be tested there.
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
