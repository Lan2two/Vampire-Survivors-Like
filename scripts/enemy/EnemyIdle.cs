namespace SurvivorsGame
{
    using Godot;

    public partial class EnemyIdle : States
    {
        [Export] Enemy Enemy { get; set; }
        [Export] DetectionComponent DetectionComponent { get; set; }
        [Export] WanderComponent WanderComponent { get; set; }
        public override void Enter()
        {
            Enemy.AnimatedSprite.Play("idle");
        }

        public override void PhysicsUpdate(double delta)
        {
            if (DetectionComponent?.IsPlayerInRange() == true)
            {
                ChangeState("Chase");
            }
            WanderComponent?.Wander();
        }
    }
}
