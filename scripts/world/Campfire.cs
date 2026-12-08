namespace SurvivorsGame
{
    using Godot;
    public partial class Campfire : StaticBody2D
    {
        [Export] private float Duration { get; set; } = 60;
        [Export] private float Cooldown { get; set; } = 10;
        private InteractableComponent _interactableComponent;
        private AttackComponent _attackComponent;
        private PointLight2D _pointLight2D;
        private AnimatedSprite2D _animatedSprite2D;
        private Timer _cooldownTimer;
        private Timer _durationTimer;
        private Label _label;

        public override void _Ready()
        {
            _interactableComponent = GetNodeOrNull<InteractableComponent>("InteractableComponent");
            _pointLight2D = GetNodeOrNull<PointLight2D>("PointLight2D");
            _attackComponent = GetNodeOrNull<AttackComponent>("AttackComponent");
            _animatedSprite2D = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
            _cooldownTimer = GetNodeOrNull<Timer>("CooldownTimer");
            _durationTimer = GetNodeOrNull<Timer>("DurationTimer");
            _label = GetNodeOrNull<Label>("Label");
            if (_interactableComponent == null)
            {
                GD.PrintErr("InteractableComponent not found in Campfire");
                return;
            }
            if (_pointLight2D == null)
            {
                GD.PrintErr("PointLight2D not found in Campfire");
                return;
            }
            if (_attackComponent == null)
            {
                GD.PrintErr("AttackComponent not found in Campfire");
                return;
            }
            if (_animatedSprite2D == null)
            {
                GD.PrintErr("Sprite2D not found in Campfire");
                return;
            }
            if (_cooldownTimer == null)
            {
                GD.PrintErr("CooldownTimer not found in Campfire");
            }
            if (_durationTimer == null)
            {
                GD.PrintErr("DurationTimer not found in Campfire");
            }
            string keyName = this.GetActionKeyName("interact");
            _interactableComponent.InteractName = $"Light Campfire: [{keyName}]";
            _cooldownTimer.WaitTime = Cooldown + Duration;
            _durationTimer.WaitTime = Duration;
            _interactableComponent.Interact += OnInteract;
            _cooldownTimer.Timeout += OnCooldownTimeout;
            _durationTimer.Timeout += OnDurationTimeout;
        }

        public override void _PhysicsProcess(double delta)
        {
            _label.Text = $"{(int)_durationTimer.TimeLeft}";
        }


        public override void _ExitTree()
        {
            if (_interactableComponent != null)
            {
                _interactableComponent.Interact -= OnInteract;
            }
            if (_cooldownTimer != null)
            {
                _cooldownTimer.Timeout -= OnCooldownTimeout;
            }
            if (_durationTimer != null)
            {
                _durationTimer.Timeout -= OnDurationTimeout;
            }
        }

        private void SetCampfire(bool set)
        {
            _label.Visible = set;
            _pointLight2D.Visible = set;
            _attackComponent.SetAttackMonitoring(set);
            if (set)
            {
                _animatedSprite2D.Play("lit");
            }
            else
            {
                _animatedSprite2D.Play("default");
            }
        }
        private void OnInteract()
        {
            SetCampfire(true);
            _interactableComponent.IsInteractable = false;
            _durationTimer.Start();
            _cooldownTimer.Start();
            Stats.CurrentData.CampfiresLit++;
        }

        private void OnCooldownTimeout()
        {
            _interactableComponent.IsInteractable = true;
        }
        private void OnDurationTimeout()
        {
            SetCampfire(false);
        }
    }
}