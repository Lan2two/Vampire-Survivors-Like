namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileDetectionRangeStrategy : Strategy
    {
        [Export] private float DetectionRange { get; set; } = 5f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Percentage;

        public ProjectileDetectionRangeStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Long Sight";
            ItemDescription = "Increases range of detection for this weapon";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData data) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                data.DetectionRangePercent += DetectionRange;
                return;
            }
            data.DetectionRangeAdditive += DetectionRange;
        }
    }
}
