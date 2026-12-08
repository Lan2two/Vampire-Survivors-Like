namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class MeleeDamageStrategy : Strategy
    {
        [Export] private float UpgradeDamage { get; set; } = .2f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public MeleeDamageStrategy()
        {
            UpgradeType = UpgradeType.Melee;
            ItemName = "Biceps";
            ItemDescription = "Melee deals more damage";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is MeleeWeaponBase meleeWeapon)
            {
                if (CalculationMode == UpgradeCalculationMode.Percentage)
                {
                    meleeWeapon.DamagePercent += UpgradeDamage;
                }
                else
                {
                    meleeWeapon.DamageBase += UpgradeDamage;
                }
            }
        }
    }
}
