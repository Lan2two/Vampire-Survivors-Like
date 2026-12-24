namespace SurvivorsGame
{
    using Godot;

    public enum Rarity
    {
        Common,
        Rare,
        Epic,
        Legendary
    }

    public sealed class UpgradeChoice
    {
        public Strategy Strategy { get; }
        public Rarity Rarity { get; }
        public bool IsEvolution { get; }
        public UpgradeChoice(Strategy strategy, Rarity rarity, bool isEvolution = false)
        {
            Strategy = strategy;
            Rarity = rarity;
            IsEvolution = isEvolution;
        }
    }

    public static class RarityExtensions
    {
        public static Color BorderColor(this Rarity rarity) => rarity switch
        {
            Rarity.Legendary => Colors.Goldenrod,
            Rarity.Epic => Colors.WebPurple,
            Rarity.Rare => Colors.NavyBlue,
            _ => Colors.DimGray
        };
    }
}