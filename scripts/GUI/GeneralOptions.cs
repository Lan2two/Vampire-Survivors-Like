namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Collections.Generic;

    public partial class GeneralOptions : Control
    {
        public event Action Modified;

        private VBoxContainer _list;
        private SettingsValues _pending;

        private readonly List<(CheckButton button, Func<SettingsValues, bool> read, BaseButton.ToggledEventHandler handler)> _toggles = new();
        private readonly List<(HSlider slider, Label valueLabel, Func<SettingsValues, float> read, Func<float, string> format, Godot.Range.ValueChangedEventHandler handler)> _sliders = new();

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
            AddSlider("Camera Zoom", v => v.Zoom, (v, value) => v.Zoom = value, v => $"{v:0.#}%", "Controls how far the camera is to the player");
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

            foreach ((HSlider slider, _, _, _, Godot.Range.ValueChangedEventHandler handler) in _sliders)
            {
                if (IsInstanceValid(slider))
                {
                    slider.ValueChanged -= handler;
                }
            }
            _sliders.Clear();
        }

        public bool Save()
        {
            return GameSettings.Apply(_pending);
        }

        public void Revert()
        {
            _pending = GameSettings.Current?.Clone() ?? GameSettings.Defaults();
            RefreshControls();
        }

        public void ResetToDefaults()
        {
            _pending = GameSettings.Defaults();
            RefreshControls();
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

        private void AddSlider(string text, Func<SettingsValues, float> read, Action<SettingsValues, float> write, Func<float, string> format = null, string tooltip = "")
        {
            format ??= val => $"{val:0.##}";
            float initalValue = read(_pending);

            HBoxContainer hBox = new()
            {
                TooltipText = tooltip,
            };
            Label label = new()
            {
                Text = $"  {text}",
                SizeFlagsHorizontal = SizeFlags.ExpandFill,
                VerticalAlignment = VerticalAlignment.Center
            };
            HSlider slider = new()
            {
                SizeFlagsHorizontal = SizeFlags.ShrinkEnd | SizeFlags.Expand,
                Value = initalValue,
                CustomMinimumSize = new Vector2(200, 0),

            };
            Label valueLabel = new()
            {
                Text = format(initalValue),
                CustomMinimumSize = new Vector2(48, 0),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };

            Godot.Range.ValueChangedEventHandler handler = rawValue =>
            {
                float val = (float)rawValue;
                write(_pending, val);
                valueLabel.Text = format(val);
                Modified?.Invoke();
            };

            slider.ValueChanged += handler;
            _sliders.Add((slider, valueLabel, read, format, handler));

            hBox.AddChild(label);
            hBox.AddChild(slider);
            hBox.AddChild(valueLabel);
            _list.AddChild(hBox);
        }

        private void RefreshControls()
        {
            foreach ((CheckButton button, Func<SettingsValues, bool> read, _) in _toggles)
            {
                if (IsInstanceValid(button))
                {
                    button.SetPressedNoSignal(read(_pending));
                }
            }

            foreach ((HSlider slider, Label valueLabel, Func<SettingsValues, float> read, Func<float, string> format, _) in _sliders)
            {
                float val = read(_pending);
                if (IsInstanceValid(slider))
                {
                    slider.SetValueNoSignal(val);
                }
                if (IsInstanceValid(valueLabel))
                {
                    valueLabel.Text = format(val);
                }
            }
        }
    }
}