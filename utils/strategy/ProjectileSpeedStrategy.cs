namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileSpeedStrategy : Strategy
    {
        [Export] private float UpgradeSpeed { get; set; } = 25f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileSpeedStrategy()
        {
            UpgradeType = UpgradeType.Gun;
            ItemName = "Fast Shot";
            ItemDescription = "Projectile travels faster";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is ProjectileData bulletData)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    bulletData.SpeedPercent += UpgradeSpeed;
                }
                else
                {
                    bulletData.SpeedAdditive += UpgradeSpeed;
                }
            }
        }
    }
}
