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
        private UpgradeBinding _subscribedBinding;
        private bool _shooting = true;
        private int _activeAttacks;

        public override void _Ready()
        {
            Timer = GetNodeOrNull<Timer>("Timer");
            _sprite2D = GetNodeOrNull<Sprite2D>("Sprite2D");
            _weaponPivot = GetNodeOrNull<Marker2D>("WeaponPivot");

            if (GetNodeOrNull<CollisionShape2D>("CollisionShape2D") is { Shape: CircleShape2D baseshape } col)
            {
                DetectionRange = (CircleShape2D)baseshape.Duplicate();
                col.Shape = DetectionRange;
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

            if (AttackLauncherData?.StartingConfig != null)
            {
                Initialize();
            }
            else SetPhysicsProcess(false);
        }

        public override void _ExitTree()
        {
            if (_subscribedBinding != null)
            {
                AttackLauncherData?.UpgradeBinding?.Unsubscribe(OnUpgrade);
            }
            if (IsInstanceValid(Timer))
            {
                Timer.Timeout -= OnTimeout;
            }
            if (AttackLauncherData?.FollowParent == true)
            {
                _ctx.BulletPool?.Clear();
            }
        }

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

            AttackLauncherData.StartingConfig = projectileData.Clone();
            if (IsNodeReady())
            {
                Initialize();
            }
        }

        public void Reset()
        {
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

            if (IsNodeReady() && AttackLauncherData?.StartingConfig != null)
            {
                Initialize();
            }
        }

        private void Initialize()
        {
            if (!ValidateDependencies()) return;

            SyncShootPoints();
            ApplyStartingConfig();
            UpdateCooldown((ProjectileData)CurrentConfig);
            SyncUpgradeBinding();
            EnsureBulletPool();

            UpgradeManager ??= this.GetPlayer()?.UpgradeManager;
            SetPhysicsProcess(true);
        }

        private bool ValidateDependencies()
        {
            if (AttackLauncherData.StartingConfig?.SpawnScene == null)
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
            if (!_shooting || _ctx.BulletPool == null || AttackLauncherData?.FirePattern == null) return;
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

            Array<float> extra = AttackLauncherData.ExtraShootPoints;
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
                _extraShootPointPool[i].Rotation = extra[i];
                _extraShootPointPool[i].GlobalPosition = origin;
                _activeShootPoints.Add(_extraShootPointPool[i]);
            }
        }

        private void ApplyStartingConfig()
        {
            ProjectileData starting = AttackLauncherData.StartingConfig;

            if (starting.MaskLayer != -1)
            {
                CollisionMask = 0;
                SetCollisionMaskValue(starting.MaskLayer, true);
            }

            if (starting.LauncherTexture != null && _sprite2D != null)
            {
                _sprite2D.Texture = starting.LauncherTexture;
            }

            if (DetectionRange != null)
            {
                starting.DetectionRangeBase = DetectionRange.Radius;
            }

            CurrentConfig = starting.Clone();
        }

        private void SyncUpgradeBinding()
        {
            UpgradeBinding targetBinding = AttackLauncherData.UpgradeBinding;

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

        private void EnsureBulletPool()
        {
            PackedScene attackScene = AttackLauncherData.StartingConfig.SpawnScene;

            if (_ctx.BulletPool != null && _currentPoolScene == attackScene) return;

            if (AttackLauncherData.FollowParent)
            {
                _ctx.BulletPool?.Clear();
                _ctx.BulletPool = new ObjectPool<Projectile>(attackScene, this, AttackLauncherData.InitialPoolCount);
            }
            else
            {
                Node currentScene = GetTree().CurrentScene;
                _ctx.BulletPool = PoolManager.Instance != null
                ? PoolManager.Instance.GetPool<Projectile>(attackScene, currentScene)
                : new ObjectPool<Projectile>(attackScene, currentScene, 0);
            }
            _currentPoolScene = attackScene;
        }

        public void ApplyStrategy(UpgradeType upgradeType)
        {
            if (AttackLauncherData.StartingConfig == null) return;
            _ctx.ActiveConfig = AttackLauncherData.StartingConfig.Clone();
            UpgradeManager ??= this.GetPlayer()?.UpgradeManager;
            UpgradeManager?.ApplyUpgrades(this, upgradeType);

            if (_ctx.ActiveConfig != null)
            {
                if (DetectionRange != null)
                {
                    DetectionRange.Radius = _ctx.ActiveConfig.GetStat("DetectionRange").CalculateFinal();
                }
                UpdateCooldown(_ctx.ActiveConfig);
            }
        }

        private void UpdateCooldown(ProjectileData config)
        {
            float cooldown = config.GetStat("ProjectileCooldown").CalculateFinal();
            float attackSpeed = Mathf.Max(0.01f, config.GetStat("AttackSpeed").CalculateFinal());
            Timer.WaitTime = Mathf.Max(0.05f, cooldown / attackSpeed);
        }

        private void OnUpgrade() => ApplyStrategy(AttackLauncherData.UpgradeBinding.Type);

        IEnumerable<(PackedScene scene, int count)> IPoolPrewarmer.GetPoolRequirements()
        {
            if (AttackLauncherData == null) yield break;

            PackedScene attackScene = AttackLauncherData.StartingConfig?.SpawnScene;
            if (!AttackLauncherData.FollowParent && attackScene != null)
            {
                yield return (attackScene, AttackLauncherData.InitialPoolCount);
            }
        }
    }
}
