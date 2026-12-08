namespace SurvivorsGame
{
    using System.Linq;

    using Godot;
    using Godot.Collections;

    [GlobalClass]
    public partial class ProjectileLauncher : Area2D, IWeapon, IUpgradable, IPoolPrewarmer
    {
        [ExportGroup("Projectile Launcher")]
        [Export] private UpgradeBinding UpgradeBinding { get; set; }
        [Export] public ProjectileData StartingConfig { get; private set; }
        [Export] private Array<float> ExtraShootPoints { get; set; } = new();
        [Export] private bool LookAtEnemy { get; set; } = true;
        [Export] private bool AlwaysFire { get; set; } = false;
        [Export] private bool FollowParent { get; set; } = false;

        public Timer Timer;
        private Sprite2D _sprite2D;
        public CircleShape2D DetectionRange;
        private Marker2D _weaponPivot;
        private Array<Marker2D> _shootPoints = new();
        private Array<Area2D> _enemiesInRange;

        private ObjectPool<Bullet> _bulletPool;
        public Resource CurrentConfig { get; set; }
        public UpgradeManager UpgradeManager;
        private bool _shooting = true;

        private const int InitialPoolCount = 50;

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

            if (!ValidateDependencies()) return;

            SetupShootPoints();
            ApplyStartingConfig();

            if (Timer != null)
            {
                Timer.WaitTime = StartingConfig.GetStat("ProjectileCooldown").CalculateFinal();
                Timer.Timeout += OnTimeout;
            }

            if (UpgradeBinding != null)
            {
                CallDeferred(MethodName.OnUpgrade);
                UpgradeBinding.Subscribe(OnUpgrade);
            }

            CallDeferred(MethodName.Onready);
        }

        private void Onready()
        {
            if (FollowParent)
            {
                _bulletPool = new ObjectPool<Bullet>(StartingConfig.WeaponVisualScene, this, InitialPoolCount);
            }
            else
            {
                Node currentScene = GetTree().CurrentScene;
                _bulletPool = PoolManager.Instance != null
                ? PoolManager.Instance.GetPool<Bullet>(StartingConfig.WeaponVisualScene, currentScene)
                : new ObjectPool<Bullet>(StartingConfig.WeaponVisualScene, currentScene, 0);
            }
            UpgradeManager = this.GetPlayer()?.UpgradeManager;
        }

        private bool ValidateDependencies()
        {
            if (StartingConfig?.WeaponVisualScene == null)
            {
                GD.PrintErr($"{Name}: Missing startingConfig or WeaponVisualScene");
                return false;
            }

            if (_sprite2D == null || DetectionRange == null || _weaponPivot == null)
            {
                GD.PrintErr($"{Name}: Missing required child node (Sprite2D, CircleShape2D, or WeaponPivot).");
                return false;
            }

            return true;
        }

        private void SetupShootPoints()
        {
            _shootPoints.AddRange(_weaponPivot.GetChildren().OfType<Marker2D>());

            foreach (float rot in ExtraShootPoints)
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
            if (StartingConfig.MaskLayer != -1)
            {
                CollisionMask = 0;
                SetCollisionMaskValue(StartingConfig.MaskLayer, true);
            }

            if (StartingConfig.LauncherTexture != null)
            {
                _sprite2D.Texture = StartingConfig.LauncherTexture;
            }

            StartingConfig = StartingConfig.Clone();
            StartingConfig.DetectionRangeBase = DetectionRange.Radius;
            CurrentConfig = StartingConfig.Clone();
        }

        public override void _ExitTree()
        {
            if (UpgradeBinding != null)
            {
                UpgradeBinding.Unsubscribe(OnUpgrade);
            }
            if (IsInstanceValid(Timer))
            {
                Timer.Timeout -= OnTimeout;
            }
            if (FollowParent)
            {
                _bulletPool?.Clear();
            }
        }

        public override void _PhysicsProcess(double delta)
        {
            if (LookAtEnemy)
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
                    AttempShoot();
                }
                else if (AlwaysFire)
                {
                    AttempShoot();
                }
            }
            else if (AlwaysFire || HasOverlappingAreas())
            {
                AttempShoot();
            }

        }

        private void AttempShoot()
        {
            if (_shooting)
            {
                _shooting = false;
                Timer.Start();
                Use();
            }
        }

        private void OnTimeout()
        {
            _shooting = true;
        }

        public void Use()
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
            Bullet projectileInstance = _bulletPool.Get();
            projectileInstance.Config = activeConfig;
            projectileInstance.GlobalPosition = shootPoint.GlobalPosition;
            projectileInstance.GlobalRotation = shootPoint.GlobalRotation + (spread * sign);
            projectileInstance.ReturnToPool = _bulletPool.Return;
            projectileInstance.OnSpawn();
        }

        public void ApplyStrategy(UpgradeType upgradeType)
        {
            if (StartingConfig == null) return;

            CurrentConfig = StartingConfig.Clone();

            if (UpgradeManager == null)
            {
                UpgradeManager = this.GetPlayer()?.UpgradeManager;
            }

            UpgradeManager?.ApplyUpgrades(this, upgradeType);

            if (CurrentConfig is ProjectileData activeConfig)
            {
                DetectionRange.Radius = activeConfig.GetStat("DetectionRange").CalculateFinal();
                Timer.WaitTime = Mathf.Max(0.05f, activeConfig.GetStat("ProjectileCooldown").CalculateFinal());
            }
        }
        private void OnUpgrade()
        {
            ApplyStrategy(UpgradeBinding.Type);
        }

        System.Collections.Generic.IEnumerable<(PackedScene scene, int count)> IPoolPrewarmer.GetPoolRequirements()
        {
            if (!FollowParent && StartingConfig.WeaponVisualScene != null)
            {
                yield return (StartingConfig.WeaponVisualScene, InitialPoolCount);
            }
        }
    }
}
