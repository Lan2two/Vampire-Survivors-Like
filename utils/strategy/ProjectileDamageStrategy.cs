namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class ProjectileDamageStrategy : Strategy
    {
        [Export] private float Damage { get; set; } = 5f;
        [Export] public UpgradeCalculationMode CalculationMode { get; private set; } = UpgradeCalculationMode.Additive;

        public ProjectileDamageStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Better bullets";
            ItemDescription = "Projectile deals more damage";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData data) return;
            if (CalculationMode == UpgradeCalculationMode.Percentage)
            {
                data.DamagePercent += Damage;
                return;
            }
            data.DamageAdditive += Damage;
        }
    }
}
