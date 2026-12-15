namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileCritDamageStrategy : Strategy
    {
        [Export] float UpgradeCritDamage { get; set; } = 5f;

        public ProjectileCritDamageStrategy()
        {
            UpgradeType = UpgradeType.Gun;
            ItemName = "Crit Damage";
            ItemDescription = "Increase Projectile Crit Damage";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is ProjectileData damageable)
            {
                damageable.CritDamageAdditive += UpgradeCritDamage;
            }
        }
    }
}
