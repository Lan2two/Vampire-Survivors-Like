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
        [Export] public StatusManager statusManager { get; private set; }
        [Export] public HealthComponent healthComponent { get; private set; }
        [Export] public double iFrames { get; private set; } = 0.05;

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
            if (healthComponent == null || IsInvulnerable) return;
            healthComponent.TakeDamage(attackData);
            if (attackData.Damage > 0 && iFrames > 0)
            {
                _iFramesTimer = iFrames;
                SetPhysicsProcess(true);
            }

        }

        public void SetInvincibility(bool state)
        {
            _invincible = state;
        }

        public void SetEffect(StatusEffect effect)
        {
            if (statusManager == null) return;
            statusManager.ApplyStatus(effect);
        }
        public void Reset()
        {
            _iFramesTimer = 0;
            _invincible = false;
            SetPhysicsProcess(false);
        }

    }
}

