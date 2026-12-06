namespace SurvivorsGame
{
    using Godot;
    using System.Collections.Generic;
    using System;

    [GlobalClass]
    public partial class AttackComponent : Area2D
    {
        [Export] public float damage { get; set; } = 10f;
        [Export] public float knockback { get; set; } = 10f;
        [Export] public Color hitFlash { get; set; } = default;
        [Export] public float flashDuration { get; set; } = 0.1f;
        [Export] public float DamageInterval { get; set; } = .05f;
        [Export] public bool SingleHit { get; set; } = true;

        public bool crit;
        public event Action<HurtboxComponent> DamageApplied;

        private double damageTimer;
        private readonly HashSet<HurtboxComponent> hurtboxes = new();
        public readonly HashSet<HurtboxComponent> damagedHurtboxes = new();
        private readonly List<HurtboxComponent> _tickBuffer = new();
        private int UniqueHurtboxesEntered;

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
            if (!Monitoring || SingleHit || hurtboxes.Count == 0)
            {
                return;
            }

            damageTimer -= delta;
            if (damageTimer > 0)
            {
                return;
            }

            damageTimer = DamageInterval;

            _tickBuffer.Clear();
            _tickBuffer.AddRange(hurtboxes);

            for (int i = 0; i < _tickBuffer.Count; i++)
            {
                HurtboxComponent hurtbox = _tickBuffer[i];
                if (IsInstanceValid(hurtbox))
                {
                    ApplyDamage(hurtbox);
                }
                else
                {
                    hurtboxes.Remove(hurtbox);
                }
            }
        }

        public int GetHurtBoxEntered()
        {
            return damagedHurtboxes.Count;
        }

        private void ApplyDamage(HurtboxComponent hurtbox)
        {
            if (hurtbox == null || hurtbox.IsInvulnerable)
            {
                return;
            }

            if (SingleHit && damagedHurtboxes.Contains(hurtbox))
            {
                return;
            }

            Attack attack = new Attack
            {
                Damage = damage,
                GlobalPosition = GlobalPosition,
                KnockbackForce = knockback,
                Crit = crit,
                HitFlash = hitFlash,
                FlashDuration = flashDuration
            };

            if (SingleHit)
            {
                damagedHurtboxes.Add(hurtbox);
            }

            hurtbox.TakeDamage(attack);
            DamageApplied?.Invoke(hurtbox);
        }

        public void ClearHash()
        {
            hurtboxes.Clear();
            damagedHurtboxes.Clear();
            _tickBuffer.Clear();
            UniqueHurtboxesEntered = 0;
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

            if (hurtboxes.Add(hurtbox))
            {
                UniqueHurtboxesEntered = hurtboxes.Count;
            }
        }

        private void OnAreaExited(Area2D area)
        {
            if (SingleHit || area is not IHasHurtbox target || target.Hurtbox == null)
            {
                return;
            }

            HurtboxComponent hurtbox = target.Hurtbox;
            hurtboxes.Remove(hurtbox);
            damagedHurtboxes.Remove(hurtbox);
            UniqueHurtboxesEntered = hurtboxes.Count;
        }
    }
}
