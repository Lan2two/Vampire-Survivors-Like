namespace SurvivorsGame
{
    using Godot;

#if !GODOT_WEB
    [Tool]
#endif
    [GlobalClass]
    public partial class CarouselMenuContainer : Node2D
    {
        public static CarouselMenuContainer CurrentFocused { get; private set; }

        [Export] public bool IsHorizontal { get; private set; } = false;
        [Export] public float Spacing { get; private set; } = 50.0f;
        [Export] public bool WraparoundEnabled { get; private set; } = false;
        [Export] public float Radius { get; private set; } = 300.0f;
        [Export] public float WraparoundWidth { get; private set; } = 100.0f;
        [Export(PropertyHint.Range, "0.1,5.0,0.1")] public float OpacityStrength { get; set; } = 1.0f;
        [Export(PropertyHint.Range, "0.1,3.0,0.05")] public float SelectedScale { get; set; } = 1.0f;
        [Export(PropertyHint.Range, "0.1,3.0,0.05")] public float UnselectedScale { get; set; } = 0.8f;
        [Export(PropertyHint.Range, "0.1,5.0,0.1")] public float ScaleStrength { get; set; } = 1.0f;
        [Export(PropertyHint.Range, "0.0,1.0,0.05")] public float ScaleMin { get; set; } = 0.5f;
        [Export] public float SmoothingSpeed { get; set; } = 10.0f;

        [Export]
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (PositionOffsetNode != null && PositionOffsetNode.GetChildCount() > 0)
                {
                    _selectedIndex = Mathf.Clamp(value, 0, PositionOffsetNode.GetChildCount() - 1);
                }
                else
                {
                    _selectedIndex = Mathf.Max(0, value);
                }
            }
        }
        private int _selectedIndex = 0;

        [Export] public bool FollowButtonFocus { get; private set; } = true;
        [Export] public bool FollowMouseHover { get; private set; } = true;
        [Export] public bool UseMouseWheel { get; private set; } = true;

        // Focus Controls
        [Export] public bool StartFocused { get; private set; } = false;
        [Export] public bool FocusOnHover { get; private set; } = true;

        [Export] public Control PositionOffsetNode { get; private set; }

        public bool IsFocused => ReferenceEquals(CurrentFocused, this);

        private bool _ignoreMouseHover = false;
        private Vector2 _lastMousePos = Vector2.Zero;

        public override void _Ready()
        {
            if (!Engine.IsEditorHint())
            {
                _lastMousePos = GetViewport().GetMousePosition();
                if (StartFocused || !GodotObject.IsInstanceValid(CurrentFocused))
                {
                    SetFocused();
                }
            }
        }

        public override void _ExitTree()
        {
            if (ReferenceEquals(CurrentFocused, this))
            {
                CurrentFocused = null;
            }
        }

        public void SetFocused()
        {
            if (ReferenceEquals(CurrentFocused, this)) return;

            CarouselMenuContainer previous = CurrentFocused;
            CurrentFocused = this;

            ResetMouseHoverSuppression();

            if (IsInstanceValid(previous))
            {
                previous.ClearChildFocus();
            }

            UpdateFocusAndStyles();
        }

        public void ClearChildFocus()
        {
            if (PositionOffsetNode == null) return;
            foreach (Node child in PositionOffsetNode.GetChildren())
            {
                if (child is Control ctrl && ctrl.HasFocus())
                {
                    ctrl.ReleaseFocus();
                }
            }
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            if (PositionOffsetNode == null || PositionOffsetNode.GetChildCount() == 0) return;

            if (!IsFocused) return;

            if (UseMouseWheel && @event is InputEventMouseButton mouseButton && mouseButton.Pressed)
            {
                if (mouseButton.ButtonIndex == MouseButton.WheelUp)
                {
                    ScrollTo(SelectedIndex - 1);
                    GetViewport().SetInputAsHandled();
                }
                else if (mouseButton.ButtonIndex == MouseButton.WheelDown)
                {
                    ScrollTo(SelectedIndex + 1);
                    GetViewport().SetInputAsHandled();
                }
            }
        }

        private void ScrollTo(int newIndex)
        {
            if (!IsFocused) SetFocused();
            _ignoreMouseHover = true;
            SelectedIndex = newIndex;
            UpdateFocusAndStyles();
        }

        public void ResetMouseHoverSuppression()
        {
            _ignoreMouseHover = false;
            _lastMousePos = GetViewport().GetMousePosition();
        }

        private void UpdateFocusAndStyles()
        {
            if (!IsFocused || PositionOffsetNode == null) return;

            int count = PositionOffsetNode.GetChildCount();
            if (SelectedIndex < 0 || SelectedIndex >= count) return;

            for (int i = 0; i < count; i++)
            {
                if (PositionOffsetNode.GetChild(i) is Control ctrl)
                {
                    if (i == SelectedIndex)
                    {
                        ctrl.FocusMode = Control.FocusModeEnum.All;
                        ctrl.GrabFocus();
                        ctrl.QueueRedraw();
                    }
                    else if (ctrl.HasFocus())
                    {
                        ctrl.ReleaseFocus();
                    }
                }
            }
        }

        public override void _Process(double delta)
        {
            if (PositionOffsetNode == null) return;

            int count = PositionOffsetNode.GetChildCount();
            if (count == 0) return;

            SelectedIndex = Mathf.Clamp(SelectedIndex, 0, count - 1);
            float dt = (float)delta;

            if (!Engine.IsEditorHint())
            {
                FollowInput(count);
            }

            if (WraparoundEnabled)
            {
                LayoutWraparound(count, dt);
            }
            else
            {
                LayoutLinear(count, dt);
            }

            if (Engine.IsEditorHint())
            {
                QueueRedraw();
            }
        }

        private void FollowInput(int count)
        {
            Vector2 currentMousePos = GetViewport().GetMousePosition();
            if (currentMousePos.DistanceTo(_lastMousePos) > 5.0f)
            {
                _ignoreMouseHover = false;
                _lastMousePos = currentMousePos;
            }

            if (FollowButtonFocus)
            {
                for (int i = 0; i < count; i++)
                {
                    if (PositionOffsetNode.GetChild(i) is Control control && control.HasFocus())
                    {
                        if (!IsFocused) SetFocused();
                        if (SelectedIndex != i)
                        {
                            SelectedIndex = i;
                            _ignoreMouseHover = true;
                        }
                        break;
                    }
                }
            }

            if (FollowMouseHover && !_ignoreMouseHover)
            {
                for (int i = 0; i < count; i++)
                {
                    if (PositionOffsetNode.GetChild(i) is Control control && control.GetGlobalRect().HasPoint(control.GetGlobalMousePosition()))
                    {
                        if (!IsFocused && FocusOnHover)
                        {
                            SetFocused();
                        }

                        if (IsFocused && SelectedIndex != i)
                        {
                            SelectedIndex = i;
                            UpdateFocusAndStyles();
                        }
                        break;
                    }
                }
            }
        }

        private void LayoutWraparound(int count, float dt)
        {
            for (int i = 0; i < count; i++)
            {
                if (PositionOffsetNode.GetChild(i) is not Control child) continue;

                Vector2 target = CarouselLayout.WraparoundTarget(i, SelectedIndex, count, IsHorizontal, Radius, WraparoundWidth, child.Size);
                child.Position = child.Position.Lerp(target, SmoothingSpeed * dt);
                CarouselLayout.ApplyVisuals(child, i, SelectedIndex, SelectedScale, UnselectedScale, ScaleStrength, ScaleMin, OpacityStrength, SmoothingSpeed, dt);
            }

            PositionOffsetNode.Position = PositionOffsetNode.Position.Lerp(Vector2.Zero, SmoothingSpeed * dt);
        }

        private void LayoutLinear(int count, float dt)
        {
            float offset = 0.0f;
            for (int i = 0; i < count; i++)
            {
                if (PositionOffsetNode.GetChild(i) is not Control child) continue;

                child.Position = CarouselLayout.LinearTarget(IsHorizontal, Spacing, child.Size, ref offset);
                CarouselLayout.ApplyVisuals(child, i, SelectedIndex, SelectedScale, UnselectedScale, ScaleStrength, ScaleMin, OpacityStrength, SmoothingSpeed, dt);
            }

            if (PositionOffsetNode.GetChild(SelectedIndex) is Control selectedChild)
            {
                Vector2 target = CarouselLayout.CenteringOffset(IsHorizontal, selectedChild);
                PositionOffsetNode.Position = PositionOffsetNode.Position.Lerp(target, SmoothingSpeed * dt);
            }
        }

        public void MoveUp()
        {
            if (PositionOffsetNode == null) return;
            ScrollTo(SelectedIndex - 1);
        }
        public void MoveDown()
        {
            if (PositionOffsetNode == null) return;
            ScrollTo(SelectedIndex + 1);
        }
        public void MoveLeft() => MoveUp();
        public void MoveRight() => MoveDown();
    }
}