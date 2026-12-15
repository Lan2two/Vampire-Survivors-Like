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
            UpgradeType = UpgradeType.Gun;
            ItemName = "Burst shots";
            ItemDescription = "Projectile bursts";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is ProjectileData damageable)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    damageable.BurstPercent += BurstAmount;
                }
                else
                {
                    damageable.BurstAdditive += BurstAmount;
                }
            }
        }
    }
}
