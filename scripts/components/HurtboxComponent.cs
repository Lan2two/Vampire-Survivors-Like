namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class HurtboxComponent : Area2D
    {
        [Export] public StatusManager statusManager;
        [Export] public HealthComponent healthComponent;
        [Export] public double iFrames = 0.05;
        private double _iFramesTimer;
        private CollisionShape2D _hurtboxShape;
        private bool invincible;
        public override void _Ready()
        {
            _hurtboxShape = GetNodeOrNull<CollisionShape2D>("CollisionShape2D");
            if (_hurtboxShape == null)
            {
                GD.PrintErr("HurtboxShape not found in HurtboxComponent");
                return;
            }
            _iFramesTimer = iFrames;
        }

        public override void _PhysicsProcess(double delta)
        {
            _iFramesTimer -= delta;
            if (_iFramesTimer > 0 || invincible)
            {
                return;
            }
            SetiFrames(false);
        }

        public void TakeDamage(Attack attackData)
        {
            if (healthComponent != null)
            {
                healthComponent.TakeDamage(attackData);
                if (attackData.Damage <= 0 || invincible)
                {
                    return;
                }
                SetiFrames(true);
                _iFramesTimer = iFrames;
            }
        }

        private void SetiFrames(bool state)
        {
            _hurtboxShape.SetDeferred(CollisionShape2D.PropertyName.Disabled, state);
        }

        public void SetInvincibility(bool state)
        {
            invincible = state;
            _hurtboxShape.SetDeferred(CollisionShape2D.PropertyName.Disabled, state);
        }

        public void SetEffect(StatusEffect effect)
        {
            if (statusManager == null) return;
            statusManager.ApplyStatus(effect);
        }
    }
}

