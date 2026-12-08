namespace SurvivorsGame
{
    using Godot;

    public partial class FloatingNumbers : Node2D
    {
        private const double FadeDelay = 0.3;
        private Label _damageLabel;
        private Vector2 _startPosition;
        private Vector2 _targetPosition;
        private double _elapsed;
        private double _movementDuration;
        private double _fadeDuration;
        private bool _animationStarted;

        public void DisplayDamage(Attack attackData, double targetDuration, double duration)
        {
            if (GetChildCount() == 0)
            {
                GD.PrintErr("FloatingNumbers scene is missing its DamageLabel child.");
                QueueFree();
                return;
            }

            _damageLabel = GetChild(0) as Label;
            if (attackData.Crit)
            {
                _damageLabel.AddThemeColorOverride("font_color", Colors.Yellow);
            }
            _damageLabel.SetDeferred("text", FormatDamage(attackData.Damage));
            _startPosition = Position;
            _targetPosition = _startPosition + new Vector2(GD.RandRange(-30, 30), -35);
            _movementDuration = targetDuration;
            _fadeDuration = duration;
            _animationStarted = true;
        }

        public override void _Process(double delta)
        {
            if (!_animationStarted)
            {
                return;
            }

            _elapsed += delta;

            float movementProgress = _movementDuration <= 0
                ? 1f
                : Mathf.Clamp((float)(_elapsed / _movementDuration), 0f, 1f);
            float easedMovement = 1f - Mathf.Pow(1f - movementProgress, 2f);
            Position = _startPosition.Lerp(_targetPosition, easedMovement);

            float fadeProgress = _fadeDuration <= 0
                ? 1f
                : Mathf.Clamp((float)((_elapsed - FadeDelay) / _fadeDuration), 0f, 1f);
            Color color = Modulate;
            Modulate = new Color(color.R, color.G, color.B, 1f - fadeProgress);

            if (_elapsed >= System.Math.Max(_movementDuration, FadeDelay + _fadeDuration))
            {
                QueueFree();
            }
        }

        private static string FormatDamage(float damage)
        {
            int roundedDamage = Mathf.RoundToInt(damage);
            bool isNegative = roundedDamage < 0;
            uint remaining = isNegative ? (uint)(-(long)roundedDamage) : (uint)roundedDamage;
            char[] characters = new char[11];
            int index = characters.Length;

            do
            {
                characters[--index] = (char)('0' + remaining % 10);
                remaining /= 10;
            }
            while (remaining > 0);

            if (isNegative)
            {
                characters[--index] = '-';
            }

            return new string(characters, index, characters.Length - index);
        }
    }
}
