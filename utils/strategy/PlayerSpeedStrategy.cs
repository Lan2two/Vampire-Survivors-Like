namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class PlayerSpeedStrategy : Strategy
    {
        [Export] private float UpgradeSpeed { get; set; } = 5f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;


        public PlayerSpeedStrategy()
        {
            UpgradeType = UpgradeType.Player;
            ItemName = "Agility";
            ItemDescription = "More speed";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is PlayerStatsData stats)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    stats.MoveSpeedPercent += UpgradeSpeed;
                }
                else
                {
                    stats.MoveSpeedAdditive += UpgradeSpeed;
                }
            }
        }
    }
}
