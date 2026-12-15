namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileDamageStrategy : Strategy
    {
        [Export] private float UpgradeDamage { get; set; } = 5f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileDamageStrategy()
        {
            UpgradeType = UpgradeType.Gun;
            ItemName = "Better bullets";
            ItemDescription = "Projectile deals more damage";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is ProjectileData damageable)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    damageable.DamagePercent += UpgradeDamage;
                }
                else
                {
                    damageable.DamageAdditive += UpgradeDamage;
                }
            }
        }
    }
}
