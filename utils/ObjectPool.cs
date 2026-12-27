namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IPool
    {
        int Available { get; }
        bool IsUsableFor(Node parent);
        Task PrewarmAsync(int targetCount, PrewarmBudget budget);
        Node GetNode();
        void Clear();
    }

    public class ObjectPool<T> : IPool where T : Node, IPoolable<T>
    {
        private readonly Queue<T> _pool = new();
        private readonly HashSet<T> _pooledSet = new();
        private readonly PackedScene _scene;
        private readonly Node _parent;
        private readonly int _expandSize;

        public int Available => _pool.Count;

        public ObjectPool(PackedScene scene, Node parent, int initialSize, int expandSize = 16)
        {
            _scene = scene ?? throw new ArgumentNullException(nameof(scene));
            _parent = parent ?? throw new ArgumentNullException(nameof(parent));
            _expandSize = Mathf.Max(1, expandSize);

            for (int i = 0; i < initialSize; i++)
            {
                T instance = CreateNewInstance();
                if (instance != null)
                {
                    Return(instance);
                }
            }
        }

        public bool IsUsableFor(Node parent)
        {
            return GodotObject.IsInstanceValid(_parent) && _parent == parent;
        }

        public async Task PrewarmAsync(int targetCount, PrewarmBudget budget)
        {
            while (_pool.Count < targetCount)
            {
                if (!GodotObject.IsInstanceValid(_parent))
                {
                    break;
                }

                T instance = CreateNewInstance();
                if (instance != null)
                {
                    Return(instance);
                }

                if (budget != null)
                {
                    await budget.StepAsync();
                }
            }
        }


        private T CreateNewInstance()
        {
            if (!GodotObject.IsInstanceValid(_parent))
            {
                GD.PrintErr($"ObjectPool<{typeof(T).Name}>: Parent node is no longer valid.");
                return null;
            }

            T instance = _scene.Instantiate<T>();
            instance.ReturnToPool = Return;
            _parent.AddChild(instance);
            return instance;
        }

        public Node GetNode() => Get();

        public T Get()
        {
            while (_pool.Count > 0)
            {
                T item = _pool.Dequeue();
                _pooledSet.Remove(item);

                if (GodotObject.IsInstanceValid(item))
                {
                    return item;
                }
            }

            if (!GodotObject.IsInstanceValid(_parent))
            {
                return null;
            }

            for (int i = 1; i < _expandSize; i++)
            {
                T extra = CreateNewInstance();
                if (extra != null)
                {
                    Return(extra);
                }
            }

            return CreateNewInstance();
        }

        public void Return(T instance)
        {
            if (!GodotObject.IsInstanceValid(instance)) return;

            if (!_pooledSet.Add(instance)) return;
            instance.OnDespawn();
            _pool.Enqueue(instance);
        }

        public void Clear()
        {
            while (_pool.Count > 0)
            {
                T instance = _pool.Dequeue();
                if (GodotObject.IsInstanceValid(instance))
                {
                    instance.QueueFree();
                }
            }
            _pooledSet.Clear();
        }
    }
}
