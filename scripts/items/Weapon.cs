namespace SurvivorsGame
{
    using Godot;
    public partial class Weapon : Node2D
    {
        [Export] public AttackComponent AttackComponent { get; protected set; }
        public void UpdateDamage(Resource configInstance, AttackComponent attackComponent)
        {
            IDamageDealing config = configInstance as IDamageDealing;
            int randint = GD.RandRange(0, 100);
            bool crit = false;
            float finalDamage = config.GetStat("Damage").CalculateFinal();
            if (randint < config.GetStat("CritRate").CalculateFinal())
            {
                crit = true;
                finalDamage *= (config.GetStat("CritDamage").CalculateFinal() / 100) + 1;
            }
            attackComponent.Damage = finalDamage;
            attackComponent.Knockback = config.GetStat("Knockback").CalculateFinal();
            attackComponent.Crit = crit;
        }
    }
}