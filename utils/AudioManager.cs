namespace SurvivorsGame
{
    using Godot;

    public partial class AudioManager : Node
    {
        [Export] public float Volumelevel { get; set; } = 1.0f;

        private AudioStreamPlayer2D _playerAudio;
        private bool _subscribedToEvents = false;

        public override void _Ready()
        {
            EventBus.ShakeCameraEvent += OnShake;
            EventBus.EntityDamaged += OnHit;
            EventBus.EntityDied += OnDeath;
            EventBus.LootDropped += OnLoot;
            EventBus.LevelUp += OnLevel;
        }

        private void OnShake(float trauma) { }
        private void OnHit() { }
        private void OnDeath() { }
        private void OnLoot() { }
        private void OnLevel() { }
    }
}