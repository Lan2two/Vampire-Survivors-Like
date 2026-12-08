namespace SurvivorsGame
{
    using Godot;

    public partial class EnemySpawn : States
    {
        [Export] Enemy Enemy { get; set; }
        public override void Enter()
        {
            Enemy.AnimatedSprite.Play("spawn");
            Enemy.AnimatedSprite.AnimationFinished += OnAnimationFinished;
            Enemy.Collisionbox.SetDeferred("disabled", true);

        }
        public override void Exit()
        {
            Enemy.AnimatedSprite.AnimationFinished -= OnAnimationFinished;
            Enemy.Collisionbox.SetDeferred("disabled", false);
        }

        private void OnAnimationFinished()
        {
            ChangeState("Chase");
        }
    }
}
