
namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    public enum TargetingMode
    {
        Manual,
        Proximity,
        Closest
    }

    public enum FirePatternType
    {
        BurstSpread
    }

    [GlobalClass]
    public partial class AttackLauncherData : Resource
    {
        [ExportGroup("Weapon")]
        [Export] public ProjectileData StartingConfig { get; set; }
        [Export] public Array<UpgradeTag> Tags { get; set; } = new();

        [ExportGroup("Behavior")]
        [Export] public TargetingBehavior Targeting { get; set; }
        [Export] public FirePattern FirePattern { get; set; }

        [ExportGroup("Attack Pool")]
        [Export] public bool FollowNode { get; set; } = false;
        [Export] public NodePath FollowNodePath { get; set; } = new NodePath();
        [Export] public int InitialPoolCount { get; set; } = 50;

        [ExportGroup("Visuals")]
        [Export] public bool HideDuringAttack { get; set; } = false;
    }
}