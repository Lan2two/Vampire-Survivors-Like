namespace SurvivorsGame
{
	using Godot;
	using System;

	public partial class Player : Area2D, IUpgradable, IHasHurtbox
	{
		[Export] public float PlayerXP { get; set; } = 0.0f;
		[Export] public PlayerStatsData BaseConfig { get; set; }
		public AnimatedSprite2D AnimatedSprite;
		public AnimationPlayer AnimationPlayer;
		public InventoryManager InventoryManager;
		public UpgradeManager UpgradeManager;
		public HealthComponent HealthComponent;
		public VelocityComponent VelocityComponent;
		public HurtboxComponent HurtboxComponent;
		public HurtboxComponent Hurtbox => HurtboxComponent;
		public Roll RollState;
		public event Action PlayerDead;
		private bool _deathGuard = false;
		public Resource CurrentConfig { get; set; }
		public override void _Ready()
		{
			AnimatedSprite = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");
			AnimationPlayer = GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
			InventoryManager = GetNodeOrNull<InventoryManager>("InventoryManager");
			UpgradeManager = GetNodeOrNull<UpgradeManager>("UpgradeManager");
			HealthComponent = GetNodeOrNull<HealthComponent>("HealthComponent");
			VelocityComponent = GetNodeOrNull<VelocityComponent>("VelocityComponent");
			RollState = GetNodeOrNull<Roll>("StateMachine/roll");
			HurtboxComponent = GetNodeOrNull<HurtboxComponent>("HurtboxComponent");
			if (AnimatedSprite == null)
			{
				GD.PrintErr("AnimatedSprite2D node not found in Player");
			}
			if (AnimationPlayer == null)
			{
				GD.PrintErr("AnimationPlayer node not found in Player");
			}
			if (InventoryManager == null)
			{
				GD.PrintErr("InventoryManager node not found in Player");
			}
			if (UpgradeManager == null)
			{
				GD.PrintErr("UpgradeManager node not found in Player");
			}
			if (HealthComponent == null)
			{
				GD.PrintErr("HealthComponent node not found in Player");
			}
			if (VelocityComponent == null)
			{
				GD.PrintErr("VelocityComponent node not found in Player");
			}
			if (RollState == null)
			{
				GD.PrintErr("Roll State node not found in Player");
			}

			HealthComponent.MaxHealth = BaseConfig.MaxHealthBase;
			VelocityComponent.MaxSpeed = BaseConfig.MoveSpeedBase;

			UpgradeManager.InventoryManager = InventoryManager;

			HealthComponent.FinalDamageEvent += TrackDamage;
			EventBus.PlayerUpgrade += CalculateStats;
		}

		public override void _ExitTree()
		{
			if (IsInstanceValid(HealthComponent))
			{
				HealthComponent.FinalDamageEvent -= TrackDamage;
			}
			EventBus.PlayerUpgrade -= CalculateStats;
		}
		private void CalculateStats()
		{
			CurrentConfig = BaseConfig.Duplicate();
			UpgradeManager.ApplyUpgrades(this, UpgradeType.Player);

			if (CurrentConfig is not PlayerStatsData config)
			{
				return;
			}

			float previousMaxHealth = HealthComponent.MaxHealth;
			float newMaxHealth = config.GetStat("MaxHealth").CalculateFinal();
			float newMoveSpeed = config.GetStat("MoveSpeed").CalculateFinal();

			HealthComponent.MaxHealth = newMaxHealth;

			if (HealthComponent.CurrentHealth > 0)
			{
				float heal = Mathf.Max(0f, newMaxHealth - previousMaxHealth);
				HealthComponent.CurrentHealth = Mathf.Clamp(HealthComponent.CurrentHealth + heal, 0f, newMaxHealth);
			}

			VelocityComponent.MaxSpeed = newMoveSpeed;
		}

		private const ulong HitShakeCooldownMsec = 350;
		private const ulong HitShakeResetMsec = 1000;
		private ulong _nextHitShakeMsec;
		private ulong _lastHitMsec;
		private float _damageSinceShake;

		private void ShakeForDamage(float damage)
		{
			ulong now = Time.GetTicksMsec();

			if (now - _lastHitMsec > HitShakeResetMsec)
			{
				_damageSinceShake = 0;
			}
			_lastHitMsec = now;
			_damageSinceShake += damage;

			if (now < _nextHitShakeMsec) return;

			float damageRatio = _damageSinceShake / Mathf.Max(1f, HealthComponent.MaxHealth);
			EventBus.InvokeCameraShake(Mathf.Clamp(0.15f + damageRatio * 2f, 0.15f, 0.65f));

			_damageSinceShake = 0f;
			_nextHitShakeMsec = now + HitShakeCooldownMsec;
		}

		private void TrackDamage(Attack attack)
		{
			if (attack.Damage > 0)
			{
				Stats.CurrentData.DamageTaken += attack.Damage;
				ShakeForDamage(attack.Damage);
			}
			if (attack.Damage < 0)
			{
				Stats.CurrentData.HealthHealed -= attack.Damage;
			}
			if (HealthComponent.CurrentHealth <= 0)
			{
				if (!_deathGuard)
				{
					PlayerDead?.Invoke();
				}
				_deathGuard = true;
			}
		}
	}
}