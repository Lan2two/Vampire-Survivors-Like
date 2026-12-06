namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class WorldItem : Node2D
    {
        [Export] public ItemData ItemData { get; set; }
        InteractableComponent interactableComponent;
        Sprite2D sprite2D;
        private bool _pickedUp;

        public override void _Ready()
        {
            interactableComponent = GetNodeOrNull<InteractableComponent>("InteractableComponent");
            sprite2D = GetNodeOrNull<Sprite2D>("Sprite2D");
            if (interactableComponent == null)
            {
                GD.PrintErr("InteractableComponent not found in WorldItem");
                return;
            }
            if (sprite2D == null)
            {
                GD.PrintErr("Sprite2D not found in WorldItem");
            }
            interactableComponent.Interact += OnInteract;
            sprite2D.Texture = ItemData.ItemIcon;
            string keyName = this.GetActionKeyName("interact");
            interactableComponent.interactName = $"Pick up {ItemData.ItemName} [{keyName}]";

        }

        public override void _ExitTree()
        {
            if (interactableComponent != null)
            {
                interactableComponent.Interact -= OnInteract;
            }
        }

        private void OnInteract()
        {
            if (_pickedUp)
            {
                return;
            }
            if (this.GetPlayer().inventoryManager.AddItem(ItemData))
            {
                _pickedUp = true;
                QueueFree();
            }
        }
    }
}
