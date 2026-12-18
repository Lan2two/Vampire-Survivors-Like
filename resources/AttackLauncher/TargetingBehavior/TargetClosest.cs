namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class TargetClosest : TargetingBehavior
    {
        [Export] public bool RotateTowardsTarget { get; set; } = true;
        [Export] public bool FireWithoutTarget { get; set; } = false;

        public override bool Evaluate(AttackLauncher launcher)
        {
            Node2D closest = null;
            float closestDistSq = float.MaxValue;

            foreach (Area2D area in launcher.GetOverlappingAreas())
            {
                if (!IsInstanceValid(area)) continue;

                float distSq = launcher.GlobalPosition.DistanceSquaredTo(area.GlobalPosition);
                if (distSq < closestDistSq)
                {
                    closestDistSq = distSq;
                    closest = area;
                }
            }

            if (closest != null)
            {
                if (RotateTowardsTarget) launcher.LookAt(closest.GlobalPosition);
                return true;
            }

            return FireWithoutTarget;
        }
    }
}