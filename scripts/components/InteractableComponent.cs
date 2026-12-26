namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class InteractableComponent : Area2D
    {
        [Export] public string InteractName { get; set; } = "";
        [Export] public bool IsInteractable { get; set; } = true;
        [Signal] public delegate void InteractEventHandler();

        public override void _Ready()
        {
            Monitoring = false;
        }
        public InteractableComponent()
        {
            Monitoring = false;
            CollisionLayer = 0;
            CollisionMask = 0;
            SetCollisionLayerValue(4, true);
        }
    }
}
