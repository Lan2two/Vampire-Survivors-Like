namespace SurvivorsGame
{
    using System.Collections.Generic;

    using Godot;
    using Godot.Collections;

    public partial class LootComponent : Node, IPoolPrewarmer
    {
        [Export] private Array<PackedScene> LootTable { get; set; } = new();
        [Export] private float XpDropRate { get; set; } = 100;
        [Export] private float HealthDropRate { get; set; } = .1f;
        [Export] private float CoinDroprate { get; set; } = 1f;
        [Export] private float LootDropRate { get; set; } = .05f;
        [Export] private Enemy Enemy { get; set; }
        [Export] private EnemyDeath DeathState { get; set; }
        [Export] private PackedScene XpOrbScene { get; set; }
        [Export] private PackedScene HpOrbScene { get; set; }
        [Export] private PackedScene CoinScene { get; set; }

        private const int InitialXpPool = 300;
        private const int InitialHpPool = 30;
        private const int InitialCoinPool = 30;
        private const int InitialLootPool = 3;

        private Node _currentScene;

        public override void _Ready()
        {
            if (DeathState == null)
            {
                GD.PrintErr("EnemyDeath unassigned in LootComponent.");
                return;
            }
            if (Enemy == null)
            {
                GD.PrintErr("Enemy unassigned in LootComponent.");
                return;
            }
            if (XpOrbScene == null)
            {
                GD.PrintErr("XpOrbScene unassigned in LootComponent.");
                return;
            }

            _currentScene = GetTree().CurrentScene;
            DeathState.OnDeath += OnDeath;
        }

        public override void _ExitTree()
        {
            if (DeathState != null)
            {
                DeathState.OnDeath -= OnDeath;
            }
        }

        private ObjectPool<T> GetOrCreatePool<T>(PackedScene scene) where T : Node, IPoolable<T>
        {
            if (!IsInstanceValid(_currentScene))
            {
                _currentScene = GetTree().CurrentScene;
            }
            if (_currentScene == null || PoolManager.Instance == null)
            {
                return null;
            }

            return (ObjectPool<T>)PoolManager.Instance.GetPool(scene, _currentScene);
        }

        private void OnDeath()
        {
            DropAbsorbable(XpOrbScene, XpDropRate, Enemy.XpAmount);
            DropAbsorbable(HpOrbScene, HealthDropRate);
            DropAbsorbable(CoinScene, CoinDroprate, Enemy.CoinAmount);
            RollItem(LootDropRate);
        }

        public void DropAbsorbable(PackedScene packedScene, float chance, float amount = 0)
        {
            if (packedScene == null)
            {
                GD.PrintErr("Dropped scene is null");
                return;
            }

            float rand = (float)GD.RandRange(0f, 100f);
            if (rand > chance)
            {
                return;
            }

            ObjectPool<Absorbable> pool = GetOrCreatePool<Absorbable>(packedScene);
            if (pool == null)
            {
                GD.PrintErr("LootComponent cannot drop loot because there is no current scene.");
                return;
            }

            Absorbable instance = pool.Get();
            if (instance == null)
            {
                GD.PrintErr("LootComponent failed to get Absorbable from pool.");
                return;
            }

            instance.GlobalPosition = Enemy.GlobalPosition + new Vector2(GD.RandRange(-5, 5), GD.RandRange(-5, 5));
            instance.SetAmount(amount);
            instance.ReturnToPool = pool.Return;
            instance.OnSpawn();
        }

        public void RollItem(float chance)
        {
            if (LootTable.Count == 0)
            {
                return;
            }

            float lootChance = (float)GD.RandRange(0f, 100f);
            if (lootChance > chance)
            {
                return;
            }

            int randItemIndex = GD.RandRange(0, LootTable.Count - 1);
            PackedScene rolledItem = LootTable[randItemIndex];
            DropScene(rolledItem);
        }

        private void DropScene(PackedScene scene)
        {
            if (scene == null) return;

            if (!IsInstanceValid(_currentScene))
            {
                _currentScene = GetTree().CurrentScene;
            }
            if (_currentScene == null)
            {
                GD.PrintErr("LootComponent cannot drop loot because there is no current scene.");
                return;
            }

            IPool pool = PoolManager.Instance.GetPool(scene, _currentScene);
            if (pool == null)
            {
                GD.PrintErr("LootComponent failed to get a pool");
                return;
            }

            if (pool.GetNode() is not Node2D instance)
            {
                GD.PrintErr("LootComponent failed to get a Node2D from the pool");
                return;
            }

            instance.GlobalPosition = Enemy.GlobalPosition + new Vector2(GD.RandRange(-5, 5), GD.RandRange(-5, 5));
            if (instance is IPoolable poolable)
            {
                poolable.OnSpawn();
            }
        }

        public IEnumerable<(PackedScene scene, int count)> GetPoolRequirements()
        {
            if (XpOrbScene != null) yield return (XpOrbScene, InitialXpPool);
            if (HpOrbScene != null) yield return (HpOrbScene, InitialHpPool);
            if (CoinScene != null) yield return (CoinScene, InitialCoinPool);

            if (LootTable != null)
            {
                foreach (PackedScene scene in LootTable)
                {
                    if (scene != null)
                    {
                        yield return (scene, InitialLootPool);
                    }
                }
            }
        }

    }
}
