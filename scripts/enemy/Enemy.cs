namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Collections.Generic;

    public partial class Enemy : Area2D, IPoolable, IHasHurtbox
    {
        [Export] private float DespawnRadius { get; set; } = 420f;
        public float HurtboxRadius = 6;
        public float CurrentRadius;
        public float XpAmount = 1f;
        public float CoinAmount = 5f;
        public AnimatedSprite2D AnimatedSprite;
        public CollisionShape2D Collisionbox;
        public HealthComponent HealthComponent;
        public VelocityComponent VelocityComponent;
        public EnemyDeath EnemyDeath;
        public StateMachine StateMachine;
        public KnockbackComponent KnockbackComponent;
        public StatusManager StatusManager;
        public HurtboxComponent HurtboxComponent;
        public HurtboxComponent Hurtbox => HurtboxComponent;
        public AttackLauncher AttackLauncher;

        private static int _alive = 0;
        public static int Alive
        {
            get => _alive;
            set
            {
                if (_alive == value) return;
                _alive = value;
                AliveUpdate?.Invoke();
            }
        }
        public static int DespawnCounter = 0;

        public bool IsActive { get; private set; }
        public Action<Enemy> ReturnToPool { get; set; }
        public static Action AliveUpdate { get; set; }

        private uint _defaultLayer;
        private uint _defaultMask;
        private float _baseRadius;

        private double _timer;

        public static readonly List<Enemy> ActiveEnemies = new();

        public override void _Ready()
        {
            _defaultLayer = CollisionLayer;
            _defaultMask = CollisionMask;

            AnimatedSprite = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
            Collisionbox = GetNodeOrNull<CollisionShape2D>("CollisionShape2D");
            HealthComponent = GetNodeOrNull<HealthComponent>("HealthComponent");
            VelocityComponent = GetNodeOrNull<VelocityComponent>("VelocityComponent");
            StateMachine = GetNodeOrNull<StateMachine>("StateMachine");
            EnemyDeath = GetNodeOrNull<EnemyDeath>("StateMachine/Death");
            KnockbackComponent = GetNodeOrNull<KnockbackComponent>("KnockbackComponent");
            StatusManager = GetNodeOrNull<StatusManager>("StatusManager");
            HurtboxComponent = GetNodeOrNull<HurtboxComponent>("HurtboxComponent");
            AttackLauncher = GetNodeOrNull<AttackLauncher>("AttackLauncher");

            if (Collisionbox?.Shape is CircleShape2D circle)
            {
                Collisionbox.Shape = (Shape2D)circle.Duplicate();
                _baseRadius = circle.Radius;
            }

            if (HealthComponent != null)
            {
                HealthComponent.FinalDamageEvent += TrackDamage;
            }

            if (AttackLauncher != null)
            {
                AttackLauncher.Visible = false;
                AttackLauncher.Monitoring = false;
                AttackLauncher.ProcessMode = ProcessModeEnum.Disabled;
            }
        }

        public override void _ExitTree()
        {
            ActiveEnemies.Remove(this);
            if (HealthComponent != null) HealthComponent.FinalDamageEvent -= TrackDamage;
            if (IsActive) Alive--;
        }

        public void OnSpawn() => SetActive(true);
        public void OnDespawn() => SetActive(false);

        public void Despawn()
        {
            if (IsActive) ReturnToPool?.Invoke(this);
        }

        public override void _PhysicsProcess(double delta)
        {
            _timer -= delta;
            if (_timer > 0) return;
            _timer = 1;
            if (GlobalPosition.DistanceSquaredTo(this.GetPlayer().GlobalPosition) > DespawnRadius * DespawnRadius)
            {
                DespawnCounter++;
                Despawn();
            }
        }

        private void SetActive(bool active)
        {
            if (IsActive != active)
            {
                IsActive = active;
                Alive += active ? 1 : -1;
            }

            Visible = active;
            SetDeferred(Node.PropertyName.ProcessMode, (int)(active ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled));
            if (active)
            {
                AddToGroup("enemies");
                Monitorable = true;
                if (_defaultLayer != 0) CollisionLayer = _defaultLayer;
                if (_defaultMask != 0) CollisionMask = _defaultMask;
                EnemyDeath?.Reset();
                StateMachine?.Reset();
                KnockbackComponent?.Reset();
                HurtboxComponent?.Reset();
                if (!ActiveEnemies.Contains(this))
                {
                    ActiveEnemies.Add(this);
                }
            }
            else
            {
                if (AttackLauncher != null)
                {
                    AttackLauncher.Reset();
                    AttackLauncher.Visible = false;
                    AttackLauncher.Monitoring = false;
                    AttackLauncher.ProcessMode = ProcessModeEnum.Disabled;
                }
                StatusManager?.ActiveStatuses.Clear();
                RemoveFromGroup("enemies");
                ActiveEnemies.Remove(this);
                Monitorable = false;
                CollisionLayer = 0;
                CollisionMask = 0;
            }

            VelocityComponent?.Stop();
            ToggleColliders(this, active);

            if (active && AttackLauncher != null)
            {
                AttackLauncher.Monitoring = false;
            }
        }



        private static void ToggleColliders(Node root, bool active)
        {
            foreach (Node child in root.GetChildren())
            {
                if (child is CollisionShape2D shape)
                {
                    shape.Disabled = !active;
                }
                else if (child is Area2D area)
                {
                    area.Monitoring = active;
                    area.Monitorable = area is AttackComponent ? false : active;
                }
                if (child.GetChildCount() > 0) ToggleColliders(child, active);
            }
        }

        public void SetStats(float hp = 15f, float defense = 0, float maxSpeed = 25f, float coinAmount = 2f, float xpAmount = 2f, float scale = 1f, Color color = default, bool hasLauncher = false)
        {
            if (HealthComponent == null || VelocityComponent == null || AnimatedSprite == null) return;

            float safeScale = scale <= 0f ? 1f : scale;
            HealthComponent.MaxHealth = hp;
            HealthComponent.CurrentHealth = hp;
            HealthComponent.Defense = defense;
            VelocityComponent.SetMaxSpeed(maxSpeed);
            AnimatedSprite.Modulate = color == default ? Colors.White : color;
            CoinAmount = coinAmount;
            XpAmount = xpAmount;

            CurrentRadius = HurtboxRadius * safeScale;

            if (hasLauncher)
            {
                AttackLauncher.Visible = true;
                AttackLauncher.ProcessMode = ProcessModeEnum.Inherit;
                AttackLauncher.Monitoring = true;
                AttackLauncher.Reset();
            }
            else
            {
                AttackLauncher.Visible = false;
                AttackLauncher.Monitoring = false;
                AttackLauncher.ProcessMode = ProcessModeEnum.Disabled;
            }

            foreach (Node child in GetChildren())
            {
                if (child is Node2D node2D)
                {
                    node2D.Scale = new Vector2(safeScale, safeScale);
                }
            }
        }

        private void TrackDamage(Attack attack) => Stats.CurrentData.DamageDealt += attack.Damage;
    }
}
