namespace SurvivorsGame
{
    using System.Collections.Generic;
    using Godot;

    public partial class UpgradeManager : Node
    {
        private const int CompositeDepth = 10;
        public static UpgradeManager Instance { get; private set; }
        public InventoryManager InventoryManager;

        private readonly Dictionary<UpgradeTag, List<Strategy>> _strategiesByType = new();
        public override void _Ready()
        {
            Instance = this;
            CallDeferred(MethodName.CallUpgrades);
        }

        public override void _ExitTree()
        {
            if (Instance == this) Instance = null;
        }


        public void RegisterUpgrade(Strategy strategy)
        {
            if (strategy == null) return;

            foreach (Strategy leaf in FlattenStrategy(strategy))
            {
                if (!_strategiesByType.TryGetValue(leaf.Tag, out List<Strategy> list))
                {
                    list = new List<Strategy>();
                    _strategiesByType[leaf.Tag] = list;
                }
                list.Add(leaf);
            }
        }

        public void UnregisterUpgrade(Strategy strategy)
        {
            if (strategy == null) return;

            foreach (Strategy leaf in FlattenStrategy(strategy))
            {
                if (_strategiesByType.TryGetValue(leaf.Tag, out List<Strategy> list))
                {
                    list.Remove(leaf);
                }
            }
        }

        public void ApplyUpgrades(IUpgradable upgradable)
        {
            IReadOnlyList<UpgradeTag> types = upgradable?.UpgradeTags;
            if (types == null) return;

            for (int i = 0; i < types.Count; i++)
            {
                bool duplicate = false;
                for (int j = 0; j < i; j++)
                {
                    if (types[j] == types[i])
                    {
                        duplicate = true;
                        break;
                    }
                }

                if (!duplicate) ApplyUpgrades(upgradable, types[i]);
            }
        }

        public void ApplyUpgrades(IUpgradable upgradable, UpgradeTag targetType)
        {
            if (!_strategiesByType.TryGetValue(targetType, out List<Strategy> strategies)) return;

            for (int i = strategies.Count - 1; i >= 0; i--)
            {
                Strategy strategy = strategies[i];
                if (ApplyStrategy(strategy, upgradable, targetType) && strategy.OneShot)
                {
                    strategies.RemoveAt(i);
                    InventoryManager?.UpgradesQueue?.Remove(strategy);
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
                HashSet<UpgradeTag> invokedTypes = new();
                foreach (Strategy leaf in FlattenStrategy(composite))
                {
                    if (leaf is IEventUpgrade eventUpgrade)
                    {
                        eventUpgrade.ApplyUpgrade();
                    }

                    if (invokedTypes.Add(leaf.Tag))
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
            UpgradeTag targetType)
        {
            if (strategy == null || strategy.Tag != targetType)
            {
                return false;
            }

            strategy.ApplyUpgrade(upgradable);
            return true;
        }

        private void CallUpgrades()
        {
            List<Strategy> loadedStrategies = new();

            foreach (KeyValuePair<string, int> pair in SaveFile.Load<UpgradeSaveData>().PurchasedUpgrades)
            {
                if (pair.Value <= 0) continue;

                Strategy strategy = ResourceLoader.Load<Strategy>(pair.Key);
                if (strategy == null)
                {
                    GD.PrintErr($"Failed to load saved upgrade: {pair.Key}");
                    continue;
                }

                for (int i = 0; i < pair.Value; i++)
                {
                    RegisterUpgrade(strategy);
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
