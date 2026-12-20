namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class HitShakeComponent : Node
    {
        [Export] private HealthComponent HealthComponent { get; set; }

        [ExportGroup("Rate Limit")]
        [Export] private float Cooldown { get; set; } = 0.6f;
        [Export] private float ResetAfter { get; set; } = 0.8f;

        [ExportGroup("Strength")]
        [Export] private float MinTrauma { get; set; } = 0.2f;
        [Export] private float MaxTrauma { get; set; } = 0.4f;
        [Export] private float TraumaPerHealthFraction { get; set; } = 1f;

        private ulong _nextShakeMsec;
        private ulong _lastHitMsec;
        private float _pooledDamage;

        public override void _Ready()
        {
            if (HealthComponent == null)
            {
                GD.PrintErr("HealthComponent not assigned in HitShakeComponent");
                return;
            }

            HealthComponent.FinalDamageEvent += OnDamaged;
        }

        public override void _ExitTree()
        {
            if (HealthComponent != null)
            {
                HealthComponent.FinalDamageEvent -= OnDamaged;
            }
        }

        private void OnDamaged(Attack attack)
        {
            if (attack.Damage <= 0f) return;

            ulong now = Time.GetTicksMsec();

            if (now - _lastHitMsec > (ulong)(ResetAfter * 1000))
            {
                _pooledDamage = 0f;
            }
            _lastHitMsec = now;
            _pooledDamage += attack.Damage;

            if (now < _nextShakeMsec) return;

            float fractionLost = _pooledDamage / Mathf.Max(1f, HealthComponent.MaxHealth);
            float trauma = Mathf.Clamp(MinTrauma + fractionLost * TraumaPerHealthFraction, MinTrauma, MaxTrauma);
            EventBus.InvokeCameraShake(trauma);

            _pooledDamage = 0f;
            _nextShakeMsec = now + (ulong)(Cooldown * 1000f);
        }
    }
}