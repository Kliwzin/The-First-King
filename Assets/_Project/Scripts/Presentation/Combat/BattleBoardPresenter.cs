using System;
using System.Collections.Generic;
using TheFirstKing.Domain.Combat;
using TheFirstKing.Domain.Common;
using TheFirstKing.Presentation.Common;
using TheFirstKing.Presentation.Village;

namespace TheFirstKing.Presentation.Combat
{
    /// <summary>
    /// Draws the deploy phase on the battle board: the grid with both deploy zones, the garrison and the
    /// player's troops, and redraws the troops whenever the deployment changes. When the deployment is confirmed,
    /// the zones are gone: the whole grid is painted as open field for the battle.
    /// </summary>
    /// <remarks>
    /// Markers go in the order the battle will use: the player's troops first, in deploy order, then the garrison.
    /// It is the order of <see cref="BattleDeployment.Confirm"/>, so marker i and unit i of the battle are the same troop.
    /// A troop with a sprite is mirrored when needed so the player's troops face right and the garrison faces left;
    /// its marker carries every frame of its standing loop, and the view plays them.
    /// </remarks>
    public sealed class BattleBoardPresenter : IDisposable
    {
        private readonly BattleDeployment _deployment;
        private readonly IBattleUnitCatalog _catalog;
        private readonly IBattleBoardView _view;
        private bool _showsBattleGround;

        public BattleBoardPresenter(BattleDeployment deployment, IBattleUnitCatalog catalog, IBattleBoardView view)
        {
            _deployment = deployment ?? throw new ArgumentNullException(nameof(deployment));
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            ShowGrid();
            ShowUnits();
            _deployment.Changed += HandleDeploymentChanged;
        }

        public void Dispose()
        {
            _deployment.Changed -= HandleDeploymentChanged;
        }

        private void HandleDeploymentChanged()
        {
            // Confirm is the last change of a deployment: the zones only matter while the troops are placed.
            if (_deployment.IsConfirmed && !_showsBattleGround)
            {
                _showsBattleGround = true;
                ShowGrid();
            }

            ShowUnits();
        }

        private void ShowGrid()
        {
            _view.ShowGrid(_deployment.Width, _deployment.Height);
            for (int y = 0; y < _deployment.Height; y++)
            {
                for (int x = 0; x < _deployment.Width; x++)
                {
                    var cell = new GridPosition(x, y);
                    _view.ShowTile(cell, GetTileKind(cell));
                }
            }
        }

        private BattleTileKind GetTileKind(GridPosition cell)
        {
            if (_showsBattleGround)
            {
                return BattleTileKind.Field;
            }

            if (_deployment.IsInAttackerZone(cell))
            {
                return BattleTileKind.AttackerZone;
            }

            return _deployment.IsInDefenderZone(cell) ? BattleTileKind.DefenderZone : BattleTileKind.Field;
        }

        private void ShowUnits()
        {
            var markers = new List<UnitMarker>(_deployment.Attackers.Count + _deployment.Defenders.Count);
            AddMarkers(markers, _deployment.Attackers, BattleSide.Attacker);
            AddMarkers(markers, _deployment.Defenders, BattleSide.Defender);
            _view.ShowUnits(markers);
        }

        private void AddMarkers(List<UnitMarker> markers, IReadOnlyList<UnitPlacement> placements, BattleSide side)
        {
            foreach (UnitPlacement placement in placements)
            {
                string label = UiText.BattleUnitLabel(_catalog.GetDisplayName(placement.Unit));
                UnitArt art = _catalog.GetBattleArt(placement.Unit);
                bool flipX = art.HasSprite && SpriteFacing.ShouldFlip(side, art.FacesLeft);
                markers.Add(new UnitMarker(placement.Position, side, label, art.IdleFrames, flipX));
            }
        }
    }
}
