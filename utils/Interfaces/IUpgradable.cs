namespace SurvivorsGame
{
    using System.Collections.Generic;

    using Godot;
    public interface IUpgradable
    {
        Resource CurrentConfig { get; set; }

        IReadOnlyList<UpgradeTag> UpgradeTags { get; }
    }
}