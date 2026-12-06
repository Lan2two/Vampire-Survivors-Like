namespace SurvivorsGame
{
    using Godot;

    public partial class MapButton : TextureButton
    {
        [Export] public PackedScene packedScene { get; private set; }
        private AnimationPlayer _optionAnimations;
        private Panel Border;

        public override void _Ready()
        {
            _optionAnimations = GetNodeOrNull<AnimationPlayer>("%Menus");
            Border = GetNodeOrNull<Panel>("Panel");
            SetProcess(false);
            Pressed += OnPressed;
            MouseEntered += OnMouseEntered;
            MouseExited += OnMouseExited;
        }

        private void OnPressed()
        {
            _optionAnimations.PlayBackwards("game");
            SceneLoader.Instance.LoadScene(packedScene.ResourcePath, true);
        }

        private void OnMouseEntered()
        {
            Border.Visible = true;
        }

        private void OnMouseExited()
        {
            Border.Visible = false;
        }
    }
}