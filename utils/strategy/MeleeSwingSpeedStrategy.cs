namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class MeleeSwingSpeedStrategy : Strategy
    {
        [Export] private float UpgradeSwingSpeed { get; set; } = 1f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public MeleeSwingSpeedStrategy()
        {
            UpgradeType = UpgradeType.Melee;
            ItemName = "Fast Attacks";
            ItemDescription = "Melee swings faster";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is ProjectileData meleeWeapon)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    meleeWeapon.AttackSpeedPercent += UpgradeSwingSpeed;
                }
                else
                {
                    meleeWeapon.AttackSpeedAdditive += UpgradeSwingSpeed;
                }
            }
        }
    }
}
