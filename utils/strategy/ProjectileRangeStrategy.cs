namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileRangeStrategy : Strategy
    {
        [Export] private float Range { get; set; } = 25f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileRangeStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Sharpshooter";
            ItemDescription = "Projectile travels farther";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData bulletData) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                bulletData.MaxTravelDistancePercent += Range;
                return;
            }
            bulletData.MaxTravelDistanceAdditive += Range;

        }
    }
}
