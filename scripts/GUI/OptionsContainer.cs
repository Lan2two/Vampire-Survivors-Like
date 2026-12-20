namespace SurvivorsGame
{
    using Godot;

    public partial class OptionsContainer : SubMenuContainer
    {
        private Button _defaultButton;
        private Button _saveButton;
        private VBoxContainer _rebindContainer;
        private TabContainer _tabs;
        private GeneralOptions _general;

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
            _rebindContainer = GetNodeOrNull<VBoxContainer>("%RebindContainer");
            _tabs = GetNodeOrNull<TabContainer>("Panel/TabContainer");
            _general = GetNodeOrNull<GeneralOptions>("Panel/TabContainer/General");

            if (_saveButton == null)
            {
                GD.PrintErr("SaveButton not found in Options Container");
            }

            if (_defaultButton == null)
            {
                GD.PrintErr("DefaultButton not found in Options Container");
            }

            if (_rebindContainer == null)
            {
                GD.PrintErr("RebindContainer not found in Options Container");
            }

            if (_tabs == null)
            {
                GD.PrintErr("TabContainer not found in Options Container");
            }

            if (_general == null)
            {
                GD.PrintErr("GeneralTab not found in Option Container");
            }
            else
            {
                _general.Modified += MarkUnsaved;
            }

            AddToGroup("OptionsMenu");

            _defaultButton?.Pressed += DefaultButton;
            _saveButton?.Pressed += SaveButton;
        }

        public override void _ExitTree()
        {
            if (_defaultButton != null)
            {
                _defaultButton.Pressed -= DefaultButton;
            }
            if (_saveButton != null)
            {
                _saveButton.Pressed -= SaveButton;
            }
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
                _general?.Revert();
                _saved = true;
            }

            ResetBackButtonState();
            base.OnBackButton();
        }

        private void DefaultButton()
        {
            if (IsGeneralTabActive())
            {
                _general.ResetToDefaults();
            }
            else
            {
                SaveSystem.ResetKeybinds();
                RefreshAllButtons();
            }

            _saved = false;
            ResetBackButtonState();
        }

        private void SaveButton()
        {
            bool saved = SaveSystem.SaveKeybinds();
            if (_general != null)
            {
                saved &= _general.Save();
            }

            if (saved)
            {
                _saved = true;
                ResetBackButtonState();
            }
        }

        private bool IsGeneralTabActive()
        {
            return _general != null && _tabs != null && _tabs.GetCurrentTabControl() == _general;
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
