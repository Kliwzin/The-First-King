using System;
using TheFirstKing.Presentation.Common;

namespace TheFirstKing.Presentation.Audio
{
    /// <summary>
    /// The sound on/off button: each click mutes or unmutes everything, and the label says how it is now.
    /// The state lives in the sound output itself, so "Jogar de novo" keeps the player's choice.
    /// </summary>
    public sealed class SoundTogglePresenter : IDisposable
    {
        private readonly ISoundOutput _output;
        private readonly ISoundToggleView _view;
        private bool _isDisposed;

        public SoundTogglePresenter(ISoundOutput output, ISoundToggleView view)
        {
            _output = output ?? throw new ArgumentNullException(nameof(output));
            _view = view ?? throw new ArgumentNullException(nameof(view));

            _view.Clicked += HandleClicked;
            Redraw();
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _view.Clicked -= HandleClicked;
            _isDisposed = true;
        }

        private void HandleClicked()
        {
            _output.SetMuted(!_output.IsMuted);
            Redraw();
        }

        private void Redraw()
        {
            _view.SetLabel(UiText.SoundToggle(!_output.IsMuted));
        }
    }
}
