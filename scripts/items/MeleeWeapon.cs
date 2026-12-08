namespace SurvivorsGame
{
    using Godot;
    using System;

    public partial class MeleeWeapon : Weapon, IWeapon, IWeaponConfigurable, IUpgradable
    {
        [Export] private bool SwingVariant { get; set; }
        public MeleeWeaponBase Baseconfig;
        private AnimationPlayer _animationPlayer;
        private UpgradeManager _upgradeManager;
        private double _timer = 0;
        private bool _swingForward = true;
        public Resource CurrentConfig { get; set; }

        public override void _Ready()
        {
            _animationPlayer = GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
            if (_animationPlayer == null)
            {
                GD.PrintErr("AnimationPlayer not found in MeleeWeapon");
                return;
            }

            if (_upgradeManager == null)
            {
                _upgradeManager = this.GetPlayer()?.UpgradeManager;
            }

            if (CurrentConfig == null && Baseconfig != null)
            {
                CurrentConfig = Baseconfig;
            }

            _animationPlayer.AnimationFinished += OnAnimationFinished;
            EventBus.MeleeUpgrade += OnUpgrade;

            if (CurrentConfig != null && _upgradeManager != null)
            {
                OnUpgrade();
            }
        }

        public override void _ExitTree()
        {
            if (IsInstanceValid(_animationPlayer))
            {
                _animationPlayer.AnimationFinished -= OnAnimationFinished;
            }
            EventBus.MeleeUpgrade -= OnUpgrade;
        }

        private void OnUpgrade()
        {
            CurrentConfig = (MeleeWeaponBase)Baseconfig.Duplicate();
            if (_upgradeManager == null)
            {
                _upgradeManager = this.GetPlayer()?.UpgradeManager;
            }

            if (_upgradeManager != null && CurrentConfig != null)
            {
                _upgradeManager.ApplyUpgrades(this, UpgradeType.Melee);
            }
        }

        public void Use()
        {
            if (_timer > 0 || CurrentConfig is not MeleeWeaponBase activeConfig)
            {
                return;
            }

            UpdateDamage(activeConfig, AttackComponent);
            Swing(activeConfig);
        }

        public void Configure(WeaponBase weaponData)
        {
            if (weaponData is not MeleeWeaponBase meleeWeaponData)
            {
                throw new ArgumentException("MeleeWeapon requires MeleeWeaponBase data.", nameof(weaponData));
            }

            Baseconfig = meleeWeaponData;
            CurrentConfig = meleeWeaponData;
            OnUpgrade();
        }

        public override void _PhysicsProcess(double delta)
        {
            _timer -= delta;
        }

        private void Swing(MeleeWeaponBase activeConfig)
        {
            if (_timer > 0 || _animationPlayer == null)
            {
                return;
            }

            float speedMultiplier = activeConfig.GetStat("SwingSpeed").CalculateFinal();
            _timer = activeConfig.GetStat("SwingCooldown").CalculateFinal() / speedMultiplier;
            _animationPlayer.SpeedScale = speedMultiplier;

            if (SwingVariant)
            {
                if (_swingForward)
                {
                    _animationPlayer.Play("swing");
                }
                else
                {
                    _animationPlayer.PlayBackwards("swing");
                }
            }
            else
            {
                _animationPlayer.Play("swing");
            }

            _swingForward = !_swingForward;
        }

        private void OnAnimationFinished(StringName animName)
        {
            if (animName != "swing")
            {
                return;
            }
            AttackComponent.ClearHash();
        }
    }
}
