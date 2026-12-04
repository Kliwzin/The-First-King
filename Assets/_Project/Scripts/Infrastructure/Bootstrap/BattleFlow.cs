using System;
using System.Collections;
using System.Collections.Generic;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Army;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Combat.Behaviours;
using TheFirstKing.Domain.Game;
using TheFirstKing.Domain.Map;
using TheFirstKing.Presentation.Audio;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Presentation.Map;
using TheFirstKing.Presentation.Village;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheFirstKing.Infrastructure.Bootstrap
{
    /// <summary>
    /// One battle against a region, from the map and back (GDD §3): loads the Battle scene next to Main,
    /// hides Main, connects the deploy, starts the battle on "Confirmar", and on "Continuar" (or "Voltar" during
    /// the deploy) disconnects everything, closes the Battle scene and shows the map again.
    /// </summary>
    /// <remarks>
    /// Part of the Composition Root: it knows the concrete classes of the battle. Everything created for
    /// one battle is disposed when that battle closes, so a new battle starts from a clean slate.
    /// The result itself (reserve, conquest) is applied by <see cref="BattleResultPresenter"/> when the battle ends.
    /// </remarks>
    public sealed class BattleFlow : IDisposable
    {
        private const string BattleSceneName = "Battle";

        private readonly MonoBehaviour _coroutineHost;
        private readonly BalanceConfigSO _config;
        private readonly IReserve _reserve;
        private readonly BattleResultService _results;
        private readonly IReadOnlyEnemyGrowth _enemyGrowth;
        private readonly BattleSpeed _speed;
        private readonly IUnitCatalog _playerUnits;
        private readonly IBattleUnitCatalog _battleUnits;
        private readonly IRegionCatalog _regions;
        private readonly MainSceneContext _mainContext;
        private readonly MainNavigation _navigation;
        private readonly BattleAudio _audio;
        private readonly List<IDisposable> _battleDisposables = new List<IDisposable>();
        private bool _isClosing;

        /// <param name="coroutineHost">Runs the scene loading (the Composition Root, which lives as long as the game).</param>
        /// <param name="enemyGrowth">How strong the garrisons are today; read when each battle opens.</param>
        /// <param name="speed">The speed chosen with the speed button, kept from one battle to the next.</param>
        /// <param name="playerUnits">The player's troops, in the order of the reserve list.</param>
        /// <param name="battleUnits">Every troop that can stand on the grid: the player's and the garrisons', with their art.</param>
        /// <param name="audio">Music, effects and the sounds of the battle.</param>
        public BattleFlow(
            MonoBehaviour coroutineHost,
            BalanceConfigSO config,
            IReserve reserve,
            BattleResultService results,
            IReadOnlyEnemyGrowth enemyGrowth,
            BattleSpeed speed,
            IUnitCatalog playerUnits,
            IBattleUnitCatalog battleUnits,
            IRegionCatalog regions,
            MainSceneContext mainContext,
            MainNavigation navigation,
            BattleAudio audio)
        {
            _coroutineHost = coroutineHost != null ? coroutineHost : throw new ArgumentNullException(nameof(coroutineHost));
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            _reserve = reserve ?? throw new ArgumentNullException(nameof(reserve));
            _results = results ?? throw new ArgumentNullException(nameof(results));
            _enemyGrowth = enemyGrowth ?? throw new ArgumentNullException(nameof(enemyGrowth));
            _speed = speed ?? throw new ArgumentNullException(nameof(speed));
            _playerUnits = playerUnits ?? throw new ArgumentNullException(nameof(playerUnits));
            _battleUnits = battleUnits ?? throw new ArgumentNullException(nameof(battleUnits));
            _regions = regions ?? throw new ArgumentNullException(nameof(regions));
            _mainContext = mainContext != null ? mainContext : throw new ArgumentNullException(nameof(mainContext));
            _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
            _audio = audio ?? throw new ArgumentNullException(nameof(audio));
        }

        /// <summary>
        /// <c>true</c> from <see cref="Open"/> until the map is back on screen.
        /// </summary>
        public bool IsOpen { get; private set; }

        /// <summary>
        /// Opens the preparation of a battle against a region: its garrison on the grid, the reserve below.
        /// </summary>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="region"/> is null.</exception>
        /// <exception cref="InvalidOperationException">Thrown when a battle is already open.</exception>
        public void Open(IRegionDefinition region)
        {
            if (region == null)
            {
                throw new ArgumentNullException(nameof(region));
            }

            if (IsOpen)
            {
                throw new InvalidOperationException("A battle is already open.");
            }

            // Built before loading (T57): a wrong garrison fails before the screen changes.
            var deployment = new BattleDeployment(_config, _reserve, region.Garrison);
            IsOpen = true;
            _coroutineHost.StartCoroutine(LoadBattle(region, deployment));
        }

        public void Dispose()
        {
            DisposeBattle();
        }

        private IEnumerator LoadBattle(IRegionDefinition region, BattleDeployment deployment)
        {
            yield return AdditiveScenes.Load(BattleSceneName);

            Scene battleScene = SceneManager.GetSceneByName(BattleSceneName);
            // Objects created at runtime from now on (troop markers) belong to Battle.
            SceneManager.SetActiveScene(battleScene);
            _mainContext.SetSceneVisible(false);
            IDeployFeedback deployFeedback = BindDeploy(AdditiveScenes.FindRoot<BattleSceneContext>(battleScene), region, deployment);
            BindBattleAudio(battleScene, deployment, deployFeedback);
        }

        private void BindBattleAudio(Scene battleScene, BattleDeployment deployment, IDeployFeedback deployFeedback)
        {
            _audio.Music.PlayBattle();
            _battleDisposables.Add(new DeploySoundPresenter(deployment, deployFeedback, _audio.UnitSounds, _audio.InterfaceSounds, _audio.Sfx));

            // After the deploy presenters: the reserve list's buttons already exist (T116).
            var clicks = new ButtonClickSounds(_audio.Sfx, _audio.InterfaceSounds.Click);
            foreach (GameObject root in battleScene.GetRootGameObjects())
            {
                clicks.Attach(root);
            }

            _battleDisposables.Add(clicks);
        }

        private IDeployFeedback BindDeploy(BattleSceneContext context, IRegionDefinition region, BattleDeployment deployment)
        {
            _battleDisposables.Add(new BattleBoardPresenter(deployment, _battleUnits, context.Board));
            _battleDisposables.Add(new ReserveListPresenter(_reserve, deployment, _playerUnits, context.ReserveList));
            var dragPresenter = new DeployDragPresenter(deployment, _reserve, _playerUnits, context.ReserveDrag, context.BoardPointer);
            _battleDisposables.Add(dragPresenter);

            // Counters are a damage calculator; area, charge and stationary troops are picked by the factory (T51).
            // The garrison fights with the strength of the day: the day cannot pass while a battle is open.
            var unitFactory = new BattleUnitFactory(new CounterDamageCalculator(), _enemyGrowth.StrengthPercent);
            var confirmPresenter = new ConfirmDeployPresenter(deployment, unitFactory, context.ConfirmButton);
            _battleDisposables.Add(confirmPresenter);

            // The presenter is disposed with this battle, so the lambda never outlives it.
            confirmPresenter.Confirmed += units => StartBattle(context, region, units);

            // "Voltar": the troops go back to the reserve and nothing else is applied (no result, no conquest).
            var cancelPresenter = new CancelDeployPresenter(deployment, context.BackButton);
            _battleDisposables.Add(cancelPresenter);
            cancelPresenter.Cancelled += Close;
            return dragPresenter;
        }

        private void StartBattle(BattleSceneContext context, IRegionDefinition region, IReadOnlyList<BattleUnit> units)
        {
            var simulation = new BattleSimulation(_config, units);
            var playback = new BattlePlayback(simulation, _config.BattleTickSeconds);

            // Subscribed before the runner starts, so no tick is ever missed; the speed is set before the first tick.
            _battleDisposables.Add(new BattleSpeedPresenter(_speed, playback, context.Speed));
            _battleDisposables.Add(new BattleReplayPresenter(units, playback, context.Replay));

            // Created at "Confirmar": the horn sounds now; attacks, deaths and the jingle follow the replay.
            _battleDisposables.Add(new BattleSoundPresenter(playback, _audio.UnitSounds, _audio.BattleSounds, _audio.Music, _audio.Sfx));
            var resultPresenter = new BattleResultPresenter(region, playback, _results, _regions, _battleUnits, context.Result);
            _battleDisposables.Add(resultPresenter);
            resultPresenter.Continued += Close;

            context.Runner.Play(playback);
        }

        private void Close()
        {
            // "Continuar" or "Voltar" may be clicked twice before the scene is gone.
            if (_isClosing)
            {
                return;
            }

            _isClosing = true;
            _coroutineHost.StartCoroutine(UnloadBattle());
        }

        private IEnumerator UnloadBattle()
        {
            // Disconnected before the scene and its views are destroyed.
            DisposeBattle();
            yield return AdditiveScenes.Unload(BattleSceneName);

            SceneManager.SetActiveScene(_mainContext.gameObject.scene);
            _mainContext.SetSceneVisible(true);
            _navigation.ShowMap();
            _audio.Music.PlayCampaign();

            _isClosing = false;
            IsOpen = false;
        }

        private void DisposeBattle()
        {
            // Reverse order: the last thing connected is the first one disconnected.
            for (int i = _battleDisposables.Count - 1; i >= 0; i--)
            {
                _battleDisposables[i].Dispose();
            }

            _battleDisposables.Clear();
        }
    }
}
