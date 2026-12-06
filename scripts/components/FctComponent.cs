namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class FctComponent : Node2D
    {
        [Export] private HealthComponent healthComponent { get; set; }
        [Export] private double targetDuration { get; set; } = 0.7;
        [Export] private double fadeDuration { get; set; } = 0.6;

        private PackedScene damageLabelScene;
        public override void _Ready()
        {
            if (healthComponent == null)
            {
                GD.PrintErr("HealthComponent not assigned in FctComponent.");
                return;
            }

            damageLabelScene = GD.Load<PackedScene>("res://scenes/floating_numbers.tscn");
            if (damageLabelScene == null)
            {
                GD.PrintErr("Could not load res://scenes/floating_numbers.tscn.");
                return;
            }

            healthComponent.FinalDamageEvent += DisplayDamage;
        }

        public override void _ExitTree()
        {
            if (healthComponent != null)
            {
                healthComponent.FinalDamageEvent -= DisplayDamage;
            }
        }

        private void DisplayDamage(Attack attackData)
        {
            if (!IsInstanceValid(this)
                || damageLabelScene == null
                || GetTree().CurrentScene == null)
            {
                return;
            }

            Node instance = damageLabelScene.Instantiate();
            if (instance is not FloatingNumbers damageNumber)
            {
                GD.PrintErr("Floating number scene root does not use the FloatingNumbers script.");
                instance.QueueFree();
                return;
            }

            GetTree().CurrentScene.AddChild(damageNumber);
            damageNumber.GlobalPosition = GlobalPosition;
            damageNumber.DisplayDamage(attackData, targetDuration, fadeDuration);
        }
    }
}
