namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectilePierceStrategy : Strategy
    {
        [Export] int Pierce { get; set; } = 1;

        public ProjectilePierceStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Piercing Rounds";
            ItemDescription = "Projectile pierces";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData data) return;
            data.PierceCountAdditive += Pierce;
        }
    }
}
