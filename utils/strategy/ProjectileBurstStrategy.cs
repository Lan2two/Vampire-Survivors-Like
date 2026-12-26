namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileBurstStrategy : Strategy
    {
        [Export] private int BurstAmount { get; set; } = 3;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileBurstStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Burst shots";
            ItemDescription = "Projectile bursts";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData data) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                data.BurstPercent += BurstAmount;
                return;
            }
            data.BurstAdditive += BurstAmount;
        }
    }
}
