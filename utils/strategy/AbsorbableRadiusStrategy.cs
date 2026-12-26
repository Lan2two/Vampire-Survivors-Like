namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class AbsorbableRadiusStrategy : Strategy
    {
        [Export] private float Radius { get; set; } = 100f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public AbsorbableRadiusStrategy()
        {
            Tag = UpgradeTag.Absorbable;
            ItemName = "Magnet";
            ItemDescription = "Increases range of pickup";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not AbsorbableData data) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                data.RadiusPercent += Radius;
                return;
            }
            data.RadiusAdditive += Radius;
        }
    }
}
