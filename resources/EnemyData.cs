namespace SurvivorsGame
{
    using Godot;
    [GlobalClass]
    public partial class EnemyData : Resource
    {
        [ExportGroup("Enemy Data")]
        [Export] public float Health { get; set; } = 15;
        [Export] public float Defense { get; set; } = 0f;
        [Export] public float Speed { get; set; } = 25f;
        [Export] public float CoinAmount { get; set; } = 2f;
        [Export] public float XpAmount { get; set; } = 2f;
        [Export] public float Scale { get; set; } = 1f;
        [Export] public Color Modulate { get; set; } = Colors.White;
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
        private PackedScene _attackLauncherScene;
        [Export]
        public PackedScene AttackLauncherScene
        {
            get => _attackLauncherScene ??= ResourceLoader.Load<PackedScene>("res://scenes/gun.tscn");
            set => _attackLauncherScene = value;
        }
        [Export] public AttackLauncherData AttackLauncherData { get; set; }
    }
}