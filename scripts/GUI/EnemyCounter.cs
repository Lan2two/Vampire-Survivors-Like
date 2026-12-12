namespace SurvivorsGame
{
    using Godot;

    public partial class EnemyCounter : Label
    {
        public override void _Ready()
        {
            UpdateLabel();
            Enemy.AliveUpdate += UpdateLabel;
        }

        public override void _ExitTree()
        {
            Enemy.AliveUpdate -= UpdateLabel;
        }


        private void UpdateLabel()
        {
            Text = $"Enemies: {Enemy.Alive}";
        }
    }
}
