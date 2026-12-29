namespace SurvivorsGame
{
    using System;

    public static class UpgradeEvents
    {
        public static void Subscribe(UpgradeTag type, Action callback)
        {
            switch (type)
            {
                case UpgradeTag.None:
                    break;
                case UpgradeTag.Projectile:
                    EventBus.ProjectileUpgrade += callback;
                    break;
                case UpgradeTag.Gun:
                    EventBus.GunUpgrade += callback;
                    break;
                case UpgradeTag.Knives:
                    EventBus.KnivesUpgrade += callback;
                    break;
                case UpgradeTag.Melee:
                    EventBus.MeleeUpgrade += callback;
                    break;
            }
        }

        public static void Unsubscribe(UpgradeTag type, Action callback)
        {
            switch (type)
            {
                case UpgradeTag.None:
                    break;
                case UpgradeTag.Projectile:
                    EventBus.ProjectileUpgrade -= callback;
                    break;
                case UpgradeTag.Gun:
                    EventBus.GunUpgrade -= callback;
                    break;
                case UpgradeTag.Knives:
                    EventBus.KnivesUpgrade -= callback;
                    break;
                case UpgradeTag.Melee:
                    EventBus.MeleeUpgrade -= callback;
                    break;
            }
        }
    }
}
