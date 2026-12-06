namespace SurvivorsGame
{
    using Godot;

    public partial class EnemyIdle : States
    {
        [Export] Enemy enemy { get; set; }
        [Export] DetectionComponent detectionComponent { get; set; }
        [Export] WanderComponent wanderComponent { get; set; }
        public override void Enter()
        {
            enemy.animatedSprite.Play("idle");
        }

        public override void PhysicsUpdate(double delta)
        {
            if (detectionComponent?.IsPlayerInRange() == true)
            {
                ChangeState("Chase");
            }
            wanderComponent?.Wander();
        }
    }
}
