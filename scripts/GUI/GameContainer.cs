namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    public partial class GameContainer : SubMenuContainer
    {
        [Export] private Array<int> GameMinutes { get; set; } = new Array<int> { 30, 20 };
        private CarouselMenuContainer _mapSelect;
        private CarouselMenuContainer _gameDuration;
        private Control _gameDurationOffset;
        private Button _leftButton;
        private Button _rightButton;
        private Button _durationLeftButton;
        private Button _durationRightButton;

        private int _durationIndex = 0;
        public static int GameDurationSeconds { get; private set; }

        public override void _Ready()
        {
            base._Ready();
            _mapSelect = GetNodeOrNull<CarouselMenuContainer>("%MapSelectCarousel");
            _gameDuration = GetNodeOrNull<CarouselMenuContainer>("%GameDurationSelect");
            _gameDurationOffset = GetNodeOrNull<Control>("%GameDurationOffset");
            _leftButton = GetNodeOrNull<Button>("%LeftButton");
            _rightButton = GetNodeOrNull<Button>("%RightButton");
            _durationLeftButton = GetNodeOrNull<Button>("%DurationLeftButton");
            _durationRightButton = GetNodeOrNull<Button>("%DurationRightButton");

            if (_leftButton == null)
            {
                GD.PrintErr("Map Left Button not found");
                return;
            }
            if (_rightButton == null)
            {
                GD.PrintErr("Map Right Button not found");
                return;
            }
            if (_durationLeftButton == null)
            {
                GD.PrintErr("Duration Left Button not found");
                return;
            }
            if (_durationRightButton == null)
            {
                GD.PrintErr("Duration Right Button not found");
                return;
            }

            SetupDurationLabels();
            UpdateGameDuration();

            _leftButton.Pressed += OnMapLeftPressed;
            _rightButton.Pressed += OnMapRightPressed;
            _durationLeftButton.Pressed += DurationLeftButton;
            _durationRightButton.Pressed += DurationRightButton;
        }

        public override void _ExitTree()
        {
            base._ExitTree();
            if (_leftButton != null)
            {
                _leftButton.Pressed -= OnMapLeftPressed;
            }

            if (_rightButton != null)
            {
                _rightButton.Pressed -= OnMapRightPressed;
            }

            if (_durationLeftButton != null)
            {
                _durationLeftButton.Pressed -= DurationLeftButton;
            }

            if (_durationRightButton != null)
            {
                _durationRightButton.Pressed -= DurationRightButton;
            }
        }


        private void SetupDurationLabels()
        {
            _durationIndex = 0;

            if (_gameDurationOffset == null || GameMinutes == null || GameMinutes.Count == 0) return;

            Font customFont = GD.Load<Font>("res://assets/at01.ttf");

            for (int i = 0; i < GameMinutes.Count; i++)
            {
                Label labelInstance = new Label
                {
                    Text = $"{GameMinutes[i]}:00",
                    Size = new Vector2(176.0f, 102.0f),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                if (customFont != null)
                {
                    labelInstance.AddThemeFontOverride("font", customFont);
                }

                labelInstance.AddThemeFontSizeOverride("font_size", 128);
                labelInstance.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());

                _gameDurationOffset.AddChild(labelInstance);
            }
        }

        private void UpdateGameDuration()
        {
            GameDurationSeconds = GameMinutes[_durationIndex] * 60;
        }

        private void OnMapLeftPressed() => _mapSelect?.MoveLeft();

        private void OnMapRightPressed() => _mapSelect?.MoveRight();

        private void DurationLeftButton()
        {
            if (GameMinutes == null || GameMinutes.Count == 0) return;

            _durationIndex = Mathf.Clamp(_durationIndex - 1, 0, GameMinutes.Count - 1);
            UpdateGameDuration();
            _gameDuration?.MoveLeft();
        }

        private void DurationRightButton()
        {
            if (GameMinutes == null || GameMinutes.Count == 0) return;

            _durationIndex = Mathf.Clamp(_durationIndex + 1, 0, GameMinutes.Count - 1);
            UpdateGameDuration();
            _gameDuration?.MoveRight();
        }
    }
}