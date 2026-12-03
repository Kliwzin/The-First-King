using System;
using TheFirstKing.Presentation.Combat;
using TheFirstKing.Presentation.Common;
using UnityEngine;

namespace TheFirstKing.Infrastructure.Bootstrap
{
    /// <summary>
    /// Entry point of the Battle scene: it holds the scene's views so the Composition Root,
    /// which lives in the Bootstrap scene, can reach them (same bridge as <see cref="MainSceneContext"/>).
    /// Must sit on a root GameObject of the Battle scene.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class BattleSceneContext : MonoBehaviour
    {
        [SerializeField] private BattleBoardView _boardView;

        [Header("Deploy")]
        [Tooltip("The reserve list at the bottom. Its Option List View must have Draggable on.")]
        [SerializeField] private OptionListView _reserveListView;

        [SerializeField] private ActionButtonView _confirmButton;

        [Tooltip("\"Voltar\": gives the deployed troops back and returns to the map without fighting.")]
        [SerializeField] private ActionButtonView _backButton;

        [Header("Battle")]
        [SerializeField] private BattleRunner _runner;

        [Tooltip("The speed button (1x/2x), shown while the battle plays.")]
        [SerializeField] private BattleSpeedView _speedView;

        [Tooltip("The result panel (ResultPanel), shown when the battle ends.")]
        [SerializeField] private BattleResultView _resultView;

        public IBattleBoardView Board => Require(_boardView, nameof(_boardView));

        public IBattleBoardPointer BoardPointer => Require(_boardView, nameof(_boardView));

        public IOptionListView ReserveList => Require(_reserveListView, nameof(_reserveListView));

        public IOptionDragSource ReserveDrag => Require(_reserveListView, nameof(_reserveListView));

        public IActionButtonView ConfirmButton => Require(_confirmButton, nameof(_confirmButton));

        public IActionButtonView BackButton => Require(_backButton, nameof(_backButton));

        public IBattleReplayView Replay => Require(_boardView, nameof(_boardView));

        public BattleRunner Runner => Require(_runner, nameof(_runner));

        public IBattleSpeedView Speed => Require(_speedView, nameof(_speedView));

        public IBattleResultView Result => Require(_resultView, nameof(_resultView));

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
