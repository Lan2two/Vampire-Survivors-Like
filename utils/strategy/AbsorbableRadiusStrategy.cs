namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class AbsorbableRadiusStrategy : Strategy
    {
        [Export] private float UpgradeRadius { get; set; } = 100f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public AbsorbableRadiusStrategy()
        {
            UpgradeType = UpgradeType.Absorbable;
            ItemName = "Magnet";
            ItemDescription = "Increases range of pickup";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is AbsorbableData data)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    data.RadiusPercent += UpgradeRadius;
                }
                else
                {
                    data.RadiusAdditive += UpgradeRadius;
                }
            }
        }
    }
}
