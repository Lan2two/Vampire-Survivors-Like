namespace SurvivorsGame
{
    using Godot;
    using System;

    [GlobalClass]
    public partial class HealthComponent : Node
    {
        private float _maxHealth = 100f;
        [Export]
        public float MaxHealth
        {
            get => _maxHealth; set
            {
                if (Mathf.IsEqualApprox(_maxHealth, value)) return;
                _maxHealth = value;
                HealthChange?.Invoke(CurrentHealth, _maxHealth);
            }
        }
        [Export] public float Defense { get; set; } = 0;

        public event Action<Attack> FinalDamageEvent;
        public event Action<Attack> InitalDamageEvent;
        public event Action<float, float> HealthChange;

        private float _currentHealth;
        public float CurrentHealth
        {
            get => _currentHealth;
            set
            {
                if (Mathf.IsEqualApprox(_currentHealth, value)) return;
                _currentHealth = value;
                HealthChange?.Invoke(_currentHealth, MaxHealth);
            }
        }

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
