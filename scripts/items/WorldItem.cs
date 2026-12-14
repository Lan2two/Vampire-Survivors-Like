namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class WorldItem : Node2D
    {
        [Export] public ItemData ItemData { get; set; }
        InteractableComponent _interactableComponent;
        Sprite2D _sprite2D;
        private bool _pickedUp;

        public override void _Ready()
        {
            _interactableComponent = GetNodeOrNull<InteractableComponent>("InteractableComponent");
            _sprite2D = GetNodeOrNull<Sprite2D>("Sprite2D");
            if (_interactableComponent == null)
            {
                GD.PrintErr("InteractableComponent not found in WorldItem");
                return;
            }
            if (_sprite2D == null)
            {
                GD.PrintErr("Sprite2D not found in WorldItem");
            }
            _interactableComponent.Interact += OnInteract;
            if (_sprite2D != null)
            {
                _sprite2D.Texture = ItemData.ItemIcon;
            }
            else
            {
                GD.PrintErr("Sprite2D not found in WorldItem");
            }
            string keyName = this.GetActionKeyName("interact");
            _interactableComponent.InteractName = $"Pick up {ItemData.ItemName} [{keyName}]";

        }

        public override void _ExitTree()
        {
            if (_interactableComponent != null)
            {
                _interactableComponent.Interact -= OnInteract;
            }
        }

        private void OnInteract()
        {
            if (_pickedUp)
            {
                return;
            }
            if (this.GetPlayer().InventoryManager.AddItem(ItemData))
            {
                _pickedUp = true;
                QueueFree();
            }
        }
    }
}
