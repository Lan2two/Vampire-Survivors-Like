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
        public UpgradeManager UpgradeManager;

        public Resource CurrentConfig
        {
            get => _ctx.ActiveConfig;
            set => _ctx.ActiveConfig = value as ProjectileData;
        }

        private Sprite2D _sprite2D;
        private Marker2D _weaponPivot;
        private ShootPointSet _shootPoints;
        private LauncherPool _attackPool;
        private LauncherContext _ctx;

        private static readonly FirePattern DefaultFirePattern = new BurstSpreadPattern();

        private UpgradeType _subscribedType = UpgradeType.None;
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

            _shootPoints = new ShootPointSet(_weaponPivot);
            _attackPool = new LauncherPool(this);

            if (Timer != null)
            {
                Timer.Timeout += OnTimeout;
            }

            _ctx = new LauncherContext
            {
                Launcher = this,
                ShootPoints = _shootPoints.Active,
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
            if (IsInstanceValid(Timer))
            {
                Timer.Timeout -= OnTimeout;
            }
            _attackPool?.Release();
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
            _shootPoints.Sync(_ctx.ActiveConfig?.ExtraShootPoints);
            UpdateCooldown(_baseConfig);
            SyncUpgradeSubscription();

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
            TargetingBehavior targeting = AttackLauncherData?.Targeting;
            if (!Monitoring || targeting == null) return;

            if (!_shooting && !targeting.NeedsEveryFrame) return;

            if (targeting.Evaluate(this)) TryShoot();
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

        private bool EnsureBulletPool()
        {
            if (!_attackPool.Ensure(AttackLauncherData, _baseConfig?.SpawnScene)) return false;

            _ctx.BulletPool = _attackPool.Pool;
            return true;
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

        private void SyncUpgradeSubscription()
        {
            UpgradeType targetType = AttackLauncherData?.UpgradeType ?? UpgradeType.None;

            if (_subscribedType != targetType)
            {
                UnsubscribeUpgrades();
                _subscribedType = targetType;
                UpgradeEvents.Subscribe(_subscribedType, OnUpgrade);
            }

            if (_subscribedType != UpgradeType.None)
            {
                OnUpgrade();
            }
        }

        private void UnsubscribeUpgrades()
        {
            if (_subscribedType == UpgradeType.None) return;

            UpgradeEvents.Unsubscribe(_subscribedType, OnUpgrade);
            _subscribedType = UpgradeType.None;
        }

        private void OnUpgrade()
        {
            if (_subscribedType != UpgradeType.None)
            {
                ApplyStrategy(_subscribedType);
            }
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
                _shootPoints.Sync(_ctx.ActiveConfig.ExtraShootPoints);
            }
        }

        private void UpdateCooldown(ProjectileData config)
        {
            float cooldown = config.GetStat("ProjectileCooldown").CalculateFinal();
            float attackSpeed = Mathf.Max(0.01f, config.GetStat("AttackSpeed").CalculateFinal());
            Timer.WaitTime = Mathf.Max(0.05f, cooldown / attackSpeed);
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
