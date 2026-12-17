namespace SurvivorsGame
{
    using System.Linq;

    using Godot;
    using Godot.Collections;

    [GlobalClass]
    public partial class AttackLauncher : Area2D, IWeapon, IWeaponConfigurable, IUpgradable, IPoolPrewarmer
    {
        [Export] public AttackLauncherData AttackLauncherData { get; set; }

        public Timer Timer;
        private Sprite2D _sprite2D;
        public CircleShape2D DetectionRange;
        private Marker2D _weaponPivot;
        private Array<Marker2D> _shootPoints = new();
        private Array<Area2D> _enemiesInRange;

        private ObjectPool<Projectile> _bulletPool;
        private System.Action<Projectile> _returnAttack;
        public Resource CurrentConfig { get; set; }
        public UpgradeManager UpgradeManager;
        private bool _shooting = true;
        private bool _initialized;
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

            if (AttackLauncherData == null)
            {
                GD.PrintErr("Attack Launcher Data unset");
                SetPhysicsProcess(false);
                return;
            }

            if (AttackLauncherData.StartingConfig != null)
            {
                Initialize();
            }
        }

        public void Configure(WeaponBase weaponData)
        {
            if (weaponData is not ProjectileData projectileData)
            {
                throw new System.ArgumentException("AttackLauncher requires ProjectileData.", nameof(weaponData));
            }

            if (AttackLauncherData == null)
            {
                throw new System.InvalidOperationException($"{Name}: Attack Launcher Data unset.");
            }

            AttackLauncherData.StartingConfig = projectileData.Clone();
            if (IsInsideTree())
            {
                Initialize();
            }
        }

        private void Initialize()
        {
            if (_initialized || !ValidateDependencies()) return;
            _initialized = true;

            SetupShootPoints();
            ApplyStartingConfig();
            UpdateCooldown((ProjectileData)CurrentConfig);
            Timer.Timeout += OnTimeout;

            if (AttackLauncherData.UpgradeBinding != null)
            {
                CallDeferred(MethodName.OnUpgrade);
                AttackLauncherData.UpgradeBinding.Subscribe(OnUpgrade);
            }

            CallDeferred(MethodName.OnReady);
        }

        private void OnReady()
        {
            PackedScene attackScene = AttackLauncherData.StartingConfig.SpawnScene;
            if (AttackLauncherData.FollowParent)
            {
                _bulletPool = new ObjectPool<Projectile>(attackScene, this, AttackLauncherData.InitialPoolCount);
            }
            else
            {
                Node currentScene = GetTree().CurrentScene;
                _bulletPool = PoolManager.Instance != null
                ? PoolManager.Instance.GetPool<Projectile>(attackScene, currentScene)
                : new ObjectPool<Projectile>(attackScene, currentScene, 0);
            }

            _returnAttack = OnAttackReturned;
            UpgradeManager = this.GetPlayer()?.UpgradeManager;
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

            if (!AttackLauncherData.ManualFire && DetectionRange == null)
            {
                GD.PrintErr($"{Name}: Automatic launchers need a CollisionShape2D with a CircleShape2D");
                return false;
            }

            return true;
        }

        private void SetupShootPoints()
        {
            _shootPoints.AddRange(_weaponPivot.GetChildren().OfType<Marker2D>());

            foreach (float rot in AttackLauncherData.ExtraShootPoints)
            {
                Marker2D marker = new Marker2D { Rotation = rot };

                _weaponPivot.AddChild(marker);
                if (_shootPoints.Count > 0)
                {
                    marker.GlobalPosition = _shootPoints[0].GlobalPosition;
                }
                _shootPoints.Add(marker);
            }
        }

        private void ApplyStartingConfig()
        {
            if (AttackLauncherData.StartingConfig.MaskLayer != -1)
            {
                CollisionMask = 0;
                SetCollisionMaskValue(AttackLauncherData.StartingConfig.MaskLayer, true);
            }

            if (AttackLauncherData.StartingConfig.LauncherTexture != null && _sprite2D != null)
            {
                _sprite2D.Texture = AttackLauncherData.StartingConfig.LauncherTexture;
            }

            AttackLauncherData.StartingConfig = AttackLauncherData.StartingConfig.Clone();
            if (DetectionRange != null)
            {
                AttackLauncherData.StartingConfig.DetectionRangeBase = DetectionRange.Radius;
            }
            CurrentConfig = AttackLauncherData.StartingConfig.Clone();
        }

        public override void _ExitTree()
        {
            if (AttackLauncherData?.UpgradeBinding != null)
            {
                AttackLauncherData.UpgradeBinding.Unsubscribe(OnUpgrade);
            }
            if (IsInstanceValid(Timer))
            {
                Timer.Timeout -= OnTimeout;
            }
            if (AttackLauncherData?.FollowParent == true)
            {
                _bulletPool?.Clear();
            }
        }

        public override void _PhysicsProcess(double delta)
        {
            if (AttackLauncherData == null) return;
            if (AttackLauncherData.ManualFire) return;
            if (AttackLauncherData.LookAtEnemy)
            {
                _enemiesInRange = GetOverlappingAreas();
                Node2D closestEnemy = null;
                float closestDistSq = float.MaxValue;

                foreach (Node2D enemy in _enemiesInRange)
                {
                    if (!IsInstanceValid(enemy)) continue;

                    float distSq = GlobalPosition.DistanceSquaredTo(enemy.GlobalPosition);
                    if (distSq < closestDistSq)
                    {
                        closestDistSq = distSq;
                        closestEnemy = enemy;
                    }
                }

                if (closestEnemy != null)
                {
                    LookAt(closestEnemy.GlobalPosition);
                    TryShoot();
                }
                else if (AttackLauncherData.AlwaysFire)
                {
                    TryShoot();
                }
            }
            else if (AttackLauncherData.AlwaysFire || HasOverlappingAreas())
            {
                TryShoot();
            }
        }

        private void TryShoot()
        {
            if (!_shooting || _bulletPool == null) return;
            _shooting = false;
            Timer.Start();
            Fire();

        }

        private void OnTimeout()
        {
            _shooting = true;
        }

        public void Use()
        {
            TryShoot();
        }

        private void Fire()
        {
            if (CurrentConfig is not ProjectileData activeConfig) return;

            int burstCount = Mathf.Max(1, (int)activeConfig.GetStat("Burst").CalculateFinal());
            float burstInterval = activeConfig.GetStat("BurstInterval").CalculateFinal();
            float halfSpread = activeConfig.GetStat("Spread").CalculateFinal() / 2f;

            int sign = 1;
            for (int i = 0; i < burstCount; i++)
            {
                foreach (Marker2D shootpoint in _shootPoints)
                {
                    float delay = burstInterval * i;
                    int currentSign = sign;
                    sign *= -1;

                    if (delay <= 0f)
                    {
                        SpawnBullet(activeConfig, halfSpread, currentSign, shootpoint);
                    }
                    else
                    {
                        GetTree().CreateTimer(delay, false).Timeout += () =>
                        {

                            if (!IsInstanceValid(this) || !IsInstanceValid(shootpoint)) return;
                            SpawnBullet(activeConfig, halfSpread, currentSign, shootpoint);

                        };
                    }
                }
            }
        }

        private void SpawnBullet(ProjectileData activeConfig, float halfSpread, int sign, Marker2D shootPoint)
        {
            if (_bulletPool == null) return;

            float spread = (float)GD.RandRange(0.0, halfSpread);
            //GD.Print($"{activeConfig.GetStat("Spread").CalculateFinal()}, {spread}");
            Projectile attack = _bulletPool.Get();
            attack.Config = activeConfig;
            attack.GlobalPosition = shootPoint.GlobalPosition;
            attack.GlobalRotation = shootPoint.GlobalRotation + (spread * sign);
            attack.ReturnToPool = _returnAttack;

            if (AttackLauncherData.HideDuringAttack && _sprite2D != null)
            {
                _activeAttacks++;
                _sprite2D.Visible = false;
            }

            attack.OnSpawn();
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

            _bulletPool?.Return(attack);
        }

        public void ApplyStrategy(UpgradeType upgradeType)
        {
            if (AttackLauncherData.StartingConfig == null) return;

            CurrentConfig = AttackLauncherData.StartingConfig.Clone();

            if (UpgradeManager == null)
            {
                UpgradeManager = this.GetPlayer()?.UpgradeManager;
            }

            UpgradeManager?.ApplyUpgrades(this, upgradeType);

            if (CurrentConfig is ProjectileData activeConfig)
            {
                if (DetectionRange != null)
                {
                    DetectionRange.Radius = activeConfig.GetStat("DetectionRange").CalculateFinal();
                }
                UpdateCooldown(activeConfig);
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
            ApplyStrategy(AttackLauncherData.UpgradeBinding.Type);
        }

        System.Collections.Generic.IEnumerable<(PackedScene scene, int count)> IPoolPrewarmer.GetPoolRequirements()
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
