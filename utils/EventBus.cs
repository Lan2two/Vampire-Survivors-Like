namespace SurvivorsGame
{
    using System;
    using System.Diagnostics;

    using Godot;

    public partial class EventBus
    {
        public static event Action<StatusEffect> InflictStatusEvent;
        public static event Action WorldSlashEvent;
        public static event Action<float> ShakeCameraEvent;
        public static event Action PlayerUpgrade;
        public static event Action MeleeUpgrade;
        public static event Action GunUpgrade;
        public static event Action KnivesUpgrade;
        public static event Action AbsorbableUpgrade;
        public static event Action ShopUpgrade;
        public static event Action EntityDamaged;
        public static event Action EntityDied;
        public static event Action LootDropped;
        public static event Action LevelUp;

        [Conditional("DEBUG")]
        private static void Log(string message) => GD.Print(message);

        public static void InvokeInflictStatus(StatusEffect status)
        {
            InflictStatusEvent?.Invoke(status);
            Log("Global status infliction event invoked");
        }

        public static void InvokeCameraShake(float trauma)
        {
            ShakeCameraEvent?.Invoke(trauma);
            Log("Camera Shake event invoked");
        }

        public static void InvokeSlash()
        {
            WorldSlashEvent?.Invoke();
            Log("World Slash event invoked");
        }

        public static void InvokeEntityDamage()
        {
            EntityDamaged?.Invoke();
            Log("Entity Damage event invoked");
        }

        public static void InvokeEntityDeath()
        {
            EntityDied?.Invoke();
            Log("Entity Death event invoked");
        }

        public static void InvokeLootDropped()
        {
            LootDropped?.Invoke();
            Log("Loot Drop event invoked");
        }

        public static void InvokeLevelUp()
        {
            LevelUp?.Invoke();
            Log("Level Up event invoked");
        }

        public static void InvokeUpgrades(Strategy strategy)
        {
            if (strategy == null)
            {
                return;
            }

            UpgradeType type = strategy.UpgradeType;
            switch (type)
            {
                case UpgradeType.Player:
                    PlayerUpgrade?.Invoke();
                    Log("Player upgrades invoked");
                    break;
                case UpgradeType.Melee:
                    MeleeUpgrade?.Invoke();
                    Log("Melee upgrades invoked");
                    break;
                case UpgradeType.Gun:
                    GunUpgrade?.Invoke();
                    Log("Gun upgrades invoked");
                    break;
                case UpgradeType.Knives:
                    KnivesUpgrade?.Invoke();
                    Log("Knives upgrades invoked");
                    break;
                case UpgradeType.Absorbable:
                    AbsorbableUpgrade?.Invoke();
                    Log("Absorbable upgrades invoked");
                    break;
                case UpgradeType.Shop:
                    ShopUpgrade?.Invoke();
                    Log("Shop upgrades invoked");
                    break;
                default:
                    break;
            }
        }
    }
}