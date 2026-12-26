namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    [GlobalClass]
    public partial class ProjectileShootPointStrategy : Strategy
    {
        [Export] Array<float> ShootPoints { get; set; } = new();

        public ProjectileShootPointStrategy()
        {
            Tag = UpgradeTag.Gun;
            ItemName = "Extra Barrels";
            ItemDescription = "Fires from additional angles";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            Resource config = upgradable.CurrentConfig;
            if (config is not ProjectileData data) return;
            data.ExtraShootPoints.AddRange(ShootPoints);
        }
    }
}