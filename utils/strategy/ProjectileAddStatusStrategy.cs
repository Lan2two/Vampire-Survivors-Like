namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileAddStatusStrategy : Strategy
    {
        [Export] StatusEffect Effect { get; set; }

        public ProjectileAddStatusStrategy()
        {
            UpgradeType = UpgradeType.Gun;
            ItemName = "Bouncy Rounds";
            ItemDescription = "Adds +1 to the amount of times bullets may bounce";
            MaxStackSize = 1;
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is ProjectileData damageable)
            {
                damageable.Statuses.Add(Effect);
            }
        }
    }
}
