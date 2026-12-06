namespace SurvivorsGame
{
    using Godot;

    public partial class HealthBar : ProgressBar
    {
        [Export] private float _baseSpeed { get; set; } = 5.0f;
        [Export] private float _differenceMultiplier = 0.25f;

        private Player _player;

        public override void _Ready()
        {
            _player = this.GetPlayer();
            if (_player?.healthComponent != null)
            {
                MaxValue = _player.healthComponent.maxHealth;
                Value = _player.healthComponent.currentHealth;
            }
        }

        public override void _Process(double delta)
        {
            if (_player?.healthComponent == null) return;

            if (_player.healthComponent.currentHealth <= 0)
            {
                Value = 0;
            }

            MaxValue = _player.healthComponent.maxHealth;
            double targetHealth = _player.healthComponent.currentHealth;
            double difference = Mathf.Abs(targetHealth - Value);

            double speed = _baseSpeed + (difference * _differenceMultiplier);
            double weight = Mathf.Clamp(delta * speed, 0.0, 1.0);

            Value = Mathf.Lerp(Value, targetHealth, weight);
        }
    }
}
