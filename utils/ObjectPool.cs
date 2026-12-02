namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Collections.Generic;

    public class ObjectPool<T> where T : Node, IPoolable
    {
        private readonly Queue<T> _pool = new();
        private readonly HashSet<T> _pooledSet = new();
        private readonly PackedScene _scene;
        private readonly Node _parent;
        private readonly int _expandSize;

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

        private T CreateNewInstance()
        {
            if (!GodotObject.IsInstanceValid(_parent))
            {
                GD.PrintErr($"ObjectPool<{typeof(T).Name}>: Parent node is no longer valid");
                return null;
            }
            T instance = _scene.Instantiate<T>();
            _parent.CallDeferred(Node.MethodName.AddChild, instance);
            return instance;
        }

        public T Get()
        {
            while (_pool.Count > 0)
            {
                T item = _pool.Dequeue();
                _pooledSet.Remove(item);

                if (GodotObject.IsInstanceValid(item))
                {
                    return _pool.Dequeue();
                }
            }

            for (int i = 1; i < _expandSize; i++)
            {
                T newInstance = CreateNewInstance();
                if (newInstance != null)
                {
                    Return(newInstance);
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
