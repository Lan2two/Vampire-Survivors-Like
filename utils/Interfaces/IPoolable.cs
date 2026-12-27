namespace SurvivorsGame
{
    using System;
    using System.Collections.Generic;
    using Godot;
    public interface IPoolable
    {
        void OnSpawn();
        void OnDespawn();
    }

    public interface IPoolable<T> : IPoolable where T : class
    {
        Action<T> ReturnToPool { get; set; }
    }

    public interface IPoolPrewarmer
    {
        IEnumerable<(PackedScene scene, int count)> GetPoolRequirements();
    }
}