namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileAddStatusStrategy : Strategy
    {
        [Export] StatusEffect effect { get; set; }

        public ProjectileAddStatusStrategy()
        {
            upgradeType = UpgradeType.Gun;
            ItemName = "Bouncy Rounds";
            ItemDescription = "Adds +1 to the amount of times bullets may bounce";
            MaxStackSize = 1;
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.currentConfig;
            if (config is ProjectileData damageable)
            {
                damageable.Statuses.Add(effect);
            }
        }
    }
}
