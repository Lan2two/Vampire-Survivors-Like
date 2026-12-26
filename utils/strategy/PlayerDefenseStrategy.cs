namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class PlayerDefenseStrategy : Strategy
    {
        [Export] private float Defense { get; set; } = 10f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public PlayerDefenseStrategy()
        {
            Tag = UpgradeTag.Player;
            ItemName = "Iron Skin";
            ItemDescription = "More Defense";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not PlayerStatsData data) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                data.DefensePercent += Defense;
                return;
            }
            data.DefenseAdditive += Defense;
        }
    }
}
