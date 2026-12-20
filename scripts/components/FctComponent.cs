namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class FctComponent : Node2D
    {
        [Export] private HealthComponent HealthComponent { get; set; }
        [Export] private double TargetDuration { get; set; } = 0.7;
        [Export] private double FadeDuration { get; set; } = 0.6;

        private PackedScene _damageLabelScene;
        public override void _Ready()
        {
            if (HealthComponent == null)
            {
                GD.PrintErr("HealthComponent not assigned in FctComponent.");
                return;
            }

            _damageLabelScene = GD.Load<PackedScene>("res://scenes/floating_numbers.tscn");
            if (_damageLabelScene == null)
            {
                GD.PrintErr("Could not load res://scenes/floating_numbers.tscn.");
                return;
            }

            HealthComponent.FinalDamageEvent += DisplayDamage;
        }

        public override void _ExitTree()
        {
            if (HealthComponent != null)
            {
                HealthComponent.FinalDamageEvent -= DisplayDamage;
            }
        }

        private void DisplayDamage(Attack attackData)
        {
            if (!GameSettings.DamageNumbers
                || !IsInstanceValid(this)
                || _damageLabelScene == null
                || GetTree().CurrentScene == null)
            {
                return;
            }

            Node instance = _damageLabelScene.Instantiate();
            if (instance is not FloatingNumbers damageNumber)
            {
                GD.PrintErr("Floating number scene root does not use the FloatingNumbers script.");
                instance.QueueFree();
                return;
            }

            GetTree().CurrentScene.AddChild(damageNumber);
            damageNumber.GlobalPosition = GlobalPosition;
            damageNumber.DisplayDamage(attackData, TargetDuration, FadeDuration);
        }
    }
}
