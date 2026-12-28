namespace SurvivorsGame
{
    using System.Collections.Generic;
    using Godot;
    using Godot.Collections;

    public partial class EnemySpawner : Path2D, IPoolPrewarmer
    {
        [Export] private Array<EnemyRow> EnemyTable { get; set; } = new();
        [Export] private double PatternTime { get; set; } = 90;
        [Export] private bool LoopPattern { get; set; } = false;
        [Export] private double SpawnInterval { get; set; } = 1;
        [Export] private int MaxEnemies { get; set; } = 300;
        [Export] private int InitialPoolSizePerScene { get; set; } = 50;
        [Export] private float MinSpawnInterval { get; set; } = 0.1f; //The Cap; 10 enemy per second
        [Export] private float RampUpMinutes { get; set; } = 10.0f;
        [Export] private float CurveSteepness { get; set; } = 2.0f;
        [Export(PropertyHint.Range, "0.0,1.0")] private float _velocityBias = 0.7f;

        private PathFollow2D _pathFollow;
        private double _spawnTimer;
        private int _pattern = 0;
        private double _patternTimer;
        private Player _player;

        private static float MinutesElapsed => Stats.CurrentData.Seconds / 60f;


        private readonly System.Collections.Generic.Dictionary<PackedScene, ObjectPool<Enemy>> _enemyPools = new();

        public override void _Ready()
        {
            _pathFollow = GetNodeOrNull<PathFollow2D>("PathFollow2D");
            if (EnemyTable == null || EnemyTable.Count == 0)
            {
                GD.PrintErr("No EnemyTable is assigned in EnemySpawner.");
                SetPhysicsProcess(false);
                return;
            }

            if (_pathFollow == null)
            {
                GD.PrintErr("PathFollow2D node not found as a child of EnemySpawner.");
                SetPhysicsProcess(false);
                return;
            }

            if (SpawnInterval <= 0)
            {
                GD.PrintErr("EnemySpawner requires a positive spawn interval.");
                SetPhysicsProcess(false);
                return;
            }

            _patternTimer = PatternTime;
            _pathFollow.Loop = true;
            CallDeferred(MethodName.Onready);
        }

        private void Onready()
        {
            if (GetTree().CurrentScene == null) return;

            _player = this.GetPlayer();

            foreach (EnemyRow row in EnemyTable)
            {
                if (row?.Enemies == null) continue;
                foreach (EnemyData data in row.Enemies)
                {
                    if (data?.EnemyScene != null)
                    {
                        GetEnemyPool(data.EnemyScene);
                    }
                }
            }
        }

        private ObjectPool<Enemy> GetEnemyPool(PackedScene scene)
        {
            Node currentScene = GetTree().CurrentScene;
            if (currentScene == null) return null;

            if (_enemyPools.TryGetValue(scene, out ObjectPool<Enemy> cached) && cached != null && cached.IsUsableFor(currentScene))
            {
                return cached;
            }

            ObjectPool<Enemy> pool = (ObjectPool<Enemy>)(PoolManager.Instance != null
            ? PoolManager.Instance.GetPool(scene, currentScene)
            : new ObjectPool<Enemy>(scene, currentScene, 0));

            if (pool != null)
            {
                _enemyPools[scene] = pool;
            }
            return pool;
        }

        public override void _ExitTree()
        {
            _enemyPools.Clear();
        }

        public override void _PhysicsProcess(double delta)
        {
            _spawnTimer -= delta;
            _patternTimer -= delta;

            if (_patternTimer <= 0)
            {
                if (_pattern < EnemyTable.Count - 1)
                {
                    _pattern++;
                }
                else if (LoopPattern)
                {
                    _pattern = 0;
                }
                _patternTimer += PatternTime;
            }

            if (Enemy.Alive >= MaxEnemies)
            {
                return;
            }

            while (Enemy.DespawnCounter > 0 && Enemy.Alive < MaxEnemies)
            {
                Enemy.DespawnCounter--;
                SpawnEnemy();
            }

            if (Enemy.Alive >= MaxEnemies || _spawnTimer > 0)
            {
                return;
            }

            float progress = Mathf.Clamp(MinutesElapsed / RampUpMinutes, 0f, 1f);
            float exponent = CurveSteepness > 0f ? 1.0f / CurveSteepness : 1.0f;
            _spawnTimer += Mathf.Lerp(SpawnInterval, MinSpawnInterval, Mathf.Pow(progress, exponent));

            SpawnEnemy();
        }


        private void SpawnEnemy()
        {
            if (_pattern >= EnemyTable.Count) return;

            EnemyRow currentRow = EnemyTable[_pattern];
            if (currentRow?.Enemies == null || currentRow.Enemies.Count == 0) return;

            EnemyData targetData = PickWeightedEnemy(currentRow.Enemies);
            if (targetData?.EnemyScene == null) return;

            _pathFollow.ProgressRatio = GetBiasedProgressRatio();

            ObjectPool<Enemy> pool = GetEnemyPool(targetData.EnemyScene);
            if (pool == null) return;

            for (int i = 0; i < targetData.SpawnCount; i++)
            {
                Enemy enemyInstance = pool.Get();
                if (enemyInstance == null)
                {
                    GD.PrintErr("EnemySpawner could not get an Enemy from the pool.");
                    return;
                }

                if (targetData.AttackLauncherData != null && enemyInstance.AttackLauncher != null)
                {
                    enemyInstance.AttackLauncher.AttackLauncherData = targetData.AttackLauncherData;
                }

                int spread = 10 * i;
                Vector2 offset = new(GD.RandRange(-spread, spread), GD.RandRange(-spread, spread));
                enemyInstance.GlobalPosition = _pathFollow.GlobalPosition + offset;

                enemyInstance.ReturnToPool = pool.Return;
                enemyInstance.OnSpawn();
                enemyInstance.SetStats(
                    targetData.Health,
                    targetData.Defense,
                    targetData.Speed,
                    targetData.CoinAmount,
                    targetData.XpAmount,
                    targetData.Scale,
                    targetData.ItemDrops,
                    targetData.Modulate,
                    hasLauncher: targetData.AttackLauncherData != null
                    );
            }
        }

        private EnemyData PickWeightedEnemy(Array<EnemyData> enemies)
        {
            float totalWeight = 0;

            foreach (EnemyData data in enemies)
            {
                if (data?.EnemyScene != null && data.SpawnWeight > 0)
                {
                    totalWeight += data.SpawnWeight;
                }
            }

            if (totalWeight <= 0f) return null;

            float roll = GD.Randf() * totalWeight;
            float cumulative = 0f;

            foreach (EnemyData data in enemies)
            {
                if (data?.EnemyScene == null || data.SpawnWeight <= 0) continue;

                cumulative += data.SpawnWeight;
                if (roll <= cumulative)
                {
                    return data;
                }
            }

            return null;
        }

        private float GetBiasedProgressRatio()
        {
            if (_player == null) return GD.Randf();

            Vector2 playerVelocity = Vector2.Zero;
            if (_player.GetComponent<VelocityComponent>() is VelocityComponent velocity)
            {
                playerVelocity = velocity.GetVelocity();
            }

            if (playerVelocity.LengthSquared() < 10f || GD.Randf() > _velocityBias)
            {
                return GD.Randf();
            }

            Vector2 moveDir = playerVelocity.Normalized();
            float bestRatio = GD.Randf();
            float bestScore = -2.0f;
            int candidates = 4;

            for (int i = 0; i < candidates; i++)
            {
                float candidateRatio = GD.Randf();
                _pathFollow.ProgressRatio = candidateRatio;
                Vector2 dirToSpawn = (_pathFollow.GlobalPosition - _player.GlobalPosition).Normalized();
                float alignment = moveDir.Dot(dirToSpawn);

                if (alignment > bestScore)
                {
                    bestScore = alignment;
                    bestRatio = candidateRatio;
                }
            }

            return bestRatio;
        }

        public IEnumerable<(PackedScene scene, int count)> GetPoolRequirements()
        {
            if (EnemyTable == null) yield break;

            System.Collections.Generic.Dictionary<PackedScene, int> requirements = new System.Collections.Generic.Dictionary<PackedScene, int>();

            foreach (EnemyRow row in EnemyTable)
            {
                if (row?.Enemies == null) continue;

                foreach (EnemyData data in row.Enemies)
                {
                    if (data == null) continue;

                    if (data?.EnemyScene != null)
                    {
                        requirements[data.EnemyScene] = Mathf.Max
                            (
                            requirements.GetValueOrDefault(data.EnemyScene), InitialPoolSizePerScene
                            );
                    }

                    foreach ((PackedScene scene, int count) in data.GetPoolRequirements())
                    {
                        if (scene != null)
                        {
                            requirements[scene] = Mathf.Max(requirements.GetValueOrDefault(scene), count);
                        }
                    }
                }
            }

            foreach (KeyValuePair<PackedScene, int> kvp in requirements)
            {
                yield return (kvp.Key, kvp.Value);
            }
        }
    }
}
