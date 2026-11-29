namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    public partial class UpgradeManager : Node
    {
        private const int CompositeDepth = 10;
        public static UpgradeManager Instance { get; private set; }
        public InventoryManager inventoryManager;
        private Array<Strategy> ShopStrategies = new();
        private Array<Strategy> Strategies => [.. inventoryManager.UpgradesQueue, .. ShopStrategies];

        public override void _Ready()
        {
            Instance = this;
            CallDeferred(MethodName.CallUpgrades);
        }

        public void ApplyUpgrades(IUpgradable upgradable, UpgradeType targetType)
        {
            var currentStrategies = Strategies;
            foreach (Strategy strategy in currentStrategies)
            {
                if (ApplyStrategy(strategy, upgradable, targetType, 0) && strategy.OneShot)
                {
                    ShopStrategies.Remove(strategy);
                    inventoryManager.UpgradesQueue.Remove(strategy);
                }
            }
        }

        public static void InvokeUpgrades(Strategy strategy)
        {
            if (strategy is IEventUpgrade eventUpgrade)
            {
                eventUpgrade.ApplyUpgrade();
            }
            if (strategy is CompositeStrategy composite)
            {
                foreach (Strategy child in composite.Children)
                {
                    EventBus.InvokeUpgrades(child);
                }
            }
            else
            {
                EventBus.InvokeUpgrades(strategy);
            }
        }

        private bool ApplyStrategy(
            Strategy strategy,
            IUpgradable upgradable,
            UpgradeType targetType,
            int depth)
        {
            if (strategy == null)
            {
                return false;
            }
            if (strategy is CompositeStrategy composite)
            {
                return ApplyComposite(composite, upgradable, targetType, depth);
            }
            if (strategy.upgradeType != targetType)
            {
                return false;
            }

            strategy.ApplyUpgrade(upgradable);
            return true;
        }

        private bool ApplyComposite(
            CompositeStrategy composite,
            IUpgradable upgradable,
            UpgradeType targetType,
            int depth)
        {
            if (depth >= CompositeDepth)
            {
                GD.PrintErr($"{composite.ItemName} is nested too deeply");
                return false;
            }

            bool anyApplied = false;
            foreach (Strategy child in composite.Children)
            {
                if (ApplyStrategy(child, upgradable, targetType, depth + 1))
                {
                    anyApplied = true;
                }
            }
            return anyApplied;
        }

        private void CallUpgrades()
        {
            System.Collections.Generic.List<Strategy> loadedStrategies = new();

            foreach (System.Collections.Generic.KeyValuePair<string, int> pair in SaveSystem.Load<UpgradeSaveData>().PurchasedUpgrades)
            {
                if (pair.Value == 0) continue;
                for (int i = 0; i < pair.Value; i++)
                {
                    Strategy strategy = ResourceLoader.Load<Strategy>(pair.Key);
                    if (strategy == null)
                    {
                        GD.PrintErr($"Failed to load saved upgrade: {pair.Key}");
                        continue;
                    }
                    ShopStrategies.Add(strategy);
                    loadedStrategies.Add(strategy);
                }
            }

            foreach (Strategy strategy in loadedStrategies)
            {
                InvokeUpgrades(strategy);
            }
        }
    }
}
