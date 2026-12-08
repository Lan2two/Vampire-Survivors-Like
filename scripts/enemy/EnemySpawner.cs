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
        [Export] private double spawnInterval { get; set; } = 1;
        [Export] private int MaxEnemies { get; set; } = 300;
        [Export] private int InitialPoolSizePerScene { get; set; } = 50;
        [Export] private float minSpawnInterval { get; set; } = 0.1f; //The Cap; 10/s
        [Export] private float rampUpMinutes { get; set; } = 10.0f;
        [Export] private float curveSteepness { get; set; } = 2.0f;
        [Export(PropertyHint.Range, "0.0,1.0")] private float velocityBias = 0.7f;

        private PathFollow2D pathFollow;
        private double _spawnTimer;
        private int pattern = 0;
        private double _patternTimer;
        private Player _player;

        private float minutesElapsed => Stats.data.Seconds / 60f;


        private readonly System.Collections.Generic.Dictionary<PackedScene, ObjectPool<Enemy>> _enemyPools = new();

        public override void _Ready()
        {
            pathFollow = GetNodeOrNull<PathFollow2D>("PathFollow2D");
            if (EnemyTable == null || EnemyTable.Count == 0)
            {
                GD.PrintErr("No EnemyTable is assigned in EnemySpawner.");
                SetPhysicsProcess(false);
                return;
            }

            if (pathFollow == null)
            {
                GD.PrintErr("PathFollow2D node not found as a child of EnemySpawner.");
                SetPhysicsProcess(false);
                return;
            }

            if (spawnInterval <= 0)
            {
                GD.PrintErr("EnemySpawner requires a positive spawn interval.");
                SetPhysicsProcess(false);
                return;
            }

            _patternTimer = PatternTime;
            pathFollow.Loop = true;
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

            if (_enemyPools.TryGetValue(scene, out ObjectPool<Enemy> cached) && cached.IsUsableFor(currentScene))
            {
                return cached;
            }

            ObjectPool<Enemy> pool = PoolManager.Instance != null
            ? PoolManager.Instance.GetPool<Enemy>(scene, currentScene)
            : new ObjectPool<Enemy>(scene, currentScene, 0);
            _enemyPools[scene] = pool;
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
                if (pattern < EnemyTable.Count - 1)
                {
                    pattern++;
                }
                else if (LoopPattern)
                {
                    pattern = 0;
                }
                _patternTimer += PatternTime;
            }

            if (Enemy.Alive >= MaxEnemies)
            {
                return;
            }

            if (Enemy.DespawnCounter > 0)
            {
                Enemy.DespawnCounter--;
                SpawnEnemy();

                if (Enemy.Alive >= MaxEnemies) return;
            }

            if (_spawnTimer > 0)
            {
                return;
            }

            float progress = Mathf.Clamp(minutesElapsed / rampUpMinutes, 0f, 1f);
            float exponent = curveSteepness > 0f ? 1.0f / curveSteepness : 1.0f;
            _spawnTimer = Mathf.Lerp(spawnInterval, minSpawnInterval, Mathf.Pow(progress, exponent));

            SpawnEnemy();
        }


        private void SpawnEnemy()
        {
            if (pattern >= EnemyTable.Count || EnemyTable[pattern] == null || EnemyTable[pattern].Enemies.Count == 0)
            {
                return;
            }

            pathFollow.ProgressRatio = GetBiasedProgressRatio();

            int randEnemy = GD.RandRange(0, EnemyTable[pattern].Enemies.Count - 1);
            EnemyData _targetData = EnemyTable[pattern].Enemies[randEnemy];

            if (_targetData?.EnemyScene == null) return;

            if (!_enemyPools.TryGetValue(_targetData.EnemyScene, out ObjectPool<Enemy> pool))
            {
                Node currentScene = GetTree().CurrentScene;
                if (currentScene == null) return;
                pool = new ObjectPool<Enemy>(_targetData.EnemyScene, currentScene, InitialPoolSizePerScene);
                _enemyPools[_targetData.EnemyScene] = pool;
            }

            Enemy enemyInstance = pool.Get();
            if (enemyInstance == null)
            {
                GD.PrintErr("EnemySpawner could not get an Enemy from the pool.");
                return;
            }

            enemyInstance.GlobalPosition = pathFollow.GlobalPosition;
            enemyInstance.SetStats(_targetData.Health, _targetData.Defense, _targetData.Speed, _targetData.CoinAmount, _targetData.XpAmount, _targetData.Scale, _targetData.Modulate);
            enemyInstance.ReturnToPool = pool.Return;
            enemyInstance.OnSpawn();
        }

        private float GetBiasedProgressRatio()
        {
            if (_player == null) return GD.Randf();

            Vector2 playerVelocity = Vector2.Zero;
            if (_player.GetComponent<VelocityComponent>() is VelocityComponent velocity)
            {
                playerVelocity = velocity.GetMaxVelocity();
            }

            if (playerVelocity.LengthSquared() < 10f || GD.Randf() > velocityBias)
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
                pathFollow.ProgressRatio = candidateRatio;

                Vector2 dirToSpawn = (pathFollow.GlobalPosition - _player.GlobalPosition).Normalized();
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
            foreach (EnemyRow row in EnemyTable)
            {
                if (row?.Enemies == null) continue;
                foreach (EnemyData data in row.Enemies)
                {
                    if (data?.EnemyScene != null)
                        yield return (data.EnemyScene, InitialPoolSizePerScene);
                }
            }
        }


    }
}
