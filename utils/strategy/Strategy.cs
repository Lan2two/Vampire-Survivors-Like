namespace SurvivorsGame
{
    using Godot;

    public enum UpgradeTag
    {
        Combo,
        Projectile,
        Gun,
        Knives,
        Melee,
        Player,
        Absorbable,
        Shop,
        None
    }

    [GlobalClass]
    public abstract partial class Strategy : ItemData
    {
        public Strategy()
        {
            ResourceLocalToScene = true;
            MaxStackSize = 5;
        }
        public int Count { get; set; }
        private string _resourceFile = "";

        [Export]
        public string ResourceFile
        {
            get => string.IsNullOrEmpty(ResourcePath) ? _resourceFile : ResourcePath;
            set => _resourceFile = value;
        }

        [Export] public bool OneShot { get; set; } = false;
        [Export] public virtual UpgradeTag Tag { get; set; }

        public Strategy CreateInstance()
        {
            Strategy copy = (Strategy)Duplicate();
            copy._resourceFile = ResourceFile;
            return copy;
        }

        protected static float CalculateStatUpgrade(
            float currentValue,
            float amount,
            UpgradeCalculationMode calculationMode)
        {
            return calculationMode == UpgradeCalculationMode.Percentage
                ? currentValue * (1f + amount / 100f)
                : currentValue + amount;
        }

        public virtual string GetDescription()
        {
            return ItemDescription;
        }

        public virtual void ApplyUpgrade(IUpgradable upgradable)
        { }
    }
}
