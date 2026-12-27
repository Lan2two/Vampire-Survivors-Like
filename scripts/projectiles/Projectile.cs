namespace SurvivorsGame
{
    using System;
    using Godot;

    public partial class Projectile : Weapon, IPoolable<Projectile>
    {
        [Export] float RedirectRadius { get; set; } = 48;
        public ProjectileData Config;
        public Line2D Trail;
        private Sprite2D _sprite2D;
        private float _traveledDistance = 0f;
        private int _hitCount = 0;
        private bool _crit;
        private float _finalDamage;
        public bool Redirect;

        private AnimationPlayer _animationPlayer;
        private bool _animated;

        private float _speed;
        private float _maxTravelDistance;
        private float _pierceCount;
        private float _bounceCount;
        private uint _defaultCollisionMask;
        private Texture2D _defaultProjectileTexture;

        public Action<Projectile> ReturnToPool { get; set; }

        public override void _Ready()
        {
            base._Ready();
            Trail = GetNodeOrNull<Line2D>("Sprite2D/Trail");
            _animationPlayer = GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
            _sprite2D = GetNodeOrNull<Sprite2D>("Sprite2D");
            if (_sprite2D == null)
            {
                GD.PrintErr("Sprite2D not found in Projectile");
            }
            else
            {
                _defaultProjectileTexture = _sprite2D.Texture;
            }

            _animated = _animationPlayer != null && _animationPlayer.HasAnimation("attack");
            if (_animated)
            {
                _animationPlayer.AnimationFinished += OnAnimationFinished;
            }
            if (AttackComponent != null)
            {
                AttackComponent.DamageApplied += OnDamageApplied;
            }
            _defaultCollisionMask = AttackComponent?.CollisionMask ?? 0;
        }

        public override void _ExitTree()
        {
            if (AttackComponent != null)
            {
                AttackComponent.DamageApplied -= OnDamageApplied;
            }
            if (_animated && IsInstanceValid(_animationPlayer))
            {
                _animationPlayer.AnimationFinished -= OnAnimationFinished;
            }
        }

        public void OnSpawn()
        {
            if (Config == null || AttackComponent == null || _sprite2D == null)
            {
                GD.PrintErr($"Cannot Use Projectile: config or attackComponent is null on {Name}!");
                return;
            }

            _sprite2D.Texture = Config.ProjectileTexture ?? _defaultProjectileTexture;
            _sprite2D.Modulate = Config.BulletModulate == default ? Colors.White : Config.BulletModulate;

            AttackComponent.CollisionMask = Config.MaskLayer == -1
                ? _defaultCollisionMask
                : 0;
            if (Config.MaskLayer != -1)
            {
                AttackComponent.SetCollisionMaskValue(Config.MaskLayer, true);
            }

            Trail?.ClearPoints();
            Show();
            ProcessMode = ProcessModeEnum.Inherit;
            SetAreaActive(AttackComponent, true);

            CallDeferred(Weapon.MethodName.UpdateDamage, Config, AttackComponent);
            _speed = Config.GetStat("Speed").CalculateFinal();
            _maxTravelDistance = Config.GetStat("MaxTravelDistance").CalculateFinal();
            _pierceCount = Config.GetStat("PierceCount").CalculateFinal();
            _bounceCount = Config.GetStat("Bounce").CalculateFinal();
            Redirect = _bounceCount > 0;


            if (_animated)
            {
                _animationPlayer.SpeedScale = Config.GetStat("AttackSpeed").CalculateFinal();
                _animationPlayer.Play("attack");
            }
        }

        private void OnAnimationFinished(StringName animName)
        {
            if (animName == "attack")
            {
                ReturnToPool?.Invoke(this);
            }
        }

        public override void _PhysicsProcess(double delta)
        {
            if (_animated) return;

            Vector2 direction = Vector2.Right.Rotated(Rotation).Normalized();
            float step = _speed * (float)delta;
            Position += direction * step;
            _traveledDistance += step;

            if (_maxTravelDistance < _traveledDistance || AttackComponent.GetHurtBoxEntered() > _pierceCount)
            {
                ReturnToPool?.Invoke(this);
            }
        }

        public void OnDespawn()
        {
            if (_animated)
            {
                _animationPlayer.Stop();
            }
            Hide();
            ProcessMode = ProcessModeEnum.Disabled;
            SetAreaActive(AttackComponent, false);

            Trail?.ClearPoints();
            _traveledDistance = 0f;
            _hitCount = 0;
            AttackComponent.ClearHash();
        }

        private static void SetAreaActive(Area2D area, bool active)
        {
            if (area == null) return;
            area.SetDeferred(Area2D.PropertyName.Monitoring, active);
        }

        private void OnDamageApplied(HurtboxComponent hurtbox)
        {
            Redirection();
            if (Config.Statuses.Count == 0) return;
            foreach (StatusEffect effect in Config.Statuses)
            {
                hurtbox.SetEffect(effect);
            }
        }

        private void Redirection()
        {
            if (!Redirect) return;
            if (_bounceCount < AttackComponent.GetHurtBoxEntered())
            {
                Redirect = false;
                return;
            }
            Node2D closestEnemy = null;
            float closestDistSq = float.MaxValue;
            float redirectRadiusSqrd = RedirectRadius * RedirectRadius;

            for (int i = Enemy.ActiveEnemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = Enemy.ActiveEnemies[i];
                if (!IsInstanceValid(enemy))
                {
                    Enemy.ActiveEnemies.RemoveAt(i);
                    continue;
                }
                if (enemy.Hurtbox != null && AttackComponent.DamagedHurtboxes.Contains(enemy.Hurtbox))
                {
                    continue;
                }

                float distSq = GlobalPosition.DistanceSquaredTo(enemy.GlobalPosition);
                if (distSq <= redirectRadiusSqrd && distSq < closestDistSq)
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