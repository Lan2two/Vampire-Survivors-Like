namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Threading.Tasks;


    public partial class ShopItem : Control
    {
        [Export] public int cost { get; private set; } = 10;
        [Export] public Strategy strategy { get; private set; }
        public event Action<ShopItem> ShowDetail;
        private bool hovering = false;
        public TextureRect textureRect;
        private Label _priceLabel;
        private Panel _panel;
        private Color defaultColor = new Color(0x1a1a1a99);
        private Color hoverColor = new Color(0x00000099);
        private Color clickColor = new Color(0xa1a1a199);

        public override void _Ready()
        {
            textureRect = GetNodeOrNull<TextureRect>("%TextureRect");
            _priceLabel = GetNodeOrNull<Label>("Panel/Panel/TextureRect/Label");
            _panel = GetNodeOrNull<Panel>("Panel");
            if (textureRect == null)
            {
                GD.Print("Texture not found");
            }
            _priceLabel.Text = $"{cost}";
            if (strategy == null)
            {
                GD.PrintErr("Strategy unset in ShopItem");
            }
            if (strategy.ItemIcon != null)
            {
                textureRect.Texture = strategy.ItemIcon;
            }
            MouseEntered += OnMouseEntered;
            MouseExited += OnMouseExited;
        }

        public override void _GuiInput(InputEvent @event)
        {
            if (@event is InputEventMouseButton mouseEvent)
            {
                if (mouseEvent.ButtonIndex == MouseButton.Left && mouseEvent.Pressed)
                {
                    OnClick();
                    ShowDetail?.Invoke(this);
                }
            }
        }

        private async void OnClick()
        {
            _panel.SelfModulate = clickColor;
            await Task.Delay(50);
            if (_panel.SelfModulate == clickColor)
            {
                _panel.SelfModulate = hoverColor;
            }
        }

        private void OnMouseEntered()
        {
            _panel.SelfModulate = hoverColor;
        }

        private void OnMouseExited()
        {
            _panel.SelfModulate = defaultColor;
        }

    }
}