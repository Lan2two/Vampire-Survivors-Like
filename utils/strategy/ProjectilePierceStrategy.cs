namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectilePierceStrategy : Strategy
    {
        [Export] int UpgradePierce { get; set; } = 1;

        public ProjectilePierceStrategy()
        {
            UpgradeType = UpgradeType.Gun;
            ItemName = "Piercing Rounds";
            ItemDescription = "Projectile pierces";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is ProjectileData bulletData)
            {

                bulletData.PierceCountAdditive += UpgradePierce;
            }
        }
    }
}
