using System;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// Which music plays: the campaign's (menu, map, village) or the battle's. The Composition Root and the battle
    /// flow, which know when the screen changes, ask for it; the battle sounds stop it when the result comes.
    /// </summary>
    public sealed class GameMusic
    {
        private readonly IMusicPlayer _player;
        private readonly IMusicCues _cues;

        public GameMusic(IMusicPlayer player, IMusicCues cues)
        {
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _cues = cues ?? throw new ArgumentNullException(nameof(cues));
        }

        /// <summary>Menu, map and village. Keeps going if it is already playing.</summary>
        public void PlayCampaign()
        {
            _player.Play(_cues.CampaignMusic);
        }

        /// <summary>From the deploy until the result.</summary>
        public void PlayBattle()
        {
            _player.Play(_cues.BattleMusic);
        }

        /// <summary>Silence, so a victory or defeat jingle is heard alone.</summary>
        public void Stop()
        {
            _player.Stop();
        }
    }
}
