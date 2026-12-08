namespace SurvivorsGame
{
    using Godot;
    public interface IUpgradable
    {
        Resource CurrentConfig { get; set; }
    }
}