namespace SurvivorsGame
{
    using Godot;

    public partial class WeaponController : Node2D
    {
        [Export] private StateMachine StateMachine { get; set; }
        [Export] private UpgradeManager UpgradeManager { get; set; }
        [Export] private InventoryManager InventoryManager { get; set; }
        public Marker2D Handposition;
        public IWeapon Weapon;

        public override void _Ready()
        {
            Handposition = GetNode<Marker2D>("HandPosition");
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
                InventoryManager.DropWeapon();
            }
        }

        private void TryForAttack()
        {
            if (Weapon == null)
            {
                return;
            }
            Weapon.Use();
        }

        private void AimRotationCursor()
        {
            Vector2 mousePosition = GetGlobalMousePosition();
            Handposition.LookAt(mousePosition);
        }
    }
}
