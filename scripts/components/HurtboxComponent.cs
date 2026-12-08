namespace SurvivorsGame
{
    using Godot;

    public interface IHasHurtbox
    {
        HurtboxComponent Hurtbox { get; }
    }
    [GlobalClass]
    public partial class HurtboxComponent : Node
    {
        [Export] public StatusManager StatusManager { get; private set; }
        [Export] public HealthComponent HealthComponent { get; private set; }
        [Export] public double IFrames { get; private set; } = 0.05;

        private double _iFramesTimer;
        private bool _invincible;
        public bool IsInvulnerable => _invincible || _iFramesTimer > 0;

        public override void _Ready()
        {
            SetPhysicsProcess(false);
        }

        public override void _PhysicsProcess(double delta)
        {
            _iFramesTimer -= delta;
            if (_iFramesTimer <= 0)
            {
                SetPhysicsProcess(false);
            }
        }

        public void TakeDamage(Attack attackData)
        {
            if (HealthComponent == null || IsInvulnerable) return;
            HealthComponent.TakeDamage(attackData);
            if (attackData.Damage > 0 && IFrames > 0)
            {
                _iFramesTimer = IFrames;
                SetPhysicsProcess(true);
            }

        }

        public void SetInvincibility(bool state)
        {
            _invincible = state;
        }

        public void SetEffect(StatusEffect effect)
        {
            if (StatusManager == null) return;
            StatusManager.ApplyStatus(effect);
        }
        public void Reset()
        {
            _iFramesTimer = 0;
            _invincible = false;
            SetPhysicsProcess(false);
        }

    }
}

