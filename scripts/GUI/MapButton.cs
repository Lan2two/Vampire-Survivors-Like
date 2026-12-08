namespace SurvivorsGame
{
    using Godot;

    public partial class MapButton : TextureButton
    {
        [Export] public PackedScene PackedScene { get; private set; }
        private AnimationPlayer _optionAnimations;
        private Panel _border;

        public override void _Ready()
        {
            _optionAnimations = GetNodeOrNull<AnimationPlayer>("%Menus");
            _border = GetNodeOrNull<Panel>("Panel");
            SetProcess(false);
            Pressed += OnPressed;
            MouseEntered += OnMouseEntered;
            MouseExited += OnMouseExited;
        }

        private void OnPressed()
        {
            if (PackedScene == null) return;
            _optionAnimations.PlayBackwards("game");
            SceneLoader.Instance.LoadScene(PackedScene.ResourcePath, true);
        }

        private void OnMouseEntered()
        {
            _border.Visible = true;
        }

        private void OnMouseExited()
        {
            _border.Visible = false;
        }
    }
}