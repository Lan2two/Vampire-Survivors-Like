namespace SurvivorsGame
{
    using Godot;

    public partial class HealthBar : ProgressBar
    {
        [Export] private float BaseSpeed { get; set; } = 5.0f;
        [Export] private float _differenceMultiplier = 0.25f;

        private double _targetHealth;
        private HealthComponent _healthComponent;

        public override void _Ready()
        {
            SetProcess(false);

            Player player = this.GetPlayer();
            if (player?.HealthComponent == null) return;
            _healthComponent = player.HealthComponent;

            MaxValue = _healthComponent.MaxHealth;
            Value = _healthComponent.CurrentHealth;

            _healthComponent.HealthChange += OnHealthChange;
        }

        public override void _ExitTree()
        {
            if (_healthComponent != null)
            {
                _healthComponent.HealthChange -= OnHealthChange;
            }
        }


        private void OnHealthChange(float currentHealth, float maxHealth)
        {
            MaxValue = maxHealth;
            _targetHealth = currentHealth;

            if (_targetHealth <= 0)
            {
                Value = 0;
                return;
            }

            SetProcess(true);
        }

        public override void _Process(double delta)
        {
            if (_healthComponent == null) return;

            double difference = Mathf.Abs(_targetHealth - Value);

            if (difference < 0.05)
            {
                Value = _targetHealth;
                SetProcess(false);
                return;
            }

            double speed = BaseSpeed + (difference * _differenceMultiplier);
            double weight = Mathf.Clamp(delta * speed, 0.0, 1.0);
            Value = Mathf.Lerp(Value, _targetHealth, weight);
        }
    }
}
