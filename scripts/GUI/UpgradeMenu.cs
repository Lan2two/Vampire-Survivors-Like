namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;
    using System.Collections.Generic;

    public enum Rarity
    {
        Common,
        Rare,
        Epic,
        Legendary
    }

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

        private List<CustomButton> ActiveButtons { get; set; } = new();
        private List<UpgradeChoiceData> ActiveUpgrades { get; set; } = new();

        private InventoryManager _inventory;
        private HBoxContainer _upgradeButtonsContainer;
        private Button _rerollButton;
        private Button _skipButton;
        private int _rerollCount;
        public Resource CurrentConfig { get; set; }
        private bool _gameactive = true;
        private Tween _popTween;

        private int _currentButtons;

        public int AdditionalRerolls;
        private int _rerolls;

        private struct UpgradeChoiceData
        {
            public Rarity RarityType;
            public Strategy SelectedStrategy;
            public bool IsEvolution;
        }

        public override void _Ready()
        {
            Player player = this.GetPlayer();
            if (player != null)
            {
                _inventory = player.InventoryManager;
            }

            _upgradeButtonsContainer = GetNodeOrNull<HBoxContainer>("UpgradeButtonContainer");
            _rerollButton = GetNodeOrNull<Button>("UpgradeMenuContainer/RerollButton");
            _skipButton = GetNodeOrNull<Button>("UpgradeMenuContainer/SkipButton");

            if (XpBar == null || _upgradeButtonsContainer == null || _rerollButton == null || _skipButton == null)
            {
                GD.PrintErr("Missing critical node references in UpgradeMenu.");
                return;
            }

            _rerollButton.Pressed += RerollButton;
            _skipButton.Pressed += SkipButton;
            GameScene.GameOverEvent += OnGameOver;
            VisibilityChanged += SetReroll;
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
            VisibilityChanged -= SetReroll;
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
            UpgradeManager.Instance.ApplyUpgrades(this, UpgradeType.Shop);
        }

        public void AddButton()
        {
            if (ActiveButtons.Count >= MaxUpgradeButtons)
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

            _currentButtons++;
            buttonInstance.Visible = true;
            _upgradeButtonsContainer.AddChild(buttonInstance);
            ActiveButtons.Add(buttonInstance);
            buttonInstance.Material = buttonInstance.Material?.Duplicate() as Material;

            buttonInstance.CustomButtonPressed += ButtonPressed;
            buttonInstance.CustomButtonHovered += OnHover;
            buttonInstance.MouseExited += ResetScale;
        }

        private void UnbindButtonEvents()
        {
            foreach (CustomButton btn in ActiveButtons)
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
            int buttonIndex = ActiveButtons.IndexOf(btn);
            if (buttonIndex >= 0 && buttonIndex < ActiveUpgrades.Count)
            {
                AddUpgrade(buttonIndex);
                this.PopTween(ref _popTween, false);
                GetTree().Paused = false;
            }
            else
            {
                GD.PrintErr($"No upgrade is assigned to button index: {buttonIndex}");
            }
        }
        private void DisplayUpgrades()
        {
            if (!_gameactive) return;

            if (_currentButtons < StartingButtons)
            {
                AddButton();
            }

            RandUpgrade();

            this.PopTween(ref _popTween);

            if (_rerolls > 0)
            {
                _rerollButton.Visible = true;
            }
            GetTree().Paused = true;
        }

        public void RandUpgrade()
        {
            ActiveUpgrades.Clear();
            float totalWeight = CommonWeight + RareWeight + EpicWeight + LegendaryWeight;
            HashSet<Strategy> pickedThisRoll = new();

            List<EvolutionRecipe> readyEvolutions = new();
            foreach (EvolutionRecipe recipe in EvolutionRecipes)
            {
                if (recipe != null && recipe.IsAvailable(_inventory))
                {
                    readyEvolutions.Add(recipe);
                }
            }
            int nextEvolution = 0;

            for (int i = 0; i < ActiveButtons.Count; i++)
            {
                CustomButton btn = ActiveButtons[i];
                btn.GrabFocus();
                btn.ReleaseFocus();

                if (nextEvolution < readyEvolutions.Count && (ActiveButtons.Count == 1 || i < ActiveButtons.Count - 1))
                {
                    Strategy evolved = readyEvolutions[nextEvolution++].Result;
                    btn.SetShader(Colors.Black, Colors.Goldenrod, 0.1f, true);
                    btn.Visible = true;
                    ActiveUpgrades.Add(new UpgradeChoiceData
                    {
                        RarityType = Rarity.Legendary,
                        SelectedStrategy = evolved,
                        IsEvolution = true
                    });
                    btn.Icon = evolved.ItemIcon;
                    btn.Text = $"{evolved.ItemName}\n{evolved.GetDescription()}";
                    continue;
                }

                Array<Strategy> table;
                Rarity rarity = Rarity.Common;
                Strategy randStrategy = null;

                int attempts = 0;
                const int maxAttempts = 10;

                while (randStrategy == null && attempts < maxAttempts)
                {
                    ++attempts;
                    float randtable = (float)GD.RandRange(0f, totalWeight);
                    if (randtable <= LegendaryWeight)
                    {
                        table = LegendaryTable;
                        rarity = Rarity.Legendary;
                        btn.SetShader(Colors.Black, Colors.Goldenrod, .1f, true);
                    }
                    else if (randtable <= LegendaryWeight + EpicWeight)
                    {
                        table = EpicTable;
                        rarity = Rarity.Epic;
                        btn.SetShader(Colors.Black, Colors.WebPurple, .1f, true);
                    }
                    else if (randtable <= LegendaryWeight + EpicWeight + RareWeight)
                    {
                        table = RareTable;
                        rarity = Rarity.Rare;
                        btn.SetShader(Colors.Black, Colors.NavyBlue, .1f, true);
                    }
                    else
                    {
                        table = CommonTable;
                        rarity = Rarity.Common;
                        btn.SetShader(Colors.Black, Colors.DimGray, .1f, true);
                    }

                    if (table == null || table.Count == 0)
                    {
                        table = CommonTable;
                        rarity = Rarity.Common;
                        btn.SetShader(Colors.Black, Colors.DimGray, .1f, true);
                    }

                    if (table == null || table.Count == 0)
                        break;

                    int randIndex = GD.RandRange(0, table.Count - 1);
                    Strategy candidate = table[randIndex];

                    if (!pickedThisRoll.Contains(candidate))
                    {
                        randStrategy = candidate;
                        pickedThisRoll.Add(randStrategy);
                    }
                }

                if (randStrategy == null)
                {
                    table = CommonTable.Count > 0 ? CommonTable : RareTable.Count > 0 ? RareTable : EpicTable.Count > 0 ? EpicTable : LegendaryTable;
                    if (table != null && table.Count > 0)
                    {
                        randStrategy = table[GD.RandRange(0, table.Count - 1)];
                        rarity = table == CommonTable ? Rarity.Common : table == RareTable ? Rarity.Rare : table == EpicTable ? Rarity.Epic : Rarity.Legendary;
                    }
                }

                if (randStrategy == null)
                {
                    btn.Visible = false;
                    continue;
                }

                btn.Visible = true;

                UpgradeChoiceData choice = new UpgradeChoiceData
                {
                    RarityType = rarity,
                    SelectedStrategy = randStrategy
                };
                ActiveUpgrades.Add(choice);

                btn.Icon = randStrategy.ItemIcon;
                btn.Text = $"{randStrategy.ItemName}\n{randStrategy.GetDescription()}\n{randStrategy.Count}/{randStrategy.MaxStackSize}";
            }
        }

        private void AddUpgrade(int i)
        {
            if (i < 0 || i >= ActiveUpgrades.Count) return;

            Strategy chosenUpgrade = ActiveUpgrades[i].SelectedStrategy;

            if (ActiveUpgrades[i].IsEvolution)
            {
                _inventory?.AddItem(chosenUpgrade);
                return;
            }

            chosenUpgrade.Count++;

            if (_inventory != null)
            {
                _inventory.AddItem(chosenUpgrade);
            }

            if (chosenUpgrade.Count >= chosenUpgrade.MaxStackSize)
            {
                Array<Strategy> table = ActiveUpgrades[i].RarityType switch
                {
                    Rarity.Common => CommonTable,
                    Rarity.Rare => RareTable,
                    Rarity.Epic => EpicTable,
                    Rarity.Legendary => LegendaryTable,
                    _ => CommonTable
                };
                table.Remove(chosenUpgrade);
                GD.Print($"{chosenUpgrade.ItemName} has been maxed out and removed from loot pool.");
            }
        }
        private void SetReroll()
        {
            _rerolls = StartingRerolls + AdditionalRerolls;
            _rerollCount = _rerolls;
            if (_rerollButton != null)
            {
                _rerollButton.Text = $"Reroll {_rerollCount}/{_rerolls}";
            }
        }
        private void RerollButton()
        {
            if (_rerollCount <= 0) return;
            RandUpgrade();
            _rerollCount--;
            _rerollButton.Text = $"Reroll {_rerollCount}/{_rerolls}";
        }
        private void SkipButton()
        {
            this.PopTween(ref _popTween, false);
            GetTree().Paused = false;
        }
        private void OnHover(CustomButton btn)
        {
            btn.AnimateButtonScale(new Vector2(1.1f, 1.1f));
            foreach (CustomButton child in ActiveButtons)
            {
                if (child == btn) continue;
                child.AnimateButtonScale(new Vector2(0.95f, 0.95f));
            }
        }
        private void ResetScale()
        {
            foreach (CustomButton child in ActiveButtons)
            {
                child.AnimateButtonScale(new Vector2(1f, 1f));
            }
        }
    }
}