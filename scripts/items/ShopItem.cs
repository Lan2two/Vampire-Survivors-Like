namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Threading.Tasks;


    public partial class ShopItem : Control
    {
        [Export] public int Cost { get; private set; } = 10;
        [Export] public Strategy Strategy { get; private set; }
        public event Action<ShopItem> ShowDetail;
        private bool _hovering = false;
        public TextureRect TextureRect;
        private Label _priceLabel;
        private Panel _panel;
        private Color _defaultColor = new Color(0x1a1a1a99);
        private Color _hoverColor = new Color(0x00000099);
        private Color _clickColor = new Color(0xa1a1a199);

        public override void _Ready()
        {
            TextureRect = GetNodeOrNull<TextureRect>("%TextureRect");
            _priceLabel = GetNodeOrNull<Label>("Panel/Panel/TextureRect/Label");
            _panel = GetNodeOrNull<Panel>("Panel");
            if (TextureRect == null)
            {
                GD.Print("Texture not found");
            }
            _priceLabel.Text = $"{Cost}";
            if (Strategy == null)
            {
                GD.PrintErr("Strategy unset in ShopItem");
            }
            if (Strategy.ItemIcon != null)
            {
                TextureRect.Texture = Strategy.ItemIcon;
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
                    OnClickAsync();
                    ShowDetail?.Invoke(this);
                }
            }
        }

        private async void OnClickAsync()
        {
            _panel.SelfModulate = _clickColor;
            await Task.Delay(50);
            if (_panel.SelfModulate == _clickColor)
            {
                _panel.SelfModulate = _hoverColor;
            }
        }

        private void OnMouseEntered()
        {
            _panel.SelfModulate = _hoverColor;
        }

        private void OnMouseExited()
        {
            _panel.SelfModulate = _defaultColor;
        }

    }
}