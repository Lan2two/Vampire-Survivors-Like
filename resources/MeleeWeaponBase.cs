namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class MeleeWeaponBase : WeaponBase
    {
        [ExportGroup("Melee Settings")]
        [Export] public float SwingSpeedBase { get; set; } = 1.0f;
        public float SwingSpeedAdditive;
        public float SwingSpeedPercent;

        [Export] public float SwingCooldownBase { get; set; } = 1.0f;
        public float SwingCooldownAdditive;
        public float SwingCooldownPercent;

        public override StatModifier GetStat(string statName) => statName switch
        {
            "SwingSpeed" => new StatModifier(SwingSpeedBase, SwingSpeedAdditive, SwingSpeedPercent, CombatStatLimits.MinMeleeSwingSpeed, CombatStatLimits.MaxMeleeSwingSpeed),
            "SwingCooldown" => new StatModifier(SwingCooldownBase, SwingCooldownAdditive, SwingCooldownPercent, 0.001f, float.MaxValue),
            _ => base.GetStat(statName)
        };
    }
}
