namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    [GlobalClass]
    public partial class UpgradeTable : Resource
    {
        [ExportGroup("Upgrades")]
        [Export] public Array<Strategy> Common { get; set; } = new();
        [Export] public Array<Strategy> Rare { get; set; } = new();
        [Export] public Array<Strategy> Epic { get; set; } = new();
        [Export] public Array<Strategy> Legendary { get; set; } = new();

        [ExportGroup("Weights")]
        [Export] public float CommonWeight = 60f;
        [Export] public float RareWeight = 15f;
        [Export] public float EpicWeight = 5f;
        [Export] public float LegendaryWeight = 0.5f;

        public float TotalWeight => CommonWeight + RareWeight + EpicWeight + LegendaryWeight;

        public Array<Strategy> ForRarity(Rarity rarity) => rarity switch
        {
            Rarity.Rare => Rare,
            Rarity.Epic => Epic,
            Rarity.Legendary => Legendary,
            _ => Common
        };

        public Rarity RarityForRoll(float roll)
        {
            if (roll <= LegendaryWeight) return Rarity.Legendary;
            if (roll <= LegendaryWeight + EpicWeight) return Rarity.Epic;
            if (roll <= LegendaryWeight + EpicWeight + RareWeight) return Rarity.Rare;
            return Rarity.Common;
        }
    }
}