namespace SurvivorsGame
{
    using System;

    using Godot;

    public partial class GameTime : Control
    {
        private Label _timeLabel;
        private Timer _gameTimer;

        public static event Action<string> GameDurationTimeout;

        public override void _Ready()
        {
            _timeLabel = GetNodeOrNull<Label>("TimeLabel");
            _gameTimer = GetNodeOrNull<Timer>("GameTimer");
            if (_timeLabel == null)
            {
                GD.PrintErr("TimeLabel not found in Timer");
                return;
            }
            if (_gameTimer == null)
            {
                GD.PrintErr("GameTimer not found in Timer");
                return;
            }
            _gameTimer.Timeout += OnTimeOut;
            UpdateLabel();
        }

        public override void _ExitTree()
        {
            if (_gameTimer != null)
            {
                _gameTimer.Timeout -= OnTimeOut;
            }
        }

        private void OnTimeOut()
        {
            Stats.CurrentData.Seconds++;
            UpdateLabel();
            if (Stats.CurrentData.Seconds == GameContainer.GameDurationSeconds)
            {
                GameDurationTimeout?.Invoke("You Win!");
            }
        }

        private void UpdateLabel()
        {
            int minutes = Stats.CurrentData.Seconds / 60;
            int seconds = Stats.CurrentData.Seconds % 60;

            _timeLabel.Text = $"{minutes:D2}:{seconds:D2}";
        }

    }
}