namespace SurvivorsGame
{
    using System;

    public static class UpgradeEvents
    {
        public static void Subscribe(UpgradeType type, Action callback)
        {
            switch (type)
            {
                case UpgradeType.None:
                    break;
                case UpgradeType.Gun:
                    EventBus.GunUpgrade += callback;
                    break;
                case UpgradeType.Knives:
                    EventBus.KnivesUpgrade += callback;
                    break;
                case UpgradeType.Melee:
                    EventBus.MeleeUpgrade += callback;
                    break;
            }
        }

        public static void Unsubscribe(UpgradeType type, Action callback)
        {
            switch (type)
            {
                case UpgradeType.None:
                    break;
                case UpgradeType.Gun:
                    EventBus.GunUpgrade -= callback;
                    break;
                case UpgradeType.Knives:
                    EventBus.KnivesUpgrade -= callback;
                    break;
                case UpgradeType.Melee:
                    EventBus.MeleeUpgrade -= callback;
                    break;
            }
        }
    }
}
