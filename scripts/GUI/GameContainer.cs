namespace SurvivorsGame
{
    using Godot;

    public partial class GameContainer : SubMenuContainer
    {
        private CarouselMenuContainer mapSelect;
        private Button leftButton;
        private Button rightButton;
        public override void _Ready()
        {
            base._Ready();
            mapSelect = GetNodeOrNull<CarouselMenuContainer>("%MapSelectCarousel");
            leftButton = GetNodeOrNull<Button>("%LeftButton");
            rightButton = GetNodeOrNull<Button>("%RightButton");

            leftButton.Pressed += LeftButton;
            rightButton.Pressed += RightButton;
        }

        private void LeftButton()
        {
            mapSelect.MoveLeft();
        }

        private void RightButton()
        {
            mapSelect.MoveRight();
        }
    }
}