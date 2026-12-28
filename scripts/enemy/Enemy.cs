namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;
    using System;
    using System.Collections.Generic;

    public partial class Enemy : Area2D, IPoolable<Enemy>, IHasHurtbox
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
        public LootComponent LootComponent;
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
        public static event Action AliveUpdate;

        private uint _defaultLayer;
        private uint _defaultMask;
        private float _baseRadius;

        private double _timer;
        private Player _player;

        private readonly List<CollisionShape2D> _shapes = new();
        private readonly List<Area2D> _areas = new();
        private readonly List<Node2D> _scaledChildren = new();

        public static readonly List<Enemy> ActiveEnemies = new();
        private int _activeIndex = -1;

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
            LootComponent = GetNodeOrNull<LootComponent>("LootComponent");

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

            CacheChildren(this);
            foreach (Node child in GetChildren())
            {
                if (child is Node2D node2D) _scaledChildren.Add(node2D);
            }
        }

        private void CacheChildren(Node root)
        {
            foreach (Node child in root.GetChildren())
            {
                if (child is CollisionShape2D shape)
                {
                    _shapes.Add(shape);
                }
                else if (child is Area2D area)
                {
                    _areas.Add(area);
                }
                if (child.GetChildCount() > 0) CacheChildren(child);
            }
        }

        public override void _ExitTree()
        {
            UnregisterActive();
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
            if (!IsInstanceValid(_player)) _player = this.GetPlayer();
            if (_player == null) return;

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
                RegisterActive();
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
                StatusManager?.ClearAll();
                RemoveFromGroup("enemies");
                UnregisterActive();
                Monitorable = false;
                CollisionLayer = 0;
                CollisionMask = 0;
            }

            VelocityComponent?.Stop();
            ToggleColliders(active);

            if (active && AttackLauncher != null)
            {
                AttackLauncher.Monitoring = false;
            }
        }

        private void RegisterActive()
        {
            if (_activeIndex >= 0) return;

            _activeIndex = ActiveEnemies.Count;
            ActiveEnemies.Add(this);
        }

        private void UnregisterActive()
        {
            if (_activeIndex < 0) return;

            int last = ActiveEnemies.Count - 1;
            Enemy moved = ActiveEnemies[last];
            ActiveEnemies[_activeIndex] = moved;
            moved._activeIndex = _activeIndex;
            ActiveEnemies.RemoveAt(last);
            _activeIndex = -1;
        }

        private void ToggleColliders(bool active)
        {
            foreach (CollisionShape2D shape in _shapes)
            {
                shape.Disabled = !active;
            }

            foreach (Area2D area in _areas)
            {
                area.Monitoring = active;
                area.Monitorable = area is AttackComponent ? false : active;
            }
        }

        public void SetStats(float hp = 15f, float defense = 0, float maxSpeed = 25f, float coinAmount = 2f,
        float xpAmount = 2f, float scale = 1f, Array<PackedScene> itemDrops = null, Color color = default, bool hasLauncher = false)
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
            LootComponent.LootTable.AddRange(itemDrops);

            CurrentRadius = HurtboxRadius * safeScale;

            if (AttackLauncher != null)
            {
                AttackLauncher.Visible = hasLauncher;
                AttackLauncher.Monitoring = hasLauncher;
                AttackLauncher.ProcessMode = hasLauncher ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;
                if (hasLauncher) AttackLauncher.Reset();
            }

            Vector2 scaleVector = new(safeScale, safeScale);
            foreach (Node2D node2D in _scaledChildren)
            {
                node2D.Scale = scaleVector;
            }
        }
        private void TrackDamage(Attack attack) => Stats.CurrentData.DamageDealt += attack.Damage;
    }
}
