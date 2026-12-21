namespace SurvivorsGame
{
    using System.Linq;
    using Godot;

    [GlobalClass]
    public partial class EvolutionRecipe : Resource
    {
        [ExportGroup("Requirements")]
        [Export] public Strategy BaseUpgrade { get; set; }
        [Export(PropertyHint.Range, "0,10,1")] public int BaseStacksRequired { get; set; }
        [Export] public Strategy Catalyst { get; set; }
        [Export] public int CatalystStacksRequired { get; set; } = 1;

        [ExportGroup("Result")]
        [Export] public Strategy Result { get; set; }

        public bool IsAvailable(InventoryManager inventory)
        {
            if (inventory == null || BaseUpgrade == null || Result == null) return false;

            if (CountOwned(inventory, Result) > 0) return false;

            int baseNeeded = BaseStacksRequired > 0 ? BaseStacksRequired : BaseUpgrade.MaxStackSize;
            if (CountOwned(inventory, BaseUpgrade) < baseNeeded) return false;

            return Catalyst == null || CountOwned(inventory, Catalyst) >= CatalystStacksRequired;
        }

        public static int CountOwned(InventoryManager inventory, Strategy upgrade)
        {
            return inventory.Upgrades.Count(owned => IsSame(owned, upgrade));
        }

        private static bool IsSame(Strategy a, Strategy b)
        {
            if (a == null || b == null) return false;
            if (ReferenceEquals(a, b)) return true;

            string fileA = a.ResourceFile;
            string fileB = b.ResourceFile;
            if (!string.IsNullOrEmpty(fileA) && fileA == fileB) return true;

            return !string.IsNullOrEmpty(a.ItemName) && a.ItemName == b.ItemName && a.GetType() == b.GetType();
        }
    }
}