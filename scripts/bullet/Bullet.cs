namespace SurvivorsGame
{
    using System;
    using Godot;

    public partial class Bullet : Weapon, IPoolable
    {
        [Export] float RedirectRadius { get; set; } = 48;
        public ProjectileData config;
        public Line2D trail;
        private Sprite2D sprite2D;
        private float traveledDistance = 0f;
        private int hitCount = 0;
        private bool Crit;
        private float FinalDamage;
        public bool Redirect;

        public Action<Bullet> ReturnToPool { get; set; }

        public override void _Ready()
        {
            base._Ready();
            trail = GetNodeOrNull<Line2D>("Sprite2D/Trail");
            sprite2D = GetNodeOrNull<Sprite2D>("Sprite2D");
            if (sprite2D == null)
            {
                GD.PrintErr("Sprite2D not found in Bullet");
            }
            attackComponent.DamageApplied += OnDamageApplied;
        }

        public override void _ExitTree()
        {
            attackComponent.DamageApplied -= OnDamageApplied;
        }


        public void OnSpawn()
        {
            if (config == null || attackComponent == null || sprite2D == null)
            {
                GD.PrintErr($"Cannot Use Bullet: config or attackComponent is null on {Name}!");
                return;
            }

            if (config.ProjectileTexture != null)
            {
                sprite2D.Texture = config.ProjectileTexture;
            }
            if (config.BulletModulate != default)
            {
                sprite2D.Modulate = config.BulletModulate;
            }
            if (config.MaskLayer != -1)
            {
                attackComponent.CollisionMask = 0;
                attackComponent.SetCollisionMaskValue(config.MaskLayer, true);
            }

            Show();
            ProcessMode = ProcessModeEnum.Inherit;
            SetAreaActive(attackComponent, true);

            CallDeferred(Weapon.MethodName.UpdateDamage, config, attackComponent);
            if (config.GetStat("Bounce").CalculateFinal() > 0)
            {
                Redirect = true;
            }
        }


        public override void _PhysicsProcess(double delta)
        {
            Vector2 direction = Vector2.Right.Rotated(Rotation).Normalized();
            Position += direction * config.GetStat("Speed").CalculateFinal() * (float)delta;
            traveledDistance += config.GetStat("Speed").CalculateFinal() * (float)delta;

            if (config.GetStat("MaxTravelDistance").CalculateFinal() < traveledDistance || attackComponent.GetHurtBoxEntered() > config.GetStat("PierceCount").CalculateFinal())
            {
                ReturnToPool?.Invoke(this);
            }
        }

        public void OnDespawn()
        {
            Hide();
            ProcessMode = ProcessModeEnum.Disabled;
            SetAreaActive(attackComponent, false);

            trail?.ClearPoints();
            traveledDistance = 0f;
            hitCount = 0;
            attackComponent.ClearHash();
        }

        private static void SetAreaActive(Area2D area, bool active)
        {
            if (area == null) return;
            area.SetDeferred(Area2D.PropertyName.Monitoring, active);
        }
        private void OnDamageApplied(HurtboxComponent hurtbox)
        {
            Redirection();
            if (config.Statuses.Count == 0) return;
            foreach (StatusEffect effect in config.Statuses)
            {
                hurtbox.SetEffect(effect);
            }
        }

        private void Redirection()
        {
            if (!Redirect) return;
            if (config.GetStat("Bounce").CalculateFinal() < attackComponent.GetHurtBoxEntered())
            {
                Redirect = false;
                return;
            }
            Node2D closestEnemy = null;
            float closestDistSq = float.MaxValue;
            float RedirectRadiusSqrd = RedirectRadius * RedirectRadius;

            for (int i = Enemy._activeEnemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = Enemy._activeEnemies[i];
                if (!IsInstanceValid(enemy))
                {
                    Enemy._activeEnemies.RemoveAt(i);
                    continue;
                }
                if (enemy.hurtbox != null && attackComponent.damagedHurtboxes.Contains(enemy.hurtbox))
                {
                    continue;
                }

                float distSq = GlobalPosition.DistanceSquaredTo(enemy.GlobalPosition);
                if (distSq <= RedirectRadiusSqrd && distSq < closestDistSq)
                {
                    closestDistSq = distSq;
                    closestEnemy = enemy;
                }
            }

            if (closestEnemy != null)
            {
                LookAt(closestEnemy.GlobalPosition);
            }
        }
    }
}
