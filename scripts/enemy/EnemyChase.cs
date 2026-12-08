namespace SurvivorsGame
{
    using Godot;

    public partial class EnemyChase : States
    {
        [Export] AnimatedSprite2D Sprite { get; set; }
        [Export] PathfindComponent PathfindComponent { get; set; }

        public override void Enter()
        {
            if (PathfindComponent == null)
            {
                GD.PrintErr("PathfindComponent not found");
            }
            if (Sprite == null)
            {
                GD.PrintErr("AnimatedSprite not found");
                return;
            }
            Sprite.Play("chase");
        }
        public override void PhysicsUpdate(double delta)
        {
            if (PathfindComponent == null) return;
            PathfindComponent?.PathfindToPlayer();
        }

    }
}
