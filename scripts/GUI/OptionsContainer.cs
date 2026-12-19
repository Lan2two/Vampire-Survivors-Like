namespace SurvivorsGame
{
    using Godot;

    public partial class OptionsContainer : SubMenuContainer
    {
        private Button _defaultButton;
        private Button _saveButton;
        private Button _autoPauseButton;
        private VBoxContainer _rebindContainer;

        private bool _saved = true;
        private bool _confirmDiscard = false;

        public OptionsContainer()
        {
            AnimName = "options";
        }

        public override void _Ready()
        {
            base._Ready();
            _defaultButton = GetNodeOrNull<Button>("%DefaultButton");
            _saveButton = GetNodeOrNull<Button>("%SaveButton");
            _autoPauseButton = GetNodeOrNull<Button>("%AutoPause");
            _rebindContainer = GetNodeOrNull<VBoxContainer>("%RebindContainer");

            if (_rebindContainer == null)
            {
                GD.PrintErr("RebindContainer not found in Options Container");
            }

            AddToGroup("OptionsMenu");

            _defaultButton.Pressed += DefaultButton;
            _saveButton.Pressed += SaveButton;
            _autoPauseButton.Toggled += OnAutoPauseButton;
        }

        public void MarkUnsaved()
        {
            _saved = false;
            ResetBackButtonState();
        }

        public override void OnBackButton()
        {
            if (!_saved)
            {
                if (!_confirmDiscard)
                {
                    _confirmDiscard = true;
                    if (BackButton != null)
                        BackButton.Text = "Discard & Back?";
                    return;
                }

                SaveSystem.LoadAndApplyKeybinds();
                RefreshAllButtons();
                _saved = true;
            }

            ResetBackButtonState();
            base.OnBackButton();
        }

        private void DefaultButton()
        {
            SaveSystem.ResetKeybinds();
            RefreshAllButtons();
            _saved = false;
            ResetBackButtonState();
        }

        private void SaveButton()
        {
            bool saved = SaveSystem.SaveKeybinds();
            if (saved)
            {
                _saved = true;
                ResetBackButtonState();
            }
        }

        private void OnAutoPauseButton(bool state)
        {
            PauseMenu.PauseOnFocusLoss = state;
        }

        private void ResetBackButtonState()
        {
            _confirmDiscard = false;
            if (BackButton != null)
                BackButton.Text = "Back";
        }

        private void RefreshAllButtons()
        {
            foreach (Node child in _rebindContainer.GetChildren())
            {
                if (child is RebindButton button)
                {
                    button.UpdateButtonText();
                }
            }
        }

        private bool IsConnectedToBackButton()
        {
            return BackButton.IsConnected(BaseButton.SignalName.Pressed, new Callable(this, nameof(BackButton)));
        }
    }
}
