namespace SurvivorsGame
{
    using Godot;
    [GlobalClass]
    public abstract partial class StatusEffect : Resource
    {
        [Export] public virtual Texture2D StatusIcon { get; set; }
        [Export] public virtual double Duration { get; set; } = 5f;
        [Export] public virtual float TickInterval { get; set; } = 0f;
        [Export] public virtual bool IsStackable { get; set; } = false;
        public virtual string StatusName { get; set; }
        public double Timer;
        public double TickTimer;

        public void Initialize()
        {
            Timer = Duration;
            TickTimer = TickInterval;
        }

        public bool Update(double delta, Node target)
        {
            Timer -= delta;

            if (TickInterval > 0)
            {
                TickTimer -= delta;
                if (TickTimer < -0)
                {
                    TickTimer += TickInterval;
                    OnTick(target);
                }
            }

            return Timer <= 0f;
        }

        public virtual void OnInflict(Node target) { }
        public virtual void OnTick(Node target) { }
        public virtual void OnExpire(Node target) { }
        public virtual void OnClear(Node target) => OnExpire(target);
    }
}