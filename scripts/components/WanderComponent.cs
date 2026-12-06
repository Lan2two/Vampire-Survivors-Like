namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class WanderComponent : Node
    {
        [Export] Area2D characterBody { get; set; }
        [Export] PathfindComponent pathfindComponent { get; set; }
        [Export] float WanderSpeed { get; set; } = 10f;
        [Export] float ReturnSpeed { get; set; } = 20f;
        [Export] float WanderRadius { get; set; } = 100f;
        private Vector2 targetPosition;
        private Vector2 originPoint;
        private bool returnHome;

        public override void _Ready()
        {
            if (characterBody == null)
                GD.PrintErr("CharacterBody not set");
            PickNewWanderPoint();
            originPoint = characterBody.GlobalPosition;
        }

        public void Wander()
        {
            if (characterBody == null || pathfindComponent == null)
                return;
            float distanceToOrigin = characterBody.GlobalPosition.DistanceTo(originPoint);
            if (distanceToOrigin > WanderRadius)
            {
                returnHome = true;
                targetPosition = originPoint;
            }
            pathfindComponent.PathfindToPoint(targetPosition);
            if (pathfindComponent.ReachedTarget())
            {
                if (returnHome)
                    returnHome = false;
                PickNewWanderPoint();
            }
        }

        private void PickNewWanderPoint()
        {
            float randAngle = GD.Randf() * Mathf.Tau;
            float randDistance = GD.Randf() * WanderRadius;
            targetPosition = originPoint + new Vector2(Mathf.Cos(randAngle), Mathf.Sin(randAngle)) * randDistance;
        }
    }
}
