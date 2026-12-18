namespace SurvivorsGame
{
    using System;
    using System.Collections.Generic;
    using Godot;
    public sealed class LauncherContext
    {
        public AttackLauncher Launcher { get; init; }
        public ProjectileData ActiveConfig { get; set; }
        public IReadOnlyList<Marker2D> ShootPoints { get; init; }
        public ObjectPool<Projectile> BulletPool { get; set; }
        public Action<Projectile> ReturnToPool { get; init; }
        public Action OnProjectileSpawned { get; init; }
        public int SpawnGeneration { get; set; }
    }
}