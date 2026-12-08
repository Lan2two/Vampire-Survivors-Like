namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class Shocked : StatusEffect
    {
        [Export] private float InitialDamage { get; set; } = 5f;
        [Export] private float TickDamage { get; set; } = 2f;
        [Export] public override float TickInterval { get; set; } = 2f;
        [Export] private float SpeedMultiplier { get; set; } = 1f;
        [Export] private float AccelMultiplier { get; set; } = 0.2f;
        public override string StatusName { get; set; } = "Shocked";

        private VelocityComponent _velocity;
        private HealthComponent _health;
        private readonly Attack _attack = new Attack()
        {
            HitFlash = Colors.Yellow
        };

        public void Shock()
        {
            if (IsInstanceValid(_velocity))
            {
                _velocity.Stop();
            }
            if (IsInstanceValid(_health))
            {
                _health.TakeDamage(_attack);
            }
        }

        public override void OnInflict(Node node)
        {
            if (!IsInstanceValid(node)) return;
            _velocity = node.GetComponent<VelocityComponent>();
            _health = node.GetComponent<HealthComponent>();

            if (IsInstanceValid(_velocity))
            {
                _velocity.SetModifier(StatusName, speedMult: SpeedMultiplier, accelMult: AccelMultiplier);
            }

            _attack.Damage = InitialDamage;
            Shock();
        }

        public override void OnTick(Node target)
        {
            _attack.Damage = TickDamage;
            Shock();
        }

        public override void OnExpire(Node target)
        {
            if (IsInstanceValid(_velocity))
            {
                _velocity.RemoveModifier(StatusName);
            }
        }
    }
}
