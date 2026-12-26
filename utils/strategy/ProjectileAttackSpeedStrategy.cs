namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileAttackSpeedStrategy : Strategy
    {
        [Export] private float AttackSpeed { get; set; } = 1f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileAttackSpeedStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Fast Attacks";
            ItemDescription = "Increases attack speed of projectiledata";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData data) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                data.AttackSpeedPercent += AttackSpeed;
                return;
            }
            data.AttackSpeedAdditive += AttackSpeed;


        }
    }
}
