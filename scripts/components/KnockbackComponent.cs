namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class KnockbackComponent : Node
    {
        [Export] private HealthComponent HealthComponent { get; set; }
        [Export] private VelocityComponent VelocityComponent { get; set; }
        [Export] private Area2D CharacterBody { get; set; }
        [Export] private double ResetDuration { get; set; } = 10.0;

        private double _timer;
        private int _knockbackCount;

        public override void _Ready()
        {
            if (HealthComponent == null)
            {
                GD.PrintErr("HealthComponent unset in KnockbackComponent");
                return;
            }
            if (VelocityComponent == null)
            {
                GD.PrintErr("VelocityComponent unset in KnockbackComponent");
                return;
            }
            if (CharacterBody == null)
            {
                GD.PrintErr("CharacterBody unset in KnockbackComponent");
                return;
            }

            HealthComponent.FinalDamageEvent += TakeKnockback;
        }

        public override void _ExitTree()
        {
            if (HealthComponent != null)
            {
                HealthComponent.FinalDamageEvent -= TakeKnockback;
            }
        }

        public override void _PhysicsProcess(double delta)
        {
            if (_knockbackCount > 0)
            {
                _timer -= delta;
                if (_timer <= 0)
                {
                    Reset();
                }
            }
        }

        public void Reset()
        {
            _timer = 0;
            _knockbackCount = 0;
        }

        private void TakeKnockback(Attack attackData)
        {
            if (VelocityComponent == null || CharacterBody == null)
            {
                return;
            }

            _timer = ResetDuration;

            Vector2 pushDirection = (CharacterBody.GlobalPosition - attackData.GlobalPosition).Normalized();
            float diminishingMultiplier = 1f / (_knockbackCount * 0.5f + 1f);
            Vector2 knockbackVelocity = pushDirection * attackData.KnockbackForce * diminishingMultiplier;

            _knockbackCount++;
            VelocityComponent.ApplyVelocityChange(knockbackVelocity);
        }
    }
}
