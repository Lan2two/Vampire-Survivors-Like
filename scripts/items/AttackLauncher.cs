namespace SurvivorsGame
{
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using Godot;
    using Godot.Collections;


    [GlobalClass]
    public partial class AttackLauncher : Area2D, IWeapon, IWeaponConfigurable, IUpgradable, IPoolPrewarmer
    {
        [Export] public AttackLauncherData AttackLauncherData { get; set; }

        public Timer Timer { get; private set; }
        public CircleShape2D DetectionRange { get; private set; }
        public Resource CurrentConfig
        {
            get => _ctx.ActiveConfig;
            set => _ctx.ActiveConfig = value as ProjectileData;
        }
        public UpgradeManager UpgradeManager;

        private Sprite2D _sprite2D;
        private Marker2D _weaponPivot;
        private readonly List<Marker2D> _baseShootPoints = new();
        private readonly List<Marker2D> _extraShootPointPool = new();
        private readonly List<Marker2D> _activeShootPoints = new();

        private LauncherContext _ctx;
        private PackedScene _currentPoolScene;
        private Node _currentPoolParent;
        private bool _ownsPool;
        private UpgradeBinding _subscribedBinding;
        private bool _shooting = true;
        private int _activeAttacks;

        private ProjectileData _configOverride;
        private ProjectileData _sourceConfig;
        private ProjectileData _baseConfig;
        private float _sceneDetectionRadius;

        public override void _Ready()
        {
            Timer = GetNodeOrNull<Timer>("Timer");
            _sprite2D = GetNodeOrNull<Sprite2D>("Sprite2D");
            _weaponPivot = GetNodeOrNull<Marker2D>("WeaponPivot");

            if (GetNodeOrNull<CollisionShape2D>("CollisionShape2D") is { Shape: CircleShape2D baseshape } col)
            {
                DetectionRange = (CircleShape2D)baseshape.Duplicate();
                col.Shape = DetectionRange;
                _sceneDetectionRadius = DetectionRange.Radius;
            }

            if (_weaponPivot != null)
            {
                _baseShootPoints.AddRange(_weaponPivot.GetChildren().OfType<Marker2D>());
            }

            if (Timer != null)
            {
                Timer.Timeout += OnTimeout;
            }

            _ctx = new LauncherContext
            {
                Launcher = this,
                ShootPoints = _activeShootPoints,
                ReturnToPool = OnAttackReturned,
                OnProjectileSpawned = HandleProjectileSpawned
            };

            if (ResolveSourceConfig() != null)
            {
                Initialize();
            }
            else SetPhysicsProcess(false);
        }

        public override void _ExitTree()
        {
            if (_subscribedBinding != null)
            {
                _subscribedBinding.Unsubscribe(OnUpgrade);
                _subscribedBinding = null;
            }
            if (IsInstanceValid(Timer))
            {
                Timer.Timeout -= OnTimeout;
            }
            if (_ownsPool)
            {
                _ctx?.BulletPool?.Clear();
            }
        }

        private ProjectileData ResolveSourceConfig() => _configOverride ?? AttackLauncherData?.StartingConfig;

        public void Configure(WeaponBase weaponData)
        {
            if (weaponData is not ProjectileData projectileData)
            {
                throw new ArgumentException("AttackLauncher requires ProjectileData.", nameof(weaponData));
            }

            if (AttackLauncherData == null)
            {
                throw new InvalidOperationException($"{Name}: Attack Launcher Data unset.");
            }

            _configOverride = projectileData;
            if (IsNodeReady())
            {
                Initialize();
            }
        }

        public void Reset()
        {
            if (_ctx == null) return;

            _ctx.SpawnGeneration++;
            _shooting = true;
            _activeAttacks = 0;

            if (IsInstanceValid(_sprite2D))
            {
                _sprite2D.Visible = true;
            }

            if (IsInstanceValid(Timer))
            {
                Timer.Stop();
            }

            if (IsNodeReady() && ResolveSourceConfig() != null)
            {
                Initialize();
            }
        }

        private void Initialize()
        {
            ProjectileData source = ResolveSourceConfig();
            if (source == null || !ValidateDependencies(source)) return;

            ApplyStartingConfig(source);
            SyncShootPoints();
            UpdateCooldown(_baseConfig);
            SyncUpgradeBinding();

            UpgradeManager ??= this.GetPlayer()?.UpgradeManager;
            SetPhysicsProcess(true);
        }

        private bool ValidateDependencies(ProjectileData source)
        {
            if (source.SpawnScene == null)
            {
                GD.PrintErr($"{Name}: Missing startingConfig or attack scene");
                return false;
            }

            if (_weaponPivot == null || Timer == null)
            {
                GD.PrintErr($"{Name}: Missing required child node (WeaponPivot or Timer).");
                return false;
            }

            return true;
        }

        public override void _PhysicsProcess(double delta)
        {
            if (!Monitoring || AttackLauncherData?.Targeting == null) return;
            if (AttackLauncherData.Targeting.Evaluate(this)) TryShoot();
        }

        public void Use() => TryShoot();

        private void TryShoot()
        {
            if (!_shooting || AttackLauncherData?.FirePattern == null) return;
            if (!EnsureBulletPool()) return;

            _shooting = false;
            Timer.Start();
            AttackLauncherData.FirePattern.Execute(_ctx);
        }

        private void OnTimeout() => _shooting = true;

        private void HandleProjectileSpawned()
        {
            if (AttackLauncherData.HideDuringAttack && _sprite2D != null)
            {
                _activeAttacks++;
                _sprite2D.Visible = false;
            }
        }

        private void OnAttackReturned(Projectile attack)
        {
            if (AttackLauncherData.HideDuringAttack)
            {
                _activeAttacks = Mathf.Max(0, _activeAttacks - 1);
                if (_activeAttacks == 0 && IsInstanceValid(_sprite2D))
                {
                    _sprite2D.Visible = true;
                }
            }
            _ctx.BulletPool?.Return(attack);
        }

        private void SyncShootPoints()
        {
            _activeShootPoints.Clear();
            _activeShootPoints.AddRange(_baseShootPoints);

            Array<float> extra = _ctx.ActiveConfig?.ExtraShootPoints;
            if (extra == null || extra.Count == 0) return;

            while (_extraShootPointPool.Count < extra.Count)
            {
                Marker2D marker = new Marker2D();
                _weaponPivot.AddChild(marker);
                _extraShootPointPool.Add(marker);
            }

            Vector2 origin = _baseShootPoints.Count > 0 ? _baseShootPoints[0].GlobalPosition : _weaponPivot.GlobalPosition;
            for (int i = 0; i < extra.Count; i++)
            {
                _extraShootPointPool[i].Rotation = Mathf.DegToRad(extra[i]);
                _extraShootPointPool[i].GlobalPosition = origin;
                _activeShootPoints.Add(_extraShootPointPool[i]);
            }
        }

        private void ApplyStartingConfig(ProjectileData source)
        {
            if (_baseConfig == null || !ReferenceEquals(source, _sourceConfig))
            {
                _sourceConfig = source;
                _baseConfig = source.Clone();
                if (DetectionRange != null)
                {
                    _baseConfig.DetectionRangeBase = _sceneDetectionRadius;
                }
            }

            if (_baseConfig.MaskLayer != -1)
            {
                CollisionMask = 0;
                SetCollisionMaskValue(_baseConfig.MaskLayer, true);
            }

            if (_baseConfig.LauncherTexture != null && _sprite2D != null)
            {
                _sprite2D.Texture = _baseConfig.LauncherTexture;
            }

            CurrentConfig = _baseConfig;
        }

        private void SyncUpgradeBinding()
        {
            UpgradeBinding targetBinding = AttackLauncherData?.UpgradeBinding;

            if (!ReferenceEquals(_subscribedBinding, targetBinding))
            {
                _subscribedBinding?.Unsubscribe(OnUpgrade);
                _subscribedBinding = targetBinding;
                _subscribedBinding?.Subscribe(OnUpgrade);
            }

            if (_subscribedBinding != null)
            {
                OnUpgrade();
            }
        }

        private bool EnsureBulletPool()
        {
            PackedScene attackScene = _baseConfig?.SpawnScene;
            if (attackScene == null) return false;

            if (!IsInsideTree()) return false;

            if (AttackLauncherData.FollowNode)
            {
                Node followNode = ResolveFollowNode();
                if (_ctx.BulletPool != null && _currentPoolScene == attackScene && ReferenceEquals(_currentPoolParent, followNode)) return true;

                if (_ownsPool) _ctx.BulletPool?.Clear();
                _ctx.BulletPool = new ObjectPool<Projectile>(attackScene, followNode, AttackLauncherData.InitialPoolCount);
                _currentPoolParent = followNode;
                _ownsPool = true;
            }
            else
            {
                if (_ctx.BulletPool != null && _currentPoolScene == attackScene && _currentPoolParent == null) return true;

                SceneTree tree = GetTree();
                Node poolParent = tree.CurrentScene ?? tree.Root;
                if (_ownsPool) _ctx.BulletPool?.Clear();
                _ctx.BulletPool = PoolManager.Instance?.GetPool<Projectile>(attackScene, poolParent)
                    ?? new ObjectPool<Projectile>(attackScene, poolParent, 0);
                _currentPoolParent = null;
                _ownsPool = false;
            }

            _currentPoolScene = attackScene;
            return _ctx.BulletPool != null;
        }

        private Node ResolveFollowNode()
        {
            NodePath path = AttackLauncherData.FollowNodePath;
            if (path == null || path.IsEmpty) return this;

            Node node = GetNodeOrNull(path);
            if (node == null)
            {
                GD.PushWarning($"{Name}: FollowNodePath '{path}' not found, attacks will follow the launcher instead.");
                return this;
            }
            return node;
        }

        public void ApplyStrategy(UpgradeType upgradeType)
        {
            if (_baseConfig == null) return;
            _ctx.ActiveConfig = _baseConfig.Clone();
            UpgradeManager ??= this.GetPlayer()?.UpgradeManager;
            UpgradeManager?.ApplyUpgrades(this, upgradeType);

            if (_ctx.ActiveConfig != null)
            {
                if (DetectionRange != null)
                {
                    DetectionRange.Radius = _ctx.ActiveConfig.GetStat("DetectionRange").CalculateFinal();
                }
                UpdateCooldown(_ctx.ActiveConfig);
                SyncShootPoints();
            }
        }

        private void UpdateCooldown(ProjectileData config)
        {
            float cooldown = config.GetStat("ProjectileCooldown").CalculateFinal();
            float attackSpeed = Mathf.Max(0.01f, config.GetStat("AttackSpeed").CalculateFinal());
            Timer.WaitTime = Mathf.Max(0.05f, cooldown / attackSpeed);
        }

        private void OnUpgrade()
        {
            if (_subscribedBinding != null)
            {
                ApplyStrategy(_subscribedBinding.Type);
            }
        }

        IEnumerable<(PackedScene scene, int count)> IPoolPrewarmer.GetPoolRequirements()
        {
            if (AttackLauncherData == null) yield break;

            PackedScene attackScene = ResolveSourceConfig()?.SpawnScene;
            if (!AttackLauncherData.FollowNode && attackScene != null)
            {
                yield return (attackScene, AttackLauncherData.InitialPoolCount);
            }
        }
    }
}
