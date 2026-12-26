namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileCritDamageStrategy : Strategy
    {
        [Export] private float CritDamage { get; set; } = 5f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileCritDamageStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Crit Damage";
            ItemDescription = "Increase Projectile Crit Damage";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData data) return;
            if (CalculationMode == UpgradeCalculationMode.Additive)
            {
                data.CritDamageAdditive += CritDamage;
                return;
            }
            data.CritDamagePercent += CritDamage;
        }
    }
}
