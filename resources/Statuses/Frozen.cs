namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class Frozen : StatusEffect
    {
        [Export] private float Damage { get; set; } = 5f;
        [Export] private float SpeedMultiplier { get; set; } = 0.1f;
        [Export] private float AccelMultiplier { get; set; } = 0.1f;
        public override string StatusName { get; set; } = "Freeze";
        private Color _freezeColor = Colors.Blue;

        private VelocityComponent _velocity;
        private HealthComponent _health;
        private Color _initialModulate;
        private bool _isActive = false;
        private Tween _flashTween;

        public override void OnInflict(Node node)
        {
            if (!IsInstanceValid(node)) return;
            _velocity = node.GetComponent<VelocityComponent>();
            _health = node.GetComponent<HealthComponent>();

            if (IsInstanceValid(_velocity))
            {
                _velocity.SetModifier(StatusName, speedMult: SpeedMultiplier, accelMult: AccelMultiplier);
                _velocity.Stop();
            }

            if (IsInstanceValid(_health))
            {
                Attack attack = new Attack()
                {
                    Damage = Damage,
                    HitFlash = Colors.Blue,
                    FlashDuration = (float)Duration
                };
                if (Damage != 0)
                {
                    _health.TakeDamage(attack);
                }
            }

            if (node is Node2D node2D)
            {
                if (!_isActive)
                {
                    _initialModulate = node2D.Modulate;
                    _isActive = true;
                }

                if (_flashTween != null && IsInstanceValid(_flashTween))
                {
                    _flashTween.Kill();
                }

                _flashTween = node2D.CreateTween();
                _flashTween.TweenProperty(node2D, "modulate", _freezeColor, 0.1)
                    .SetTrans(Tween.TransitionType.Sine)
                    .SetEase(Tween.EaseType.InOut);
                _flashTween.TweenProperty(node2D, "modulate", _initialModulate, (float)Duration)
                    .SetTrans(Tween.TransitionType.Sine)
                    .SetEase(Tween.EaseType.InOut);
            }
        }

        public override void OnExpire(Node node)
        {
            _isActive = false;
            if (!IsInstanceValid(node)) return;

            if (IsInstanceValid(_velocity))
            {
                _velocity.RemoveModifier(StatusName);
            }

            if (_flashTween != null && IsInstanceValid(_flashTween))
            {
                _flashTween.Kill();
            }

            if (node is Node2D node2D)
            {
                node2D.Modulate = _initialModulate;
            }
        }
    }
}
