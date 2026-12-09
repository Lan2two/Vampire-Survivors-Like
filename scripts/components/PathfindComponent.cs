using Godot;

namespace SurvivorsGame
{
    [GlobalClass]
    public partial class PathfindComponent : NavigationAgent2D
    {
        [Export] private Area2D CharacterBody { get; set; }
        [Export] private VelocityComponent VelocityComponent { get; set; }
        [Export] private float Threshold { get; set; } = 3.0f;
        [Export] private float PathUpdateInterval { get; set; } = 0.2f;
        [Export] private bool UseNavigation { get; set; } = false;

        private float _distanceToTarget;
        private bool _targetReached = false;
        private bool _hasTargetPosition;
        private Player _player;
        private float _timeSinceLastUpdate = 0.0f;

        public override void _Ready()
        {
            _player = this.GetPlayer();
            if (UseNavigation)
                TargetDesiredDistance = Threshold;
            AvoidanceEnabled = false;

            if (CharacterBody == null || VelocityComponent == null)
            {
                GD.PrintErr("Missing dependencies in PathfindComponent");
                return;
            }

            _timeSinceLastUpdate = (float)GD.RandRange(0.0f, PathUpdateInterval);
        }

        public void PathfindToPlayer()
        {
            if (CharacterBody == null || VelocityComponent == null)
                return;

            if (!IsInstanceValid(_player))
            {
                _player = this.GetPlayer();
                if (_player == null) return;
            }

            if (UseNavigation)
            {
                _timeSinceLastUpdate += (float)GetPhysicsProcessDeltaTime();
                if (!_hasTargetPosition || _timeSinceLastUpdate >= PathUpdateInterval)
                {
                    Vector2 target = _player.GlobalPosition;
                    if (!_hasTargetPosition || TargetPosition != target)
                        TargetPosition = target;
                    _timeSinceLastUpdate = 0.0f;
                    _hasTargetPosition = true;
                }
            }

            MoveTowardTarget(_player.GlobalPosition);
        }

        public void PathfindToPoint(Vector2 target)
        {
            if (CharacterBody == null || VelocityComponent == null)
                return;

            if (UseNavigation && (!_hasTargetPosition || TargetPosition != target))
            {
                TargetPosition = target;
                _hasTargetPosition = true;
            }

            MoveTowardTarget(target);
        }

        private void MoveTowardTarget(Vector2 finalTarget)
        {
            _distanceToTarget = CharacterBody.GlobalPosition.DistanceTo(finalTarget);
            _targetReached = UseNavigation
                ? IsTargetReached()
                : _distanceToTarget <= Threshold;

            if (_targetReached)
            {
                VelocityComponent.Stop();
                return;
            }

            Vector2 nextPathPosition = UseNavigation ? GetNextPathPosition() : finalTarget;
            Vector2 direction = CharacterBody.GlobalPosition.DirectionTo(nextPathPosition).Normalized();
            VelocityComponent.AccelerateToDirection(direction);
            VelocityComponent.Move(direction);
        }

        public float DistanceFromTarget() => _distanceToTarget;
        public bool ReachedTarget() => _targetReached;
        public new bool TargetReached() => _targetReached;
    }
}
