namespace SurvivorsGame
{
    using Godot;
    public partial class XpOrb : Absorbable
    {
        public float XPAmount = 1.0f;

        public override void SetAmount(float amount) => XPAmount = amount;

        protected override void OnPickup(Player player)
        {
            player.PlayerXP += XPAmount;
            Stats.CurrentData.TotalXP += XPAmount;
        }

        public override float GetAmount() => XPAmount;
    }
}