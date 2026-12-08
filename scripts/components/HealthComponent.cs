namespace SurvivorsGame
{
    using Godot;
    using System;

    [GlobalClass]
    public partial class HealthComponent : Node
    {
        [Export] public float MaxHealth { get; set; } = 100f;
        [Export] public float Defense { get; set; } = 0;

        public event Action<Attack> FinalDamageEvent;
        public event Action<Attack> InitalDamageEvent;
        public float CurrentHealth;
        private int _k = 100;

        public override void _Ready()
        {
            CurrentHealth = MaxHealth;
        }

        public void TakeDamage(Attack attackData)
        {
            InitalDamageEvent?.Invoke(attackData);
            attackData.Damage *= _k / (_k + Defense);
            CurrentHealth -= attackData.Damage;
            FinalDamageEvent?.Invoke(attackData);
        }


    }
}
