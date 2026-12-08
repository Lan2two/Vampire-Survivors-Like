namespace SurvivorsGame
{
    using Godot;

    public partial class HealthBar : ProgressBar
    {
        [Export] private float BaseSpeed { get; set; } = 5.0f;
        [Export] private float _differenceMultiplier = 0.25f;

        private Player _player;

        public override void _Ready()
        {
            _player = this.GetPlayer();
            if (_player?.HealthComponent != null)
            {
                MaxValue = _player.HealthComponent.MaxHealth;
                Value = _player.HealthComponent.CurrentHealth;
            }
        }

        public override void _Process(double delta)
        {
            if (_player?.HealthComponent == null) return;

            if (_player.HealthComponent.CurrentHealth <= 0)
            {
                Value = 0;
            }

            MaxValue = _player.HealthComponent.MaxHealth;
            double targetHealth = _player.HealthComponent.CurrentHealth;
            double difference = Mathf.Abs(targetHealth - Value);

            double speed = BaseSpeed + (difference * _differenceMultiplier);
            double weight = Mathf.Clamp(delta * speed, 0.0, 1.0);

            Value = Mathf.Lerp(Value, targetHealth, weight);
        }
    }
}
