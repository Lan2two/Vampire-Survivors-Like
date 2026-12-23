namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public abstract partial class TargetingBehavior : Resource
    {
        public abstract bool Evaluate(AttackLauncher launcher);

        public virtual bool NeedsEveryFrame => false;
    }
}