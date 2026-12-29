namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileSpeedStrategy : Strategy
    {
        [Export] private float Speed { get; set; } = 25f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileSpeedStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Fast Shot";
            ItemDescription = "Projectile travels faster";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData bulletData) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                bulletData.SpeedPercent += Speed;
                return;
            }
            bulletData.SpeedAdditive += Speed;
        }
    }
}
