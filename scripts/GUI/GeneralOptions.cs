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

        public override void _Ready()
        {
            _pending = GameSettings.Current.Clone();

            ScrollContainer scroll = new()
            {
                HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled
            };
            AddChild(scroll);
            scroll.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            scroll.OffsetLeft = 8;
            scroll.OffsetRight = -8;
            scroll.OffsetTop = 31;
            scroll.OffsetBottom = 0;

            _list = new VBoxContainer
            {
                SizeFlagsHorizontal = SizeFlags.ExpandFill
            };
            _list.AddThemeConstantOverride("separation", 12);
            scroll.AddChild(_list);

            AddToggle("Auto Pause", v => v.AutoPause, (v, on) => v.AutoPause = on, "Pauses the game when it is out of focus.");
            AddToggle("Screen Shake", v => v.ScreenShake, (v, on) => v.ScreenShake = on, "Shake the camera when taking damage.");
            AddToggle("Damage Numbers", v => v.DamageNumbers, (v, on) => v.DamageNumbers = on, "Show damage numbers upon damage dealt or taken.");
            AddToggle("Fullscreen", v => v.FullScreen, (v, on) => v.FullScreen = on);
            AddToggle("VSync", v => v.Vsync, (v, on) => v.Vsync = on, "Syncs framerate to your monitor. Turn off to uncap framerate.");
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
                SizeFlagsHorizontal = SizeFlags.ShrinkBegin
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

        private void RefreshToggles()
        {
            foreach ((CheckButton button, Func<SettingsValues, bool> read, _) in _toggles)
            {
                button.SetPressedNoSignal(read(_pending));
            }
        }
    }
}