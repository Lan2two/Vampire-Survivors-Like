namespace SurvivorsGame
{
    using Godot;

    public partial class WeaponController : Node2D
    {
        [Export] StateMachine stateMachine { get; set; }
        [Export] UpgradeManager upgradeManager { get; set; }
        [Export] InventoryManager inventoryManager { get; set; }
        public Marker2D handposition;
        public IWeapon weapon;

        public override void _Ready()
        {
            handposition = GetNode<Marker2D>("HandPosition");
        }
        public override void _Process(double delta)
        {
            AimRotationCursor();
            if (Input.IsActionPressed("m1"))
            {
                TryForAttack();
            }
            if (Input.IsActionJustPressed("drop_weapon"))
            {
                inventoryManager.DropWeapon();
            }
        }

        private void TryForAttack()
        {
            if (weapon == null)
            {
                return;
            }
            weapon.Use();
        }

        private void AimRotationCursor()
        {
            Vector2 mousePosition = GetGlobalMousePosition();
            handposition.LookAt(mousePosition);
        }
    }
}
