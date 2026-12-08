namespace SurvivorsGame
{
    using System;
    using Godot;

    public partial class EventBus
    {
        public static event Action<StatusEffect> InflictStatusEvent;
        public static event Action WorldSlashEvent;
        public static event Action PlayerUpgrade;
        public static event Action MeleeUpgrade;
        public static event Action GunUpgrade;
        public static event Action KnivesUpgrade;
        public static event Action AbsorbableUpgrade;
        public static event Action ShopUpgrade;

        private static readonly bool PrintInvocation = false;

        public static void InvokeInflictStatus(StatusEffect status)
        {
            InflictStatusEvent?.Invoke(status);
            GD.Print("Global status infliction event invoked");
        }

        public static void InvokeSlash()
        {
            WorldSlashEvent?.Invoke();
            GD.Print("World Slash event invoked");
        }

        public static void InvokeUpgrades(Strategy strategy)
        {
            if (strategy == null)
            {
                return;
            }
            string print = "";
            UpgradeType type = strategy.UpgradeType;
            switch (type)
            {
                case UpgradeType.Player:
                    PlayerUpgrade?.Invoke();
                    print = "Player upgrades invoked";
                    break;
                case UpgradeType.Melee:
                    MeleeUpgrade?.Invoke();
                    print = "Melee upgrades invoked";
                    break;
                case UpgradeType.Gun:
                    GunUpgrade?.Invoke();
                    print = "Gun upgrades invoked";
                    break;
                case UpgradeType.Knives:
                    KnivesUpgrade?.Invoke();
                    print = "Knives upgrades invoked";
                    break;
                case UpgradeType.Absorbable:
                    AbsorbableUpgrade?.Invoke();
                    print = "Absorbable upgrades invoked";
                    break;
                case UpgradeType.Shop:
                    ShopUpgrade?.Invoke();
                    print = "Shop upgrades invoked";
                    break;
                default:
                    break;
            }
            if (PrintInvocation)
                GD.Print(print);
        }
    }
}