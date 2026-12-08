namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class WanderComponent : Node
    {
        [Export] Area2D CharacterBody { get; set; }
        [Export] PathfindComponent PathfindComponent { get; set; }
        [Export] float WanderSpeed { get; set; } = 10f;
        [Export] float ReturnSpeed { get; set; } = 20f;
        [Export] float WanderRadius { get; set; } = 100f;
        private Vector2 _targetPosition;
        private Vector2 _originPoint;
        private bool _returnHome;

        public override void _Ready()
        {
            if (CharacterBody == null)
                GD.PrintErr("CharacterBody not set");
            PickNewWanderPoint();
            _originPoint = CharacterBody.GlobalPosition;
        }

        public void Wander()
        {
            if (CharacterBody == null || PathfindComponent == null)
                return;
            float distanceToOrigin = CharacterBody.GlobalPosition.DistanceTo(_originPoint);
            if (distanceToOrigin > WanderRadius)
            {
                _returnHome = true;
                _targetPosition = _originPoint;
            }
            PathfindComponent.PathfindToPoint(_targetPosition);
            if (PathfindComponent.ReachedTarget())
            {
                if (_returnHome)
                    _returnHome = false;
                PickNewWanderPoint();
            }
        }

        private void PickNewWanderPoint()
        {
            float randAngle = GD.Randf() * Mathf.Tau;
            float randDistance = GD.Randf() * WanderRadius;
            _targetPosition = _originPoint + new Vector2(Mathf.Cos(randAngle), Mathf.Sin(randAngle)) * randDistance;
        }
    }
}
