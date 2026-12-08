namespace SurvivorsGame
{
    using Godot;
    using System;

    [GlobalClass]
    public partial class DetectionComponent : Area2D
    {
        public CollisionShape2D Shape;
        private bool _playerInRange = false;

        public override void _Ready()
        {
            Shape = GetNodeOrNull<CollisionShape2D>("CollisionShape2D");
            BodyEntered += OnBodyEntered;
            BodyExited += OnBodyExit;
        }

        public override void _ExitTree()
        {
            BodyEntered -= OnBodyEntered;
            BodyExited -= OnBodyExit;
        }

        public void Reset()
        {
            _playerInRange = false;
        }

        public bool IsPlayerInRange()
        {
            return _playerInRange;
        }

        private void OnBodyEntered(Node body)
        {
            if (body is Player)
            {
                _playerInRange = true;
            }
        }

        private void OnBodyExit(Node body)
        {
            if (body is Player)
            {
                _playerInRange = false;
            }
        }
    }
}
