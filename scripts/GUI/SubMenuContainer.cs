namespace SurvivorsGame
{
    using Godot;
    [GlobalClass]
    public partial class SubMenuContainer : Control
    {
        [Export] public string AnimName { get; protected set; }
        public Button BackButton;
        private AnimationPlayer _menuAnimation;
        private AnimationPlayer _optionAnimations;
        private CarouselMenuContainer _mainMenuContainer;
        public override void _Ready()
        {
            BackButton = GetNodeOrNull<Button>("BackButton");
            _menuAnimation = GetNodeOrNull<AnimationPlayer>("%MainMenu");
            _optionAnimations = GetNodeOrNull<AnimationPlayer>("%Menus");
            _mainMenuContainer = GetNode<CarouselMenuContainer>("%CarouselMenu");

            BackButton?.Pressed += OnBackButton;
        }

        public override void _ExitTree()
        {
            if (BackButton != null)
            {
                BackButton.Pressed -= OnBackButton;
            }
        }


        public virtual void OnBackButton()
        {
            GD.Print(AnimName);
            _mainMenuContainer.ResetMouseHoverSuppression();
            _optionAnimations.PlayBackwards(AnimName);
            _menuAnimation.Play("fade");
        }

    }
}