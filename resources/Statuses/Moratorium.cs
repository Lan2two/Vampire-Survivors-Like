namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    [GlobalClass]
    public partial class Moratorium : StatusEffect
    {
        private PackedScene _displayScene = GD.Load<PackedScene>("res://scenes/Status_Display.tscn");
        [Export] private float MoratoriumMultiplier { get; set; } = 1.5f;
        public override string StatusName { get; set; } = "Moratorium";

        private const float ExplosionTimerOffsets = 0.01f;
        private Array<float> _storedDamage = new();
        private StatusDisplay _statusDisplay;
        private bool _triggered;

        private HealthComponent _healthComponent;

        private void StoreDamage(Attack attack)
        {
            if (_triggered) return;
            _storedDamage.Add(attack.Damage);
            attack.Damage = 0;
        }

        public override void OnInflict(Node node)
        {
            if (!IsInstanceValid(node)) return;
            _healthComponent = node.GetComponent<HealthComponent>();
            if (_displayScene == null)
            {
                GD.PrintErr("Display Scene unset");
            }
            _statusDisplay = _displayScene.Instantiate<StatusDisplay>();
            if (_statusDisplay == null || _statusDisplay is not StatusDisplay) return;
            Callable.From(() =>
            {
                if (!IsInstanceValid(_statusDisplay) || !IsInstanceValid(node)) return;
                node.AddChild(_statusDisplay);
                _statusDisplay.SetUp(this, node);
            }).CallDeferred();

            if (_healthComponent != null)
            {
                _healthComponent.InitalDamageEvent += StoreDamage;
            }
        }

        public override void OnExpire(Node node)
        {
            if (!IsInstanceValid(node)) return;
            _triggered = true;
            for (int i = 0; i < _storedDamage.Count; i++)
            {
                if (!IsInstanceValid(this) || !IsInstanceValid(_healthComponent)) return;
                float damage = _storedDamage[i] * MoratoriumMultiplier;
                node.GetTree().CreateTimer(ExplosionTimerOffsets * i).Timeout += () =>
                {
                    if (!IsInstanceValid(_healthComponent)) return;
                    Attack attack = new() { Damage = damage, Crit = true };
                    _healthComponent.TakeDamage(attack);
                };
            }
            if (IsInstanceValid(_statusDisplay))
            {
                _statusDisplay.QueueFree();
            }
            if (IsInstanceValid(_healthComponent))
            {
                _healthComponent.InitalDamageEvent -= StoreDamage;
            }
        }

        public override void OnClear(Node node)
        {
            _triggered = true;
            _storedDamage.Clear();
            if (IsInstanceValid(_healthComponent))
            {
                _healthComponent.InitalDamageEvent -= StoreDamage;
            }
            if (IsInstanceValid(_statusDisplay))
            {
                _statusDisplay.QueueFree();
            }
        }
    }
}
