namespace SurvivorsGame
{
    using Godot.Collections;
    using Godot;


    public partial class Cycle : CanvasModulate
    {
        [Export] private Dictionary<string, Gradient> TimeGradient { get; set; } = new();
        [Export] public string ActiveGradientKey { get; set; } = "Default";
        [Export] public float CycleTimeSeconds { get; set; } = 60f;
        [Export] public float StartingTime { get; set; } = 0f;
        [Export] bool LoopGradients { get; set; } = true;

        private double _currentSeconds;
        private Array<string> _gradientKeys = new();
        private int _currentKeyIndex = 0;


        public override void _Ready()
        {
            if (TimeGradient == null || TimeGradient.Count == 0)
            {
                GD.PrintErr("Gradient not set in Cycle");
                return;
            }

            _gradientKeys = [.. TimeGradient.Keys];

            int foundIndex = _gradientKeys.IndexOf(ActiveGradientKey);
            if (foundIndex >= 0)
            {
                _currentKeyIndex = foundIndex;
            }
            else
            {
                _currentKeyIndex = 0;
                ActiveGradientKey = _gradientKeys[0];
            }

            _currentSeconds = StartingTime / 24.0f * CycleTimeSeconds;
        }

        public override void _Process(double delta)
        {
            if (TimeGradient == null || TimeGradient.Count == 0 || CycleTimeSeconds <= 0f)
            {
                return;
            }

            _currentSeconds += delta;

            if (_currentSeconds >= CycleTimeSeconds)
            {
                _currentSeconds %= CycleTimeSeconds;

                if (LoopGradients && _gradientKeys.Count > 1)
                {
                    _currentKeyIndex = (_currentKeyIndex + 1) % _gradientKeys.Count;
                    ActiveGradientKey = _gradientKeys[_currentKeyIndex];
                }
            }

            if (TimeGradient.TryGetValue(ActiveGradientKey, out Gradient currentGradient))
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