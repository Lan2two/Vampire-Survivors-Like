namespace SurvivorsGame
{
    using Godot;

    public partial class GameContainer : SubMenuContainer
    {
        private CarouselMenuContainer _mapSelect;
        private Button _leftButton;
        private Button _rightButton;
        public override void _Ready()
        {
            base._Ready();
            _mapSelect = GetNodeOrNull<CarouselMenuContainer>("%MapSelectCarousel");
            _leftButton = GetNodeOrNull<Button>("%LeftButton");
            _rightButton = GetNodeOrNull<Button>("%RightButton");

            _leftButton.Pressed += LeftButton;
            _rightButton.Pressed += RightButton;
        }

        private void LeftButton()
        {
            _mapSelect.MoveLeft();
        }

        private void RightButton()
        {
            _mapSelect.MoveRight();
        }
    }
}