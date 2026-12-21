namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileFireRateStrategy : Strategy
    {
        [Export] private float UpgradeCooldown { get; set; } = 5f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Percentage;

        public ProjectileFireRateStrategy()
        {
            UpgradeType = UpgradeType.Gun;
            ItemName = "Faster Shooting";
            ItemDescription = "The gun fires more often";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is ProjectileData bulletData)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    bulletData.ProjectileCooldownPercent -= UpgradeCooldown;
                }
                else
                {
                    bulletData.ProjectileCooldownAdditive -= UpgradeCooldown;
                }
            }
        }
    }
}
