namespace SurvivorsGame
{
    using Godot;

    public partial class RollDisplay : TextureProgressBar
    {

        private Roll _roll;
        public override void _Ready()
        {
            _roll = this.GetPlayer().RollState;
            if (_roll == null)
            {
                SetProcess(false);
                return;
            }
            Visible = true;
            Step = 0.01;
            MaxValue = _roll.RollCooldown;
        }

        public override void _Process(double delta)
        {
            if (_roll == null)
            {
                return;
            }
            _roll.Timer -= delta;
            Value = _roll.Timer;
        }

    }
}