namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileKnockbackStrategy : Strategy
    {
        [Export] private float Knockback { get; set; } = 10f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileKnockbackStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Heavier bullets";
            ItemDescription = "Projectile deals more knockback";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData data) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                data.KnockbackPercent += Knockback;
                return;
            }
            data.KnockbackAdditive += Knockback;
        }
    }
}
