namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    public partial class Cycle : CanvasModulate
    {
        [Export] private Dictionary<string, Gradient> TimeGradient { get; set; } = new();
        [Export] private string ActiveGradient { get; set; } = "Default";
        [Export] public float CycleTimeSeconds { get; private set; } = 60f;
        [Export] public float StartingTime { get; private set; } = 0f;
        [Export] private bool LoopGradient { get; set; }

        private double _currentSeconds;
        private Array<string> _gradientKeys = new();
        private int _currentKeyIndex = 0;

        public override void _Ready()
        {
            if (TimeGradient == null)
            {
                GD.PrintErr("Gradient not set in Cycle");
            }

            CycleTimeSeconds *= 2;
            _currentSeconds = StartingTime / 24.0f * CycleTimeSeconds;

            _gradientKeys = [.. TimeGradient.Keys];

            int foundIndex = _gradientKeys.IndexOf(ActiveGradient);
            if (foundIndex >= 0)
            {
                _currentKeyIndex = foundIndex;
            }
            else
            {
                _currentKeyIndex = 0;
                ActiveGradient = _gradientKeys[0];
            }
        }

        public override void _Process(double delta)
        {
            if (TimeGradient == null || TimeGradient.Count == 0 || CycleTimeSeconds <= 0f) return;

            _currentSeconds += delta;
            if (_currentSeconds >= CycleTimeSeconds)
            {
                _currentSeconds %= CycleTimeSeconds;

                if (LoopGradient && _gradientKeys.Count > 1)
                {
                    _currentKeyIndex = (_currentKeyIndex + 1) % _gradientKeys.Count;
                    ActiveGradient = _gradientKeys[_currentKeyIndex];
                }
            }

            if (TimeGradient.TryGetValue(ActiveGradient, out Gradient currentGradient))
            {
                Color = currentGradient.Sample(GetTimePercent());
            }
        }

        public float GetTimePercent()
        {
            if (CycleTimeSeconds <= 0f) return 0f;
            return (float)(_currentSeconds / CycleTimeSeconds);
        }
    }
}