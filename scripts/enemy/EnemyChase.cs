namespace SurvivorsGame
{
    using Godot;

    public partial class EnemyChase : States
    {
        [Export] Enemy enemy { get; set; }
        [Export] PathfindComponent pathfindComponent { get; set; }

        public override void Enter()
        {
            enemy.animatedSprite.Play("chase");
        }
        public override void PhysicsUpdate(double delta)
        {
            pathfindComponent?.PathfindToPlayer();
        }

    }
}
