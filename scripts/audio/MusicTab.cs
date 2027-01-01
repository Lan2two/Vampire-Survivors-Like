namespace SurvivorsGame
{
    using Godot;

    public partial class MusicTab : VBoxContainer
    {
        private LineEdit _urlInput;
        private Button _loadButton;
        private Button _playPauseButton;
        private HSlider _scrubSlider;
        private HSlider _volumeSlider;
        private Label _statusLabel;

        private WebMusicPlayer _music;
        private bool _isScrubbing;

        public override void _Ready()
        {
            _music = WebMusicPlayer.Instance;
            _urlInput = GetNodeOrNull<LineEdit>("%UrlInput");
            _loadButton = GetNodeOrNull<Button>("%LoadButton");
            _playPauseButton = GetNodeOrNull<Button>("%PlayPauseButton");
            _scrubSlider = GetNodeOrNull<HSlider>("%ScrubSlider");
            _volumeSlider = GetNodeOrNull<HSlider>("%VolumeSlider");
            _statusLabel = GetNodeOrNull<Label>("%StatusLabel");

            bool err = false;

            if (_music == null)
            {
                GD.PrintErr("WebMusicPlayer not found in MusicTab");
                err = true;
            }
            if (_urlInput == null)
            {
                GD.PrintErr("UrlInput LineEdit not found in MusicTab");
                err = true;
            }
            if (_loadButton == null)
            {
                GD.PrintErr("LoadButton not found in MusicTab");
                err = true;
            }
            if (_playPauseButton == null)
            {
                GD.PrintErr("PlayPauseButton not found in MusicTab");
                err = true;
            }
            if (_scrubSlider == null)
            {
                GD.PrintErr("ScrubSlider not found in MusicTab");
                err = true;
            }
            if (_volumeSlider == null)
            {
                GD.PrintErr("VolumeSlider not found in MusicTab");
                err = true;
            }
            if (_statusLabel == null)
            {
                GD.PrintErr("StatusLabel not found in MusicTab");
                err = true;
            }

            if (err)
            {
                ProcessMode = ProcessModeEnum.Disabled;
                return;
            }

            _music.SetVolume((float)_volumeSlider.Value);

            _loadButton.Pressed += () => _music.LoadTrackAsync(_urlInput.Text);
            _playPauseButton.Pressed += OnPlayPausedPressed;
            _volumeSlider.ValueChanged += val => _music.SetVolume((float)val);

            _scrubSlider.DragStarted += () => _isScrubbing = true;
            _scrubSlider.DragEnded += changed =>
            {
                _isScrubbing = false;
                if (changed) _music.SeekTo((float)_scrubSlider.Value);
            };

            _music.StatusChanged += msg => _statusLabel.Text = msg;
            _music.TrackLoaded += (_, duration) =>
            {
                _scrubSlider.MaxValue = duration;
                _scrubSlider.Value = 0;
                _playPauseButton.Text = "Pause";
            };
        }

        public override void _Process(double delta)
        {
            if (_music == null || _scrubSlider == null) return;
            if (!_isScrubbing && _music.IsPlaying)
            {
                _scrubSlider.Value = _music.PlaybackPosition;
            }
        }

        private void OnPlayPausedPressed()
        {
            if (_music == null || _playPauseButton == null) return;
            _music.TogglePause();
            _playPauseButton.Text = _music.IsPlaying ? "Pause" : "Play";
        }
    }
}