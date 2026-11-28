namespace SurvivorsGame
{
    using Godot;
    using System.Collections.Generic;

    [GlobalClass]
    public partial class VelocityComponent : Node
    {
        [Export] public CharacterBody2D characterBody;
        [Export] public AnimatedSprite2D animatedSprite2D;
        [Export] public float maxSpeed = 100.0f;
        [Export] public float acceleration = 40.0f;
        [Export] private bool SpeedVariation = false;

        public Vector2 Velocity;

        public float CurrentMaxSpeed { get; private set; }
        public float CurrentAcceleration { get; private set; }

        private readonly Dictionary<string, (float speedMult, float accelMult)> _modifiers = new();

        public override void _Ready()
        {
            if (characterBody == null)
            {
                GD.PrintErr($"{Name}: CharacterBody2D is not assigned.");
                SetPhysicsProcess(false);
                return;
            }

            if (SpeedVariation)
            {
                maxSpeed += (float)GD.RandRange(-0.05f, 0.05f) * maxSpeed;
            }

            RecalculateStats();
        }

        public void SetModifier(string source, float speedMult = 1f, float accelMult = 1f)
        {
            _modifiers[source] = (speedMult, accelMult);
            RecalculateStats();
        }

        public void RemoveModifier(string source)
        {
            if (_modifiers.Remove(source))
            {
                RecalculateStats();
            }
        }

        private void RecalculateStats()
        {
            float totalSpeedMult = 1f;
            float totalAccelMult = 1f;

            foreach (var mod in _modifiers.Values)
            {
                totalSpeedMult *= mod.speedMult;
                totalAccelMult *= mod.accelMult;
            }

            CurrentMaxSpeed = maxSpeed * totalSpeedMult;
            CurrentAcceleration = acceleration * totalAccelMult;
        }

        public void AccelerateToVelocity(Vector2 velocity)
        {
            float step = Mathf.Clamp(CurrentAcceleration * (float)GetPhysicsProcessDeltaTime(), 0f, 1f);
            Velocity = Velocity.MoveToward(velocity, step * CurrentMaxSpeed);
        }

        public void AccelerateToDirection(Vector2 direction)
        {
            float step = Mathf.Clamp(CurrentAcceleration * (float)GetPhysicsProcessDeltaTime(), 0f, 1f);
            Velocity = Velocity.MoveToward(direction * CurrentMaxSpeed, step * CurrentMaxSpeed);
        }

        public Vector2 GetMaxVelocity()
        {
            return Velocity;
        }

        public void Decelerate()
        {
            float step = Mathf.Clamp(CurrentAcceleration * (float)GetPhysicsProcessDeltaTime(), 0f, 1f);
            Velocity = Velocity.MoveToward(Vector2.Zero, step * CurrentAcceleration);
        }

        public void Stop()
        {
            Velocity = Vector2.Zero;
        }

        public void StopImmediately()
        {
            Stop();
            if (characterBody != null && IsInstanceValid(characterBody))
            {
                characterBody.Velocity = Vector2.Zero;
            }
        }

        public void ApplyVelocityChange(Vector2 velocityChange)
        {
            if (characterBody == null || !IsInstanceValid(characterBody)) return;
            Velocity += velocityChange;
            characterBody.Velocity += velocityChange;
        }

        public void Move(Vector2 direction)
        {
            if (direction.X != 0 && animatedSprite2D != null)
            {
                animatedSprite2D.FlipH = direction.X < 0;
            }

            if (direction == Vector2.Zero)
            {
                Stop();
                return;
            }
        }

        public override void _PhysicsProcess(double delta)
        {
            if (characterBody == null || !IsInstanceValid(characterBody)) return;
            characterBody.Velocity = Velocity;
            characterBody.MoveAndSlide();
            Velocity = characterBody.Velocity;
            Decelerate();
        }
    }
}
