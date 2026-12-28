namespace SurvivorsGame
{
    using System.Collections.Generic;
    using Godot;
    using Godot.Collections;

    [GlobalClass]
    public partial class EnemyData : Resource, IPoolPrewarmer
    {
        [ExportGroup("Enemy Data")]
        [Export] public float Health { get; set; } = 15;
        [Export] public float Defense { get; set; } = 0f;
        [Export] public float Speed { get; set; } = 25f;
        [Export] public float CoinAmount { get; set; } = 2f;
        [Export] public float XpAmount { get; set; } = 2f;
        [Export] public float Scale { get; set; } = 1f;
        [Export] public Color Modulate { get; set; } = Colors.White;
        [Export] public Array<PackedScene> ItemDrops { get; set; } = new();
        private PackedScene _enemyScene;
        [Export]
        public PackedScene EnemyScene
        {
            get => _enemyScene ??= ResourceLoader.Load<PackedScene>("res://scenes/enemy.tscn");
            set => _enemyScene = value;
        }

        [Export] public int SpawnCount { get; set; } = 1;
        [Export(PropertyHint.Range, "0.0,100.0,0.1,or_greater")]
        public float SpawnWeight { get; set; } = 1.0f;

        [ExportGroup("Attack Launcher")]
        [Export] public AttackLauncherData AttackLauncherData { get; set; }

        public IEnumerable<(PackedScene scene, int count)> GetPoolRequirements()
        {
            if (AttackLauncherData == null || AttackLauncherData.FollowNode) yield break;

            PackedScene attackScene = AttackLauncherData.StartingConfig?.SpawnScene;
            if (attackScene != null)
            {
                yield return (attackScene, AttackLauncherData.InitialPoolCount);
            }

            if (EnemyScene != null)
            {
                Node sample = EnemyScene.Instantiate();
                foreach (IPoolPrewarmer prewarmer in FindPrewarmers(sample))
                {
                    foreach ((PackedScene scene, int count) req in prewarmer.GetPoolRequirements())
                    {
                        yield return req;
                    }
                }
                sample.Free();
            }
        }

        private static IEnumerable<IPoolPrewarmer> FindPrewarmers(Node root)
        {
            if (root is IPoolPrewarmer rootPrewarmer)
            {
                yield return rootPrewarmer;
            }

            foreach (Node child in root.GetChildren())
            {
                foreach (IPoolPrewarmer childPrewarmer in FindPrewarmers(child))
                {
                    yield return childPrewarmer;
                }
            }
        }
    }
}