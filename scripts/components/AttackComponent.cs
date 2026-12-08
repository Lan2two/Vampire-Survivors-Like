namespace SurvivorsGame
{
    using Godot;
    using System.Collections.Generic;
    using System;

    [GlobalClass]
    public partial class AttackComponent : Area2D
    {
        [Export] public float Damage { get; set; } = 10f;
        [Export] public float Knockback { get; set; } = 10f;
        [Export] public Color HitFlash { get; set; } = default;
        [Export] public float FlashDuration { get; set; } = 0.1f;
        [Export] public float DamageInterval { get; set; } = .05f;
        [Export] public bool SingleHit { get; set; } = true;

        public bool Crit;
        public event Action<HurtboxComponent> DamageApplied;

        private double _damageTimer;
        private readonly HashSet<HurtboxComponent> _hurtboxes = new();
        public readonly HashSet<HurtboxComponent> DamagedHurtboxes = new();
        private readonly List<HurtboxComponent> _tickBuffer = new();
        private int _uniqueHurtboxesEntered;

        public override void _Ready()
        {
            Monitorable = false;
            AreaEntered += OnAreaEntered;
            AreaExited += OnAreaExited;
        }

        public override void _ExitTree()
        {
            AreaEntered -= OnAreaEntered;
            AreaExited -= OnAreaExited;
        }

        public void SetAttackMonitoring(bool enabled)
        {
            Monitoring = enabled;
        }

        public override void _PhysicsProcess(double delta)
        {
            if (!Monitoring || SingleHit || _hurtboxes.Count == 0)
            {
                return;
            }

            _damageTimer -= delta;
            if (_damageTimer > 0)
            {
                return;
            }

            _damageTimer = DamageInterval;

            _tickBuffer.Clear();
            _tickBuffer.AddRange(_hurtboxes);

            for (int i = 0; i < _tickBuffer.Count; i++)
            {
                HurtboxComponent hurtbox = _tickBuffer[i];
                if (IsInstanceValid(hurtbox))
                {
                    ApplyDamage(hurtbox);
                }
                else
                {
                    _hurtboxes.Remove(hurtbox);
                }
            }
        }

        public int GetHurtBoxEntered()
        {
            return DamagedHurtboxes.Count;
        }

        private void ApplyDamage(HurtboxComponent hurtbox)
        {
            if (hurtbox == null || hurtbox.IsInvulnerable)
            {
                return;
            }

            if (SingleHit && DamagedHurtboxes.Contains(hurtbox))
            {
                return;
            }

            Attack attack = new Attack
            {
                Damage = Damage,
                GlobalPosition = GlobalPosition,
                KnockbackForce = Knockback,
                Crit = Crit,
                HitFlash = HitFlash,
                FlashDuration = FlashDuration
            };

            if (SingleHit)
            {
                DamagedHurtboxes.Add(hurtbox);
            }

            hurtbox.TakeDamage(attack);
            DamageApplied?.Invoke(hurtbox);
        }

        public void ClearHash()
        {
            _hurtboxes.Clear();
            DamagedHurtboxes.Clear();
            _tickBuffer.Clear();
            _uniqueHurtboxesEntered = 0;
        }

        private void OnAreaEntered(Area2D area)
        {
            if (area is not IHasHurtbox target || target.Hurtbox == null)
            {
                return;
            }

            HurtboxComponent hurtbox = target.Hurtbox;

            if (SingleHit)
            {
                ApplyDamage(hurtbox);
                return;
            }

            if (_hurtboxes.Add(hurtbox))
            {
                _uniqueHurtboxesEntered = _hurtboxes.Count;
            }
        }

        private void OnAreaExited(Area2D area)
        {
            if (SingleHit || area is not IHasHurtbox target || target.Hurtbox == null)
            {
                return;
            }

            HurtboxComponent hurtbox = target.Hurtbox;
            _hurtboxes.Remove(hurtbox);
            DamagedHurtboxes.Remove(hurtbox);
            _uniqueHurtboxesEntered = _hurtboxes.Count;
        }
    }
}
