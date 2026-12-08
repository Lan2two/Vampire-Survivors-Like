namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class PlayerDefenseStrategy : Strategy
    {
        [Export] private float UpgradeDefense { get; set; } = 10f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public PlayerDefenseStrategy()
        {
            UpgradeType = UpgradeType.Player;
            ItemName = "Iron Skin";
            ItemDescription = "More Defense";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is PlayerStatsData stats)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    stats.DefensePercent += UpgradeDefense;
                }
                else
                {
                    stats.DefenseAdditive += UpgradeDefense;
                }
            }
        }
    }
}
