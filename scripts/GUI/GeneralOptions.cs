namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Collections.Generic;
    using System.Numerics;

    public partial class GeneralOptions : Control
    {
        public event Action Modified;

        private VBoxContainer _list;
        private SettingsValues _pending;

        private readonly List<(CheckButton button, Func<SettingsValues, bool> read, BaseButton.ToggledEventHandler handler)> _toggles = new();

        public override void _Ready()
        {
            _list = GetNodeOrNull<VBoxContainer>("ScrollContainer/VBoxContainer");

            _pending = GameSettings.Current.Clone();

            AddToggle("Auto Pause", v => v.AutoPause, (v, on) => v.AutoPause = on, "Pauses the game when it is out of focus.");
            AddToggle("Screen Shake", v => v.ScreenShake, (v, on) => v.ScreenShake = on, "Shake the camera when taking damage.");
            AddToggle("Damage Numbers", v => v.DamageNumbers, (v, on) => v.DamageNumbers = on, "Show damage numbers upon damage dealt or taken.");
            AddToggle("Fullscreen", v => v.FullScreen, (v, on) => v.FullScreen = on);
            AddToggle("VSync", v => v.VSync, (v, on) => v.VSync = on, "Syncs framerate to your monitor. Turn off to uncap framerate.");
            AddToggle("Debug", v => v.Debug, (v, on) => v.Debug = on, "Toggles debugging tools");
        }

        public override void _ExitTree()
        {
            foreach ((CheckButton button, _, BaseButton.ToggledEventHandler handler) in _toggles)
            {
                if (IsInstanceValid(button))
                {
                    button.Toggled -= handler;
                }
            }
            _toggles.Clear();
        }

        public bool Save()
        {
            return GameSettings.Apply(_pending);
        }

        public void Revert()
        {
            _pending = GameSettings.Current?.Clone() ?? GameSettings.Defaults();
            RefreshToggles();
        }

        public void ResetToDefaults()
        {
            _pending = GameSettings.Defaults();
            RefreshToggles();
        }

        private void AddToggle(string text, Func<SettingsValues, bool> read, Action<SettingsValues, bool> write, string tooltip = "")
        {
            CheckButton toggle = new()
            {
                Text = text,
                ButtonPressed = read(_pending),
                TooltipText = tooltip,
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            BaseButton.ToggledEventHandler handler = pressed =>
            {
                write(_pending, pressed);
                Modified?.Invoke();
            };

            toggle.Toggled += handler;
            _toggles.Add((toggle, read, handler));
            _list.AddChild(toggle);
        }

        private void AddSlider(string text, string tooltip = "")
        {
            HBoxContainer hBox = new()
            {
                TooltipText = tooltip,
            };
            HSlider slider = new()
            {
                SizeFlagsHorizontal = SizeFlags.ShrinkEnd | SizeFlags.Expand,
                CustomMinimumSize = new Godot.Vector2(200, 0)
            };
            Label label = new()
            {
                Text = $"  {text}",
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            hBox.AddChild(label);
            hBox.AddChild(slider);
            _list.AddChild(hBox);
        }

        private void RefreshToggles()
        {
            foreach ((CheckButton button, Func<SettingsValues, bool> read, _) in _toggles)
            {
                button.SetPressedNoSignal(read(_pending));
            }
        }
    }
}