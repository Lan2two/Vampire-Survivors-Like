namespace SurvivorsGame
{
    using Godot;
    using System;

    [GlobalClass]
    public partial class UpgradeBinding : Resource
    {
        [Export] public UpgradeType Type { get; set; }

        public void Subscribe(Action callback)
        {
            switch (Type)
            {
                case UpgradeType.None:
                    break;
                case UpgradeType.Gun:
                    EventBus.GunUpgrade += callback;
                    break;
                case UpgradeType.Knives:
                    EventBus.AbsorbableUpgrade += callback;
                    break;
                case UpgradeType.Melee:
                    EventBus.MeleeUpgrade += callback;
                    break;
            }
        }

        public void Unsubscribe(Action callback)
        {
            switch (Type)
            {
                case UpgradeType.None:
                    break;
                case UpgradeType.Gun:
                    EventBus.GunUpgrade -= callback;
                    break;
                case UpgradeType.Knives:
                    EventBus.AbsorbableUpgrade -= callback;
                    break;
                case UpgradeType.Melee:
                    EventBus.MeleeUpgrade -= callback;
                    break;
            }
        }
    }
}
