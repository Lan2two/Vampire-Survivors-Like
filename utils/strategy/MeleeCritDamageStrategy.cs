namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class MeleeCritDamageStrategy : Strategy
    {
        [Export] float UpgradeCritDamage { get; set; } = 20f;

        public MeleeCritDamageStrategy()
        {
            UpgradeType = UpgradeType.Melee;
            ItemName = "Melee Crit Damage";
            ItemDescription = "Increase Melee Crit Damage";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is MeleeWeaponBase damageable)
            {
                damageable.CritDamageAdditive += UpgradeCritDamage;
            }
        }
    }
}
