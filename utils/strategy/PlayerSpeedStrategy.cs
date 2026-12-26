namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class PlayerSpeedStrategy : Strategy
    {
        [Export] private float Speed { get; set; } = 5f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;


        public PlayerSpeedStrategy()
        {
            Tag = UpgradeTag.Player;
            ItemName = "Agility";
            ItemDescription = "More speed";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not PlayerStatsData data) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                data.MoveSpeedPercent += Speed;
                return;
            }
            data.MoveSpeedAdditive += Speed;
        }
    }
}
