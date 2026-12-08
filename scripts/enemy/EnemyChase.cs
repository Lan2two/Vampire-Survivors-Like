namespace SurvivorsGame
{
    using Godot;

    public partial class EnemyChase : States
    {
        [Export] Enemy Enemy { get; set; }
        [Export] PathfindComponent PathfindComponent { get; set; }

        public override void Enter()
        {
            Enemy.AnimatedSprite.Play("chase");
        }
        public override void PhysicsUpdate(double delta)
        {
            PathfindComponent?.PathfindToPlayer();
        }

    }
}
