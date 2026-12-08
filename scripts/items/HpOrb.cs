namespace SurvivorsGame
{
    using Godot;
    public partial class HpOrb : Absorbable
    {
        [Export] public float HPAmount { get; private set; } = 5f;
        public override void SetAmount(float amount) => HPAmount = amount;

        protected override void OnPickup(Player player)
        {
            player.HealthComponent.CurrentHealth += HPAmount;
            Stats.CurrentData.HealthHealed += HPAmount;
        }

        public override float GetAmount() => HPAmount;

    }
}