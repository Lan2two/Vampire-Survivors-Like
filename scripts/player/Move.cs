namespace SurvivorsGame
{
    using Godot;

    public partial class Move : States
    {
        [Export] public VelocityComponent Velocity { get; private set; }
        public override void Enter()
        {
            this.GetPlayer().AnimatedSprite.Play("move");
        }
        public override void PhysicsUpdate(double delta)
        {

            // Get the input direction and handle the movement/deceleration.
            // As good practice, you should replace UI actions with custom gameplay actions.
            Vector2 direction = Input.GetVector("left", "right", "up", "down");
            Velocity.AccelerateToDirection(direction);
            Velocity.Move(direction);

            if (direction == Vector2.Zero)
            {
                ChangeState("Idle");
            }
            else if (Input.IsActionPressed("roll"))
            {
                ChangeState("roll");
            }
        }
    }
}
