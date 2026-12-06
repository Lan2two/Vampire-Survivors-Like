namespace SurvivorsGame
{
	using Godot;
	using System;

	public partial class Player : Area2D, IUpgradable, IHasHurtbox
	{
		[Export] public float playerXP { get; set; } = 0.0f;
		public AnimatedSprite2D animatedSprite;
		public AnimationPlayer animationPlayer;
		public InventoryManager inventoryManager;
		public UpgradeManager upgradeManager;
		public HealthComponent healthComponent;
		public VelocityComponent velocityComponent;
		public HurtboxComponent hurtbox;
		public HurtboxComponent Hurtbox => hurtbox;
		public Roll rollState;
		public event Action PlayerDead;
		private bool DeathGuard = false;
		private float _baseMaxHealth = 100f;
		private float _baseMoveSpeed = 100f;
		public Resource currentConfig { get; set; }
		public override void _Ready()
		{
			animatedSprite = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
			animationPlayer = GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
			inventoryManager = GetNodeOrNull<InventoryManager>("InventoryManager");
			upgradeManager = GetNodeOrNull<UpgradeManager>("UpgradeManager");
			healthComponent = GetNodeOrNull<HealthComponent>("HealthComponent");
			velocityComponent = GetNodeOrNull<VelocityComponent>("VelocityComponent");
			rollState = GetNodeOrNull<Roll>("StateMachine/roll");
			hurtbox = GetNodeOrNull<HurtboxComponent>("HurtboxComponent");
			if (animatedSprite == null)
			{
				GD.PrintErr("AnimatedSprite2D node not found in Player");
			}
			if (animationPlayer == null)
			{
				GD.PrintErr("AnimationPlayer node not found in Player");
			}
			if (inventoryManager == null)
			{
				GD.PrintErr("InventoryManager node not found in Player");
			}
			if (upgradeManager == null)
			{
				GD.PrintErr("UpgradeManager node not found in Player");
			}
			if (healthComponent == null)
			{
				GD.PrintErr("HealthComponent node not found in Player");
			}
			if (velocityComponent == null)
			{
				GD.PrintErr("VelocityComponent node not found in Player");
			}
			if (rollState == null)
			{
				GD.PrintErr("Roll State node not found in Player");
			}

			_baseMaxHealth = healthComponent.maxHealth;
			_baseMoveSpeed = velocityComponent.maxSpeed;

			currentConfig = new PlayerStatsData
			{
				MaxHealthBase = _baseMaxHealth,
				MoveSpeedBase = _baseMoveSpeed
			};

			upgradeManager.inventoryManager = inventoryManager;

			healthComponent.FinalDamageEvent += TrackDamage;
			EventBus.PlayerUpgrade += CalculateStats;
		}

		public override void _ExitTree()
		{
			if (IsInstanceValid(healthComponent))
			{
				healthComponent.FinalDamageEvent -= TrackDamage;
			}
			if (IsInstanceValid(inventoryManager))
			{
				EventBus.PlayerUpgrade -= CalculateStats;
			}
		}
		private void CalculateStats()
		{
			upgradeManager.ApplyUpgrades(this, UpgradeType.Player);

			if (currentConfig is not PlayerStatsData config)
			{
				return;
			}

			float previousMaxHealth = healthComponent.maxHealth;
			float newMaxHealth = config.GetStat("MaxHealth").CalculateFinal();
			float newMoveSpeed = config.GetStat("MoveSpeed").CalculateFinal();

			healthComponent.maxHealth = newMaxHealth;
			GD.Print($"MaxHp: {(int)newMaxHealth} Speed: {(int)newMoveSpeed}");

			if (healthComponent.currentHealth > 0)
			{
				float heal = Mathf.Max(0f, newMaxHealth - previousMaxHealth);
				healthComponent.currentHealth = Mathf.Clamp(healthComponent.currentHealth + heal, 0f, newMaxHealth);
			}

			velocityComponent.maxSpeed = newMoveSpeed;
		}

		private void TrackDamage(Attack attack)
		{
			if (attack.Damage > 0)
			{
				Stats.data.DamageTaken += attack.Damage;
			}
			if (attack.Damage < 0)
			{
				Stats.data.HealthHealed -= attack.Damage;
			}
			if (healthComponent.currentHealth <= 0)
			{
				if (!DeathGuard)
				{
					PlayerDead?.Invoke();
				}
				DeathGuard = true;
			}
		}
	}
}
