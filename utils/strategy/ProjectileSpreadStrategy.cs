namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileSpreadStrategy : Strategy
    {
        [Export] private float AddSpread { get; set; } = .3f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileSpreadStrategy()
        {
            UpgradeType = UpgradeType.Gun;
            ItemName = "Inaccuracy";
            ItemDescription = "Projectile Spread";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is ProjectileData bulletData)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    bulletData.SpreadPercent += AddSpread;
                }
                else
                {
                    bulletData.SpreadAdditive += AddSpread;
                }
            }
        }
    }
}
