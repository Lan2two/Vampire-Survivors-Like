namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProximityTargeting : TargetingBehavior
    {
        [Export] public bool AlwaysFire { get; set; } = false;

        public override bool Evaluate(AttackLauncher launcher)
        => AlwaysFire || launcher.HasOverlappingAreas();
    }
}