namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileFireRateStrategy : Strategy
    {
        [Export] private float FireRate { get; set; } = 5f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Percentage;

        public ProjectileFireRateStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Faster Shooting";
            ItemDescription = "The gun fires more often";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData data) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                data.ProjectileCooldownPercent -= FireRate;
                return;
            }
            data.ProjectileCooldownAdditive -= FireRate;

        }
    }
}
