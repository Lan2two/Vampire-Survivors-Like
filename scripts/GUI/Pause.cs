namespace SurvivorsGame
{
    using Godot;

    public partial class Pause : Label
    {
        private bool _paused = false;
        public override void _Input(InputEvent @event)
        {
            if (Input.IsActionJustPressed("pause"))
            {
                _paused = !_paused;
                if (_paused)
                {
                    PauseGame(true);
                }
                else
                {
                    PauseGame(false);
                }
            }
        }
        private void PauseGame(bool set)
        {
            GetTree().Paused = set;
            Visible = set;
            if (set)
                ProcessMode = ProcessModeEnum.Always;
            else
                ProcessMode = ProcessModeEnum.Pausable;
        }
    }
}