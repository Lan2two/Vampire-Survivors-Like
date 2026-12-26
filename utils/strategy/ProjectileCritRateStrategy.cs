namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileCritRateStrategy : Strategy
    {
        [Export] float CritRate { get; set; } = 5;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileCritRateStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Luck of The Draw";
            ItemDescription = "Increase Projectile Crit Rate";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData data) return;
            if (CalculationMode == UpgradeCalculationMode.Additive)
            {
                data.CritRateAdditive += CritRate;
                return;
            }
            data.CritRatePercent += CritRate;
        }
    }
}
