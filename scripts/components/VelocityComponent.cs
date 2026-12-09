namespace SurvivorsGame
{
    using Godot;
    using System.Collections.Generic;

    [GlobalClass]
    public partial class VelocityComponent : Node
    {
        [Export] public Area2D Area2D { get; private set; }
        [Export] public CollisionShape2D CollisionShape { get; private set; }
        [Export(PropertyHint.Layers2DPhysics)] public uint WorldCollisionMask { get; private set; } = 1;
        [Export] public bool CollideWithWorld { get; private set; } = false;
        [Export] public AnimatedSprite2D AnimatedSprite2D { get; private set; }
        [Export] public float MaxSpeed { get; set; } = 100.0f;
        [Export] public float Acceleration { get; private set; } = 40.0f;
        [Export] private bool SpeedVariation { get; set; } = false;

        public Vector2 Velocity;
        public float CurrentMaxSpeed { get; private set; }
        public float CurrentAcceleration { get; private set; }

        private readonly Dictionary<string, (float speedMult, float accelMult)> _modifiers = new();
        private PhysicsShapeQueryParameters2D _query;

        public override void _Ready()
        {
            if (Area2D == null)
            {
                GD.PrintErr($"{Name}: Area2D is not assigned.");
                SetPhysicsProcess(false);
                return;
            }

            if (CollideWithWorld && CollisionShape?.Shape != null)
            {
                _query = new PhysicsShapeQueryParameters2D
                {
                    Shape = CollisionShape.Shape,
                    CollisionMask = WorldCollisionMask,
                    CollideWithBodies = true,
                    CollideWithAreas = false
                };
            }

            if (SpeedVariation)
            {
                MaxSpeed += (float)GD.RandRange(-0.05f, 0.05f) * MaxSpeed;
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

        public void SetMaxSpeed(float maxSpeed)
        {
            MaxSpeed = maxSpeed;
            RecalculateStats();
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

            CurrentMaxSpeed = MaxSpeed * totalSpeedMult;
            CurrentAcceleration = Acceleration * totalAccelMult;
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

        public Vector2 GetMaxVelocity() => Velocity;

        public void Decelerate()
        {
            float step = Mathf.Clamp(CurrentAcceleration * (float)GetPhysicsProcessDeltaTime(), 0f, 1f);
            Velocity = Velocity.MoveToward(Vector2.Zero, step * CurrentAcceleration);
        }

        public void Stop() => Velocity = Vector2.Zero;
        public void StopImmediately() => Stop();

        public void ApplyVelocityChange(Vector2 velocityChange)
        {
            if (Area2D == null || !IsInstanceValid(Area2D)) return;
            Velocity += velocityChange;
        }

        public void Move(Vector2 direction)
        {
            if (direction.X != 0 && AnimatedSprite2D != null)
            {
                AnimatedSprite2D.FlipH = direction.X < 0;
            }

            if (direction == Vector2.Zero)
            {
                Stop();
                return;
            }
        }

        public override void _PhysicsProcess(double delta)
        {
            if (Area2D == null || !IsInstanceValid(Area2D)) return;

            Vector2 motion = Velocity * (float)delta;

            if (CollideWithWorld && _query != null && motion != Vector2.Zero)
            {
                MoveWithSlide(motion, (float)delta);
            }
            else
            {
                Area2D.GlobalPosition += motion;
            }

            Decelerate();
        }

        private void MoveWithSlide(Vector2 motion, float delta)
        {
            PhysicsDirectSpaceState2D spaceState = Area2D.GetWorld2D().DirectSpaceState;
            Vector2 remainingMotion = motion;

            for (int slide = 0; slide < 3; slide++)
            {
                if (remainingMotion.LengthSquared() < 0.0001f) break;

                _query.Transform = CollisionShape.GlobalTransform;
                _query.Motion = remainingMotion;

                float[] result = spaceState.CastMotion(_query);
                float safeFraction = result[0];
                float unsafeFraction = result[1];

                Area2D.GlobalPosition += remainingMotion * safeFraction;

                if (safeFraction >= 1.0f) break;

                _query.Transform = CollisionShape.GlobalTransform.Translated(remainingMotion * unsafeFraction);
                _query.Motion = Vector2.Zero;

                var restInfo = spaceState.GetRestInfo(_query);
                if (restInfo.Count > 0 && restInfo.TryGetValue("normal", out Variant normalVar))
                {
                    Vector2 normal = normalVar.AsVector2();
                    if (normal != Vector2.Zero)
                    {
                        Area2D.GlobalPosition += normal * 0.05f;

                        remainingMotion = remainingMotion * (1f - safeFraction);
                        remainingMotion = remainingMotion.Slide(normal);
                        Velocity = Velocity.Slide(normal);
                        continue;
                    }
                }

                break;
            }
        }
    }
}
