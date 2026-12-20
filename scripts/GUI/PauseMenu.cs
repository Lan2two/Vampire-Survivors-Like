namespace SurvivorsGame
{
    using Godot;

    public partial class PauseMenu : Control
    {
        private Button _resumeButton;
        private Button _restartButton;
        private Button _mainMenuButton;
        private Label _pauseLabel;
        private bool _paused;
        private Tween _tween;

        public static bool PauseOnFocusLoss { get; set; } = true;

        public override void _Ready()
        {
            _resumeButton = GetNodeOrNull<Button>("%ResumeButton");
            _restartButton = GetNodeOrNull<Button>("%RestartButton");
            _mainMenuButton = GetNodeOrNull<Button>("%MainMenuButton");
            _pauseLabel = GetNodeOrNull<Label>("PauseLabel");
            if (_restartButton == null)
            {
                GD.PrintErr("RestartButton not found in PauseMenu");
                return;
            }
            if (_mainMenuButton == null)
            {
                GD.PrintErr("MainMenuButton not found in PauseMenu");
                return;
            }
            if (_pauseLabel == null)
            {
                GD.PrintErr("PauseLabel not found in PauseMenu");
                return;
            }
            _resumeButton.Pressed += ResumeButton;
            _restartButton.Pressed += RestartButton;
            _mainMenuButton.Pressed += MainMenuButton;
        }

        public override void _ExitTree()
        {
            if (_restartButton != null)
            {
                _restartButton.Pressed -= RestartButton;
            }
            if (_mainMenuButton != null)
            {
                _mainMenuButton.Pressed -= MainMenuButton;
            }
        }

        public override void _Input(InputEvent @event)
        {
            if (Input.IsActionJustPressed("pause"))
            {
                PauseGame(!_paused);
            }
        }

        public override void _Notification(int what)
        {
            if (!PauseOnFocusLoss || !GameSettings.AutoPause) return;
            if (what == NotificationApplicationFocusOut || what == NotificationWMWindowFocusOut)
            {
                AutoPause();
            }
        }

        private void AutoPause()
        {
            if (_paused || !IsInsideTree() || GetTree().Paused) return;
            PauseGame(true);
        }

        private void ResumeButton()
        {
            PauseGame(false);
        }

        private void RestartButton()
        {
            if (!IsInsideTree()) return;
            SceneLoader.Instance.LoadScene("res://scenes/Game.tscn", true);
        }

        private void MainMenuButton()
        {
            if (!IsInsideTree()) return;
            SceneLoader.Instance.LoadScene("res://scenes/start_menu.tscn");
        }

        private void PauseGame(bool state)
        {
            GetTree().Paused = state;
            this.PopTween(ref _tween, state);
            if (state)
            {
                ProcessMode = ProcessModeEnum.Always;
            }
            else
            {
                ProcessMode = ProcessModeEnum.Pausable;
            }
        }
    }
}