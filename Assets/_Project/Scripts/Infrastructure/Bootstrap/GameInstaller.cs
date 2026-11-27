using System;
using System.Collections;
using System.Collections.Generic;
using TheFirstKing.Data.Definitions;
using TheFirstKing.Domain.Calendar;
using TheFirstKing.Domain.Economy;
using TheFirstKing.Domain.Game;
using TheFirstKing.Presentation.HUD;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheFirstKing.Infrastructure.Bootstrap
{
    /// <summary>
    /// Composition Root. Builds the domain services from the balance config, loads the
    /// Main scene next to Bootstrap and connects its views to presenters.
    /// This is the only place that knows the concrete implementations.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameInstaller : MonoBehaviour
    {
        private const string MainSceneName = "Main";

        [SerializeField] private BalanceConfigSO _balanceConfig;

        private readonly List<IDisposable> _disposables = new List<IDisposable>();

        private IResourceWallet _wallet;
        private IGameCalendar _calendar;

        private IEnumerator Start()
        {
            if (_balanceConfig == null)
            {
                throw new InvalidOperationException($"{nameof(GameInstaller)}: assign the BalanceConfig asset in the Inspector.");
            }

            CreateServices(_balanceConfig);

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

        private void CreateServices(ICampaignSettings settings)
        {
            _wallet = new ResourceWallet(settings.StartingResources);

            // No day phase exists yet; construction, production and training join on Day 2.
            _calendar = new GameCalendar(Array.Empty<IDayTickable>(), settings.TotalDays);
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
