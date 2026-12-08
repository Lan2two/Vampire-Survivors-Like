namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    public partial class InventoryManager : Node
    {
        [Export] public Array<Strategy> UpgradesQueue { get; private set; } = new();
        [Export] public WeaponController WeaponController { get; private set; }
        [Export] public PackedScene WorldItemScene { get; private set; }
        [Export] public Array<ItemData> Slots { get; private set; } = new();
        [Export] public int MaxSlots { get; private set; } = 8;

        public Array<Strategy> Upgrades = new();

        public Node WeaponInstance;
        public WeaponBase CurrentWeapon;

        public bool AddItem(ItemData itemData)
        {
            if (itemData == null)
            {
                return false;
            }

            if (itemData is WeaponBase weapon)
            {
                SwapWeapon(weapon);
                return true;
            }

            if (itemData is Strategy strategy)
            {
                foreach (Strategy leaf in UpgradeManager.FlattenStrategy(strategy))
                {
                    Strategy instance = (Strategy)leaf.Duplicate();
                    UpgradesQueue.Add(instance);
                    UpgradeManager.Instance.RegisterUpgrade(instance);
                }
                Upgrades.Add(strategy);
                UpgradeManager.InvokeUpgrades(strategy);
                return true;
            }

            if (Slots.Count >= MaxSlots)
            {
                GD.Print("Inventory full, cannot pick up: " + itemData.ItemName);
                return false;
            }

            Slots.Add(itemData);
            return true;
        }

        public void SwapWeapon(WeaponBase newWeapon)
        {
            if (newWeapon == null)
            {
                return;
            }

            if (CurrentWeapon != null)
            {
                DropCurrentWeapon();
            }

            EquipWeapon(newWeapon);
        }

        public void EquipWeapon(WeaponBase weapon)
        {
            if (weapon == null)
            {
                return;
            }

            if (weapon.WeaponVisualScene == null)
            {
                GD.PrintErr($"Weapon '{weapon.ItemName}' is missing a WeaponVisualScene.");
                return;
            }

            if (WeaponController == null || WeaponController.Handposition == null)
            {
                GD.PrintErr("InventoryManager is missing weaponController or handposition.");
                return;
            }

            WeaponInstance = weapon.WeaponVisualScene.Instantiate();
            WeaponController.Handposition.AddChild(WeaponInstance);
            WeaponController.Weapon = WeaponInstance as IWeapon;

            if (WeaponInstance is IWeaponConfigurable configurableWeapon)
            {
                configurableWeapon.Configure(weapon);
            }

            CurrentWeapon = weapon;
            GD.Print("Equipped: " + weapon.ItemName);
        }

        public void DropCurrentWeapon()
        {
            if (CurrentWeapon == null)
            {
                return;
            }

            WeaponBase droppedWeapon = CurrentWeapon;

            if (IsInstanceValid(WeaponInstance) &&
                WeaponInstance is IUpgradable { CurrentConfig: WeaponBase upgradedWeapon })
            {
                droppedWeapon = upgradedWeapon;
            }

            SpawnWorldItem(droppedWeapon);

            if (IsInstanceValid(WeaponInstance))
            {
                WeaponInstance.QueueFree();
            }

            WeaponInstance = null;
            if (WeaponController != null)
            {
                WeaponController.Weapon = null;
            }
            CurrentWeapon = null;
        }

        public void DropWeapon()
        {
            DropCurrentWeapon();
        }

        public void DropItem(ItemData itemData)
        {
            if (itemData == null || !Slots.Contains(itemData))
            {
                return;
            }

            Slots.Remove(itemData);
            SpawnWorldItem(itemData);
        }

        private void SpawnWorldItem(ItemData itemData)
        {
            if (WorldItemScene == null)
            {
                GD.PrintErr("InventoryManager.WorldItemScene not assigned; cannot drop item.");
                return;
            }

            Node worldItemNode = WorldItemScene.Instantiate();
            if (worldItemNode is WorldItem worldItem)
            {
                worldItem.ItemData = itemData;
            }

            Node spawnParent = GetTree().CurrentScene ?? GetTree().Root;
            spawnParent.AddChild(worldItemNode);

            Player player = this.GetPlayer();
            if (worldItemNode is Node2D node2D && IsInstanceValid(player))
            {
                Vector2 dropOffset = new Vector2(12, 0).Rotated((float)GD.RandRange(0.0, Mathf.Tau));
                node2D.GlobalPosition = player.GlobalPosition + dropOffset;
            }
        }
    }
}
