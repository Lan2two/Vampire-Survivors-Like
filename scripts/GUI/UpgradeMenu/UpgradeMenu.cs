namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;
    using System.Collections.Generic;

    public partial class UpgradeMenu : Control, IUpgradable
    {
        private const int MaxUpgradeButtons = 5;

        [ExportGroup("Loot Table")]
        [Export] private Array<Strategy> CommonTable { get; set; } = new();
        [Export] private Array<Strategy> RareTable { get; set; } = new();
        [Export] private Array<Strategy> EpicTable { get; set; } = new();
        [Export] private Array<Strategy> LegendaryTable { get; set; } = new();

        [Export] private float CommonWeight { get; set; } = 75;
        [Export] private float RareWeight { get; set; } = 15;
        [Export] private float EpicWeight { get; set; } = 5;
        [Export] private float LegendaryWeight { get; set; } = 0.5f;

        [ExportGroup("Evolutions")]
        [Export] private Array<EvolutionRecipe> EvolutionRecipes { get; set; } = new();

        [ExportGroup("Settings")]
        [Export] public int StartingRerolls { get; set; } = 0;
        [Export(PropertyHint.Range, "0, 5, 1")] public int StartingButtons { get; set; } = 3;

        [ExportGroup("Scenes")]
        [Export] private XpBar XpBar { get; set; }
        [Export] private PackedScene Button { get; set; }

        private readonly List<CustomButton> _buttons = new();
        private List<UpgradeChoice> _choices = new();

        private UpgradeRoller _roller;
        private InventoryManager _inventory;
        private HBoxContainer _upgradeButtonsContainer;
        private Button _rerollButton;
        private Button _skipButton;
        private bool _gameactive = true;
        private Tween _popTween;

        private int _rerollsLeft;
        private int _rerollsMax;

        public Resource CurrentConfig { get; set; }
        public IReadOnlyList<UpgradeTag> UpgradeTags { get; }
        public int AdditionalRerolls;

        private InventoryManager Inventory => _inventory ??= this.GetPlayer().InventoryManager;

        public override void _Ready()
        {
            _upgradeButtonsContainer = GetNodeOrNull<HBoxContainer>("UpgradeButtonContainer");
            _rerollButton = GetNodeOrNull<Button>("UpgradeMenuContainer/RerollButton");
            _skipButton = GetNodeOrNull<Button>("UpgradeMenuContainer/SkipButton");

            if (XpBar == null || _upgradeButtonsContainer == null || _rerollButton == null || _skipButton == null)
            {
                GD.PrintErr("Missing critical node references in UpgradeMenu.");
                return;
            }

            _roller = new UpgradeRoller(
                CommonTable, RareTable, EpicTable, LegendaryTable,
                CommonWeight, RareWeight, EpicWeight, LegendaryWeight,
                EvolutionRecipes);

            _rerollButton.Pressed += RerollButton;
            _skipButton.Pressed += SkipButton;
            GameScene.GameOverEvent += OnGameOver;
            XpBar.LevelUpEvent += DisplayUpgrades;
            EventBus.ShopUpgrade += OnUpgrade;

            SetReroll();
            for (int i = 0; i < StartingButtons; i++)
            {
                AddButton();
            }
        }

        public override void _ExitTree()
        {
            if (_rerollButton != null) _rerollButton.Pressed -= RerollButton;
            if (_skipButton != null) _skipButton.Pressed -= SkipButton;
            GameScene.GameOverEvent -= OnGameOver;
            if (XpBar != null) XpBar.LevelUpEvent -= DisplayUpgrades;
            EventBus.ShopUpgrade -= OnUpgrade;
            UnbindButtonEvents();
        }

        private void OnGameOver()
        {
            _gameactive = false;
            Hide();
        }

        public void OnUpgrade()
        {
            AdditionalRerolls = 0;
            UpgradeManager.Instance.ApplyUpgrades(this, UpgradeTag.Shop);
        }

        public void AddButton()
        {
            if (_buttons.Count >= MaxUpgradeButtons)
            {
                GD.Print("Max Buttons reached");
                return;
            }

            CustomButton buttonInstance = Button.Instantiate<CustomButton>();
            if (buttonInstance == null)
            {
                GD.PrintErr("Button instance is not of type CustomButton");
                return;
            }

            buttonInstance.Visible = true;
            _upgradeButtonsContainer.AddChild(buttonInstance);
            _buttons.Add(buttonInstance);
            buttonInstance.Material = buttonInstance.Material?.Duplicate() as Material;

            buttonInstance.CustomButtonPressed += ButtonPressed;
            buttonInstance.CustomButtonHovered += OnHover;
            buttonInstance.MouseExited += ResetScale;
        }

        private void UnbindButtonEvents()
        {
            foreach (CustomButton btn in _buttons)
            {
                if (IsInstanceValid(btn))
                {
                    btn.CustomButtonPressed -= ButtonPressed;
                    btn.CustomButtonHovered -= OnHover;
                    btn.MouseExited -= ResetScale;
                }
            }
        }

        private void ButtonPressed(CustomButton btn)
        {
            int buttonIndex = _buttons.IndexOf(btn);
            if (buttonIndex < 0 || buttonIndex >= _choices.Count || _choices[buttonIndex] == null)
            {
                GD.PrintErr($"No upgrade is assigned to button index: {buttonIndex}");
                return;
            }

            AddUpgrade(_choices[buttonIndex]);
            this.PopTween(ref _popTween, false);
            GetTree().Paused = false;
        }
        private void DisplayUpgrades()
        {
            if (!_gameactive) return;

            if (_buttons.Count < StartingButtons)
            {
                AddButton();
            }

            SetReroll();
            RandUpgrade();
            this.PopTween(ref _popTween);

            if (_rerollsMax > 0)
            {
                _rerollButton.Visible = true;
            }
            GetTree().Paused = true;
        }

        public void RandUpgrade()
        {
            if (_roller == null) return;

            _choices = _roller.Roll(_buttons.Count, Inventory);

            for (int i = 0; i < _buttons.Count; i++)
            {
                CustomButton btn = _buttons[i];
                btn.GrabFocus();
                btn.ReleaseFocus();
                ShowChoice(btn, _choices[i]);
            }
        }

        private static void ShowChoice(CustomButton btn, UpgradeChoice choice)
        {
            if (choice == null)
            {
                btn.Visible = false;
                return;
            }

            btn.Visible = true;
            btn.SetShader(Colors.Black, choice.Rarity.BorderColor(), 0.1f, true);

            Strategy strategy = choice.Strategy;
            btn.Icon = strategy.ItemIcon;
            btn.Text = choice.IsEvolution
                ? $"{strategy.ItemName}\n{strategy.GetDescription()}"
                : $"{strategy.ItemName}\n{strategy.GetDescription()}\n{strategy.Count}/{strategy.MaxStackSize}";
        }

        private void AddUpgrade(UpgradeChoice choice)
        {
            Strategy chosenUpgrade = choice.Strategy;

            if (choice.IsEvolution)
            {
                Inventory?.AddItem(chosenUpgrade);
                return;
            }

            chosenUpgrade.Count++;
            Inventory?.AddItem(chosenUpgrade);

            if (chosenUpgrade.Count >= chosenUpgrade.MaxStackSize)
            {
                _roller.RemoveFromTable(choice);
            }
        }

        private void SetReroll()
        {
            _rerollsMax = StartingRerolls + AdditionalRerolls;
            _rerollsLeft = _rerollsMax;
            UpdateRerollText();
        }

        private void RerollButton()
        {
            if (_rerollsLeft <= 0) return;

            RandUpgrade();
            _rerollsLeft--;
            UpdateRerollText();
        }

        private void UpdateRerollText()
        {
            if (_rerollButton != null)
            {
                _rerollButton.Text = $"Reroll {_rerollsLeft}/{_rerollsMax}";
            }
        }

        private void SkipButton()
        {
            this.PopTween(ref _popTween, false);
            GetTree().Paused = false;
        }
        private void OnHover(CustomButton btn)
        {
            btn.AnimateButtonScale(new Vector2(1.1f, 1.1f));
            foreach (CustomButton child in _buttons)
            {
                if (child == btn) continue;
                child.AnimateButtonScale(new Vector2(0.95f, 0.95f));
            }
        }
        private void ResetScale()
        {
            foreach (CustomButton child in _buttons)
            {
                child.AnimateButtonScale(new Vector2(1f, 1f));
            }
        }
    }
}