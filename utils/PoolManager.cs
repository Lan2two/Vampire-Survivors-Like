namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public partial class PoolManager : Node
    {
        public static PoolManager Instance { get; private set; }

        private readonly Dictionary<PackedScene, IPool> _pools = new();

        public override void _Ready()
        {
            Instance = this;
        }

        public override void _ExitTree()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public IPool GetPool(PackedScene scene, Node parent, int initialSize = 0, int expandSize = 16)
        {
            if (scene == null || !IsInstanceValid(parent))
            {
                return null;
            }

            if (_pools.TryGetValue(scene, out IPool existing) && existing.IsUsableFor(parent))
            {
                return existing;
            }

            Node sample = scene.Instantiate();
            Type nodeType = sample.GetType();
            Type poolItemType = GetPoolItemType(nodeType);
            sample.Free();

            if (poolItemType == null)
            {
                GD.PrintErr($"PoolManager: scene '{scene.ResourcePath}' root ({nodeType.Name}) does not implement IPoolable");
                return null;
            }

            Type poolType = typeof(ObjectPool<>).MakeGenericType(poolItemType);
            IPool pool = (IPool)Activator.CreateInstance(poolType, scene, parent, initialSize, expandSize);
            _pools[scene] = pool;
            return pool;
        }

        public async Task PrewarmAsync(IReadOnlyList<(PackedScene scene, int count)> requirements, Node parent, PrewarmBudget budget)
        {
            Dictionary<PackedScene, int> targets = new();
            foreach ((PackedScene scene, int count) in requirements)
            {
                if (scene == null || count <= 0) continue;
                targets.TryGetValue(scene, out int current);
                if (count > current)
                {
                    targets[scene] = count;
                }
            }

            foreach (KeyValuePair<PackedScene, int> target in targets)
            {
                await PrewarmSceneAsync(target.Key, target.Value, parent, budget);
            }
        }

        private async Task PrewarmSceneAsync(PackedScene scene, int count, Node parent, PrewarmBudget budget)
        {
            if (!_pools.TryGetValue(scene, out IPool pool) || !pool.IsUsableFor(parent))
            {
                Node sample = scene.Instantiate();
                Type nodeType = sample.GetType();
                Type poolItemType = GetPoolItemType(nodeType);
                sample.Free();

                if (poolItemType == null)
                {
                    GD.PrintErr($"PoolManager: scene '{scene.ResourcePath}' root ({nodeType.Name}) does not implement IPoolable");
                    return;
                }

                Type pooltype = typeof(ObjectPool<>).MakeGenericType(poolItemType);
                pool = (IPool)Activator.CreateInstance(pooltype, scene, parent, 0, 16);
                _pools[scene] = pool;
            }

            int missing = count - pool.Available;
            if (missing <= 0f) return;

            budget.AddWork(missing);
            await pool.PrewarmAsync(count, budget);
        }

        private static Type GetPoolItemType(Type nodeType)
        {
            Type poolItemType = null;
            for (Type candidate = nodeType; candidate != null && typeof(Node).IsAssignableFrom(candidate); candidate = candidate.BaseType)
            {
                if (typeof(IPoolable<Type>).IsAssignableFrom(candidate))
                {
                    poolItemType = candidate;
                }
            }

            return poolItemType;
        }

        public void ClearAllPools()
        {
            foreach (IPool pool in _pools.Values)
            {
                pool.Clear();
            }
            _pools.Clear();
        }
    }
}
