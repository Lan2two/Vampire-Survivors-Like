namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileBounceStrategy : Strategy
    {
        [Export] private int BounceCount { get; set; } = 1;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileBounceStrategy()
        {
            UpgradeType = UpgradeType.Gun;
            ItemName = "Bouncy Rounds";
            ItemDescription = "Adds +1 to the amount of times bullets may bounce";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is ProjectileData damageable)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    damageable.BouncePercent += BounceCount;
                }
                else
                {
                    damageable.BounceAdditive += BounceCount;
                }
            }
        }
    }
}
