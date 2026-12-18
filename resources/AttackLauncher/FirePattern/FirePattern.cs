namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public abstract partial class FirePattern : Resource
    {
        public abstract void Execute(LauncherContext ctx);
    }
}