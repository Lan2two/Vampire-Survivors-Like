namespace SurvivorsGame
{
    using Godot;
    using System;

    public partial class Roll : States
    {
        //highkey a redundant state as it used to overwite player movement, but now just added speed and i frames
        [Export] private VelocityComponent VelocityComponent { get; set; }
        [Export] public double RollCooldown { get; private set; } = 3f;
        [Export] public float RollSpeed { get; private set; } = 1.5f;
        private double _timer = 0;
        public double Timer
        {
            get => _timer;
            set
            {
                if (_timer == value) return;
                _timer = value;
                if (_timer == RollCooldown)
                {
                    OnCooldown?.Invoke(true);
                }
                if (_timer <= 0)
                {
                    OnCooldown?.Invoke(false);
                }
            }
        }
        public Action<bool> OnCooldown;

        public override void Enter()
        {
            this.GetPlayer().AnimationPlayer.AnimationFinished += OnAnimationFinished;
            if (Timer > 0) ChangeState("Move");
            this.GetPlayer().AnimationPlayer.Play("roll");
        }

        public override void Exit()
        {
            this.GetPlayer().AnimationPlayer.AnimationFinished -= OnAnimationFinished;
        }

        public override void PhysicsUpdate(double delta)
        {
            Vector2 direction = Input.GetVector("left", "right", "up", "down") * RollSpeed;
            VelocityComponent.AccelerateToDirection(direction);
            VelocityComponent.Move(direction);
        }


        private void OnAnimationFinished(StringName animName)
        {
            Timer = RollCooldown;
            ChangeState("Idle");
        }
    }
}
