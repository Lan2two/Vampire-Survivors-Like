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
            UpgradeType = UpgradeType.Gun;
            ItemName = "Extra Barrels";
            ItemDescription = "Fires from additional angles";
        }

        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            if (upgradable.CurrentConfig is not ProjectileData data) return;

            data.ExtraShootPoints.AddRange(ShootPoints);
        }
    }
}