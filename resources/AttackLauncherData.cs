
namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    [GlobalClass]
    public partial class AttackLauncherData : Resource
    {
        public AttackLauncherData()
        {
            ResourceLocalToScene = true;
        }

        [ExportGroup("Attack Launcher")]
        [Export] public UpgradeBinding UpgradeBinding { get; set; }
        [Export] public ProjectileData StartingConfig { get; set; }
        [Export] public Array<float> ExtraShootPoints { get; set; } = new();
        [Export] public bool LookAtEnemy { get; set; } = true;
        [Export] public bool AlwaysFire { get; set; } = false;
        [Export] public bool FollowParent { get; set; } = false;
        [Export] public int InitialPoolCount { get; set; } = 50;

        [ExportGroup("Manual Attacks")]
        [Export] public bool ManualFire { get; set; } = false;
        [Export] public bool HideDuringAttack { get; set; }
    }
}