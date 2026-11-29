namespace SurvivorsGame
{
    using Godot;
    using System.Collections.Generic;
    using System;

    [GlobalClass]
    public partial class AttackComponent : Area2D
    {
        [Export] public float damage = 10f;
        [Export] public float knockback = 10f;
        [Export] public Color hitFlash = default;
        [Export] public float flashDuration = 0.1f;
        [Export] public float DamageInterval = .05f;
        [Export] public bool SingleHit = true;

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
            BodyEntered += OnBodyEntered;
            BodyExited += OnBodyExited;
        }

        public override void _ExitTree()
        {
            BodyEntered -= OnBodyEntered;
            BodyExited -= OnBodyExited;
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

        private void OnBodyEntered(Node2D body)
        {
            if (body is not IHasHurtbox target || target.Hurtbox == null)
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

        private void OnBodyExited(Node2D body)
        {
            if (SingleHit || body is not IHasHurtbox target || target.Hurtbox == null)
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
