namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    [GlobalClass]
    public partial class ProjectileData : WeaponBase, IDamageDealing
    {
        [ExportGroup("Projectile Stats")]
        [Export] public float SpeedBase { get; set; } = 220;
        public float SpeedAdditive;
        public float SpeedPercent;

        [Export] public float DetectionRangeBase { get; set; }
        public float DetectionRangeAdditive;
        public float DetectionRangePercent;

        [Export] public float MaxTravelDistanceBase { get; set; } = 500f;
        public float MaxTravelDistanceAdditive;
        public float MaxTravelDistancePercent;

        [Export] public float PierceCountBase { get; set; } = 0f;
        public float PierceCountAdditive;
        public float PierceCountPercent;

        [Export] public float ProjectileCooldownBase { get; set; } = 1f;
        public float ProjectileCooldownAdditive;
        public float ProjectileCooldownPercent;

        [Export] public int BurstBase { get; set; } = 1;
        public float BurstAdditive;
        public float BurstPercent;

        [Export] public float BurstIntervalBase { get; set; } = .2f;
        public float BurstIntervalAdditive;
        public float BurstIntervalPercent;

        [Export] public float ShootPointIntervalBase { get; set; } = 0f;
        public float ShootPointIntervalAdditive;
        public float ShootPointIntervalPercent;

        [Export] public float SpreadBase { get; set; } = 0f;
        public float SpreadAdditive;
        public float SpreadPercent;

        [Export] public int BounceBase { get; set; } = 0;
        public int BounceAdditive;
        public float BouncePercent;

        [Export] public float AttackSpeedBase { get; set; } = 1f;
        public float AttackSpeedAdditive;
        public float AttackSpeedPercent;

        [ExportGroup("Projectile Visuals")]
        [Export] public AtlasTexture LauncherTexture { get; set; }
        [Export] public AtlasTexture ProjectileTexture { get; set; }
        [Export] public Color BulletModulate { get; set; } = default;

        [ExportGroup("Attack Scene")]
        //For equippable launchers whose WeaponVisualScene is the launcher  
        [Export] public PackedScene AttackScene { get; set; }
        public PackedScene SpawnScene => AttackScene ?? WeaponVisualScene;

        [ExportGroup("Other")]
        [Export] public int MaskLayer { get; set; } = -1;
        [Export] public Array<float> ExtraShootPoints { get; set; } = new();

        public override StatModifier GetStat(string statName) => statName switch
        {
            "Speed" => new StatModifier(SpeedBase, SpeedAdditive, SpeedPercent, CombatStatLimits.MinBulletSpeed, CombatStatLimits.MaxBulletSpeed),
            "DetectionRange" => new StatModifier(DetectionRangeBase, DetectionRangeAdditive, DetectionRangePercent, CombatStatLimits.MinDetectionRange, CombatStatLimits.MaxDetectionRange),
            "MaxTravelDistance" => new StatModifier(MaxTravelDistanceBase, MaxTravelDistanceAdditive, MaxTravelDistancePercent),
            "PierceCount" => new StatModifier(PierceCountBase, PierceCountAdditive, PierceCountPercent, 0f, float.MaxValue),
            "ProjectileCooldown" => new StatModifier(ProjectileCooldownBase, ProjectileCooldownAdditive, ProjectileCooldownPercent, CombatStatLimits.MinProjectileCooldown, float.MaxValue),
            "Burst" => new StatModifier(BurstBase, BurstAdditive, BurstPercent, 0, float.MaxValue),
            "BurstInterval" => new StatModifier(BurstIntervalBase, BurstIntervalAdditive, BurstIntervalPercent, 0, float.MaxValue),
            "ShootPointInterval" => new StatModifier(ShootPointIntervalPercent, ShootPointIntervalAdditive, ShootPointIntervalPercent, 0, float.MaxValue),
            "Spread" => new StatModifier(SpreadBase, SpreadAdditive, SpreadPercent, CombatStatLimits.MinSpread, float.MaxValue),
            "AttackSpeed" => new StatModifier(AttackSpeedBase, AttackSpeedAdditive, AttackSpeedPercent, CombatStatLimits.MinMeleeSwingSpeed, CombatStatLimits.MaxMeleeSwingSpeed),
            "Bounce" => new StatModifier(BounceBase, BounceAdditive, BouncePercent, 0, float.MaxValue),
            _ => base.GetStat(statName)
        };

        public ProjectileData Clone()
        {
            ProjectileData clone = (ProjectileData)Duplicate(true);
            clone.ExtraShootPoints = [.. ExtraShootPoints ?? new Array<float>()];
            return clone;
        }
    }
}
