
namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    [GlobalClass]
    public partial class AttackLauncherData : Resource
    {
        [Export] public ProjectileData StartingConfig { get; set; }
        [Export] public TargetingBehavior Targeting { get; set; }
        [Export] public FirePattern FirePattern { get; set; }
        [Export] public Array<float> ExtraShootPoints { get; set; } = new();
        [Export] public UpgradeBinding UpgradeBinding { get; set; }
        [Export] public bool FollowNode { get; set; } = false;
        [Export] public NodePath FollowNodePath { get; set; } = new NodePath();
        [Export] public int InitialPoolCount { get; set; } = 50;
        [Export] public bool HideDuringAttack { get; set; } = false;
    }
}