namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    public partial class ChecksContainer : HBoxContainer
    {
        private Array<CheckBox> _checkBoxes = new();
        public override void _Ready()
        {
        }

        public void AddChecks(int count)
        {
            int currentCount = 0;
            _checkBoxes.Clear();
            foreach (Node child in GetChildren())
            {
                child.QueueFree();
            }

            for (int i = currentCount; i < count; i++)
            {
                CheckBox checkBox = new()
                {
                    MouseFilter = MouseFilterEnum.Ignore
                };
                _checkBoxes.Add(checkBox);
                AddChild(checkBox);
            }
        }

        public void ToggleBox(int i, bool state = true)
        {
            _checkBoxes[i].ButtonPressed = state;
        }

        public void ToggleAllBoxes(bool state)
        {
            foreach (CheckBox box in _checkBoxes)
            {
                box.ButtonPressed = state;
            }
        }
    }
}