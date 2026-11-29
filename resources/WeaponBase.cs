namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;
    [GlobalClass]
    public partial class WeaponBase : ItemData, IDamageDealing
    {
        [ExportGroup("Weapon Visuals")]
        [Export] public PackedScene WeaponVisualScene;

        [ExportGroup("Damage Dealing")]
        [Export] public float DamageBase = 10f;
        public float DamageAdditive;
        public float DamagePercent;

        [Export] public float KnockbackBase = 50;
        public float KnockbackAdditive;
        public float KnockbackPercent;

        [Export] public float CritRateBase = 2f;
        public float CritRateAdditive;
        public float CritRatePercent;

        [Export] public float CritDamageBase = 30f;
        public float CritDamageAdditive;
        public float CritDamagePercent;
        [Export] public Array<StatusEffect> Statuses { get; set; } = new();

        public virtual StatModifier GetStat(string statName) => statName switch
        {
            "Damage" => new StatModifier(DamageBase, DamageAdditive, DamagePercent, CombatStatLimits.MinDamage, CombatStatLimits.MaxDamage),
            "Knockback" => new StatModifier(KnockbackBase, KnockbackAdditive, KnockbackPercent, CombatStatLimits.MinKnockback, CombatStatLimits.MaxKnockback),
            "CritRate" => new StatModifier(CritRateBase, CritRateAdditive, CritRatePercent),
            "CritDamage" => new StatModifier(CritDamageBase, CritDamageAdditive, CritDamagePercent),
            _ => default
        };
    }
}