namespace SurvivorsGame
{
    using System.Linq;

    using Godot;
    using Godot.Collections;

    [GlobalClass]
    public partial class ProjectileLauncher : Area2D, IWeapon, IUpgradable, IPoolPrewarmer
    {
        [ExportGroup("Projectile Launcher")]
        [Export] private UpgradeBinding upgradeBinding { get; set; }
        [Export] public ProjectileData startingConfig { get; private set; }
        [Export] private Array<float> ExtraShootPoints { get; set; } = new();
        [Export] private bool LookAtEnemy { get; set; } = true;
        [Export] private bool AlwaysFire { get; set; } = false;
        [Export] private bool FollowParent { get; set; } = false;

        public Timer timer;
        private Sprite2D sprite2D;
        public CircleShape2D detectionRange;
        private Marker2D WeaponPivot;
        private Array<Marker2D> shootPoints = new();
        private Array<Area2D> enemiesInRange;

        private ObjectPool<Bullet> _bulletPool;
        public Resource currentConfig { get; set; }
        public UpgradeManager upgradeManager;
        private bool shooting = true;

        private const int InitialPoolCount = 50;

        public override void _Ready()
        {
            timer = GetNodeOrNull<Timer>("Timer");
            sprite2D = GetNodeOrNull<Sprite2D>("Sprite2D");
            WeaponPivot = GetNodeOrNull<Marker2D>("WeaponPivot");

            if (GetNodeOrNull<CollisionShape2D>("CollisionShape2D") is { Shape: CircleShape2D baseshape } col)
            {
                detectionRange = (CircleShape2D)baseshape.Duplicate();
                col.Shape = detectionRange;
            }

            if (!ValidateDependencies()) return;

            SetupShootPoints();
            ApplyStartingConfig();

            if (timer != null)
            {
                timer.WaitTime = startingConfig.GetStat("ProjectileCooldown").CalculateFinal();
                timer.Timeout += OnTimeout;
            }

            if (upgradeBinding != null)
            {
                CallDeferred(MethodName.OnUpgrade);
                upgradeBinding.Subscribe(OnUpgrade);
            }

            CallDeferred(MethodName.Onready);
        }

        private void Onready()
        {
            if (FollowParent)
            {
                _bulletPool = new ObjectPool<Bullet>(startingConfig.WeaponVisualScene, this, InitialPoolCount);
            }
            else
            {
                Node currentScene = GetTree().CurrentScene;
                _bulletPool = PoolManager.Instance != null
                ? PoolManager.Instance.GetPool<Bullet>(startingConfig.WeaponVisualScene, currentScene)
                : new ObjectPool<Bullet>(startingConfig.WeaponVisualScene, currentScene, 0);
            }
            upgradeManager = this.GetPlayer()?.upgradeManager;
        }

        private bool ValidateDependencies()
        {
            if (startingConfig?.WeaponVisualScene == null)
            {
                GD.PrintErr($"{Name}: Missing startingConfig or WeaponVisualScene");
                return false;
            }

            if (sprite2D == null || detectionRange == null || WeaponPivot == null)
            {
                GD.PrintErr($"{Name}: Missing required child node (Sprite2D, CircleShape2D, or WeaponPivot).");
                return false;
            }

            return true;
        }

        private void SetupShootPoints()
        {
            shootPoints.AddRange(WeaponPivot.GetChildren().OfType<Marker2D>());

            foreach (float rot in ExtraShootPoints)
            {
                Marker2D marker = new Marker2D { Rotation = rot };

                WeaponPivot.AddChild(marker);
                if (shootPoints.Count > 0)
                {
                    marker.GlobalPosition = shootPoints[0].GlobalPosition;
                }
                shootPoints.Add(marker);
            }
        }

        private void ApplyStartingConfig()
        {
            if (startingConfig.MaskLayer != -1)
            {
                CollisionMask = 0;
                SetCollisionMaskValue(startingConfig.MaskLayer, true);
            }

            if (startingConfig.LauncherTexture != null)
            {
                sprite2D.Texture = startingConfig.LauncherTexture;
            }

            startingConfig = startingConfig.Clone();
            startingConfig.DetectionRangeBase = detectionRange.Radius;
            currentConfig = startingConfig.Clone();
        }

        public override void _ExitTree()
        {
            if (upgradeBinding != null)
            {
                upgradeBinding.Unsubscribe(OnUpgrade);
            }
            if (IsInstanceValid(timer))
            {
                timer.Timeout -= OnTimeout;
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
                enemiesInRange = GetOverlappingAreas();
                Node2D closestEnemy = null;
                float closestDistSq = float.MaxValue;

                foreach (Node2D enemy in enemiesInRange)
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
            else if (AlwaysFire || GetOverlappingBodies().Count > 0)
            {
                AttempShoot();
            }

        }

        private void AttempShoot()
        {
            if (shooting)
            {
                shooting = false;
                timer.Start();
                Use();
            }
        }

        private void OnTimeout()
        {
            shooting = true;
        }

        public void Use()
        {
            if (!LookAtEnemy && (enemiesInRange == null || enemiesInRange.Count == 0)) return;
            if (currentConfig is not ProjectileData activeConfig) return;

            int burstCount = Mathf.Max(1, (int)activeConfig.GetStat("Burst").CalculateFinal());
            float burstInterval = activeConfig.GetStat("BurstInterval").CalculateFinal();
            float halfSpread = activeConfig.GetStat("Spread").CalculateFinal() / 2f;

            int sign = 1;
            for (int i = 0; i < burstCount; i++)
            {
                foreach (Marker2D shootpoint in shootPoints)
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
            projectileInstance.config = activeConfig;
            projectileInstance.GlobalPosition = shootPoint.GlobalPosition;
            projectileInstance.GlobalRotation = shootPoint.GlobalRotation + (spread * sign);
            projectileInstance.ReturnToPool = _bulletPool.Return;
            projectileInstance.OnSpawn();
        }

        public void ApplyStrategy(UpgradeType upgradeType)
        {
            if (startingConfig == null) return;

            //currentConfig = startingConfig.Clone();

            if (upgradeManager == null)
            {
                upgradeManager = this.GetPlayer()?.upgradeManager;
            }

            upgradeManager?.ApplyUpgrades(this, upgradeType);

            if (currentConfig is ProjectileData activeConfig)
            {
                detectionRange.Radius = activeConfig.GetStat("DetectionRange").CalculateFinal();
                timer.WaitTime = Mathf.Max(0.05f, activeConfig.GetStat("ProjectileCooldown").CalculateFinal());
            }
        }
        private void OnUpgrade()
        {
            ApplyStrategy(upgradeBinding.Type);
        }

        System.Collections.Generic.IEnumerable<(PackedScene scene, int count)> IPoolPrewarmer.GetPoolRequirements()
        {
            if (!FollowParent && startingConfig.WeaponVisualScene != null)
            {
                yield return (startingConfig.WeaponVisualScene, InitialPoolCount);
            }
        }
    }
}
