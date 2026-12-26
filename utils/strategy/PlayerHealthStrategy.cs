namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class PlayerHealthStrategy : Strategy
    {
        [Export] private float Health { get; set; } = 10f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public PlayerHealthStrategy()
        {
            Tag = UpgradeTag.Player;
            ItemName = "Big Boi";
            ItemDescription = "More Hp";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not PlayerStatsData data) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                data.MaxHealthPercent += Health;
                return;
            }
            data.MaxHealthAdditive += Health;


        }
    }
}
