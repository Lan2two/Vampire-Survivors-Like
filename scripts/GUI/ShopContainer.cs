namespace SurvivorsGame
{
    using Godot;
    public partial class ShopContainer : SubMenuContainer
    {
        private GridContainer _gridContainer;
        private Label _costLabel;
        private Label _nameLabel;
        private RichTextLabel _desciptionLabel;
        private TextureRect _textureRect;
        private Panel _itemDisplay;
        private Button _upgradeButton;
        private Button _refundButton;
        private ShopItem _currentItem;
        private ChecksContainer _checksContainer;
        private GameSaveData _gameSaveData;
        private UpgradeSaveData _upgradeSaveData;
        public override void _Ready()
        {
            base._Ready();
            _gridContainer = GetNodeOrNull<GridContainer>("%GridContainer");
            _costLabel = GetNodeOrNull<Label>("%Label");
            _nameLabel = GetNodeOrNull<Label>("%ItemName");
            _desciptionLabel = GetNodeOrNull<RichTextLabel>("%ItemDescriptionLabel");
            _textureRect = GetNodeOrNull<TextureRect>("%TextureRect");
            _itemDisplay = GetNodeOrNull<Panel>("%ItemDisplay");
            _upgradeButton = GetNodeOrNull<Button>("%UpgradeButton");
            _refundButton = GetNodeOrNull<Button>("%RefundButton");
            _checksContainer = GetNodeOrNull<ChecksContainer>("%ChecksContainer");

            _upgradeSaveData = SaveSystem.Load<UpgradeSaveData>();

            foreach (ShopItem item in _gridContainer.GetChildren())
            {
                item.ShowDetail += ShowDetail;
            }
            _upgradeButton.Pressed += OnUpgrade;
            _refundButton.Pressed += OnRefund;
        }

        private void ShowDetail(ShopItem item)
        {
            _currentItem = item;
            _itemDisplay.Visible = true;
            _costLabel.Text = $"{item.Cost}";
            _textureRect.Texture = item.TextureRect.Texture;
            _desciptionLabel.Text = item.Strategy.GetDescription();
            _nameLabel.Text = item.Strategy.ItemName;
            _checksContainer.AddChecks(item.Strategy.MaxStackSize);
            _upgradeSaveData.PurchasedUpgrades.TryGetValue(item.Strategy.ResourceFile, out int purchasedCount);
            for (int i = 0; i < purchasedCount; i++)
            {
                _checksContainer.ToggleBox(i);
            }
        }

        private void OnUpgrade()
        {
            if (_currentItem == null || _currentItem.Strategy == null)
            {
                GD.PrintErr("Upgrade failed: Current item or strategy is null.");
                return;
            }

            _gameSaveData = SaveSystem.Load<GameSaveData>();

            if (_gameSaveData.Coins < _currentItem.Cost)
            {
                GD.Print("Not enough coins");
                return;
            }

            _upgradeSaveData = SaveSystem.Load<UpgradeSaveData>();
            string upgradeKey = _currentItem.Strategy.ResourceFile;
            GD.Print($"path: {upgradeKey}");
            _upgradeSaveData.PurchasedUpgrades.TryGetValue(upgradeKey, out int currentCount);

            if (currentCount >= _currentItem.Strategy.MaxStackSize)
            {
                GD.Print("Max Stacks");
                return;
            }

            int newCount = currentCount + 1;
            _upgradeSaveData.PurchasedUpgrades[upgradeKey] = newCount;
            _checksContainer.ToggleBox(newCount - 1);

            _gameSaveData.Coins -= _currentItem.Cost;

            SaveSystem.Save(_gameSaveData);
            SaveSystem.Save(_upgradeSaveData);
        }


        private void OnRefund()
        {
            if (_currentItem == null || _currentItem.Strategy == null)
            {
                GD.PrintErr("Refund failed: Current item or strategy is null.");
                return;
            }
            _gameSaveData = SaveSystem.Load<GameSaveData>();
            _upgradeSaveData = SaveSystem.Load<UpgradeSaveData>();
            string upgradeKey = _currentItem.Strategy.ResourceFile;
            GD.Print($"path: {upgradeKey}");
            _upgradeSaveData.PurchasedUpgrades.TryGetValue(upgradeKey, out int currentCount);
            if (currentCount <= 0)
            {
                GD.Print("No Stacks");
                return;
            }
            _gameSaveData.Coins += _currentItem.Cost * currentCount;

            _upgradeSaveData.PurchasedUpgrades[upgradeKey] = 0;
            _checksContainer.ToggleAllBoxes(false);

            SaveSystem.Save(_gameSaveData);
            SaveSystem.Save(_upgradeSaveData);
        }

    }
}