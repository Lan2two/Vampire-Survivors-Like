namespace SurvivorsGame
{
    using Godot;
    [GlobalClass]
    public partial class ShopUpgradesStrategy : Strategy
    {
        public ShopUpgradesStrategy()
        {
            UpgradeType = UpgradeType.Shop;
            ItemName = "More Buttons";
            ItemDescription = "Adds another choice upon upgrading";
            MaxStackSize = 2;
            OneShot = true;
        }
        public override void ApplyUpgrade(IUpgradable upgradable)
        {
            if (upgradable is UpgradeMenu menu)
            {
                Count++;
                menu.StartingButtons++;
            }
        }
    }
}