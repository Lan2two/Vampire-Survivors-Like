namespace SurvivorsGame
{
    using System.Collections;
    using System.Collections.Generic;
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
            Array<Strategy> currentStrategies = Strategies;
            foreach (Strategy strategy in currentStrategies)
            {
                if (ApplyStrategy(strategy, upgradable, targetType) && strategy.OneShot)
                {
                    ShopStrategies.Remove(strategy);
                    inventoryManager.UpgradesQueue.Remove(strategy);
                }
            }
        }

        public static void InvokeUpgrades(Strategy strategy)
        {
            if (strategy == null)
            {
                return;
            }

            if (strategy is CompositeStrategy composite)
            {
                HashSet<UpgradeType> invokedTypes = new();
                foreach (Strategy leaf in FlattenStrategy(composite))
                {
                    if (leaf is IEventUpgrade eventUpgrade)
                    {
                        eventUpgrade.ApplyUpgrade();
                    }

                    if (invokedTypes.Add(leaf.upgradeType))
                    {
                        EventBus.InvokeUpgrades(leaf);
                    }
                }
                return;
            }

            if (strategy is IEventUpgrade strategyEventUpgrade)
            {
                strategyEventUpgrade.ApplyUpgrade();
            }
            EventBus.InvokeUpgrades(strategy);
        }

        public static IEnumerable<Strategy> FlattenStrategy(Strategy strategy, int depth = 0)
        {
            if (strategy == null) yield break;

            if (strategy is CompositeStrategy composite)
            {
                if (depth >= CompositeDepth)
                {
                    GD.PrintErr($"{composite.ItemName} is nested too deeply");
                    yield break;
                }

                foreach (Strategy child in composite.Children)
                {
                    foreach (Strategy leaf in FlattenStrategy(child, depth + 1))
                    {
                        yield return leaf;
                    }
                }
            }
            else
            {
                yield return strategy;
            }
        }

        private bool ApplyStrategy(
            Strategy strategy,
            IUpgradable upgradable,
            UpgradeType targetType)
        {
            if (strategy == null || strategy.upgradeType != targetType)
            {
                return false;
            }

            strategy.ApplyUpgrade(upgradable);
            return true;
        }

        private void CallUpgrades()
        {
            List<Strategy> loadedStrategies = new();

            foreach (KeyValuePair<string, int> pair in SaveSystem.Load<UpgradeSaveData>().PurchasedUpgrades)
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

                    foreach (Strategy leaf in FlattenStrategy(strategy))
                    {
                        ShopStrategies.Add(leaf);
                    }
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
