namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileRangeStrategy : Strategy
    {
        [Export] private float UpgradeRange { get; set; } = 25f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileRangeStrategy()
        {
            UpgradeType = UpgradeType.Gun;
            ItemName = "Sharpshooter";
            ItemDescription = "Projectile travels farther";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is ProjectileData bulletData)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    bulletData.MaxTravelDistancePercent += UpgradeRange;
                }
                else
                {
                    bulletData.MaxTravelDistanceAdditive += UpgradeRange;
                }
            }
        }
    }
}
