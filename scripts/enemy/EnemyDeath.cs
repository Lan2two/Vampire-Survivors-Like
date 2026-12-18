namespace SurvivorsGame
{
    using Godot;
    using System;

    public partial class EnemyDeath : Interrupt
    {
        [Export] Area2D CharacterBody { get; set; }
        [Export] HurtboxComponent Hurtbox { get; set; }
        [Export] HealthComponent HealthComponent { get; set; }
        [Export] VelocityComponent VelocityComponent { get; set; }
        [Export] AttackComponent AttackComponent { get; set; }
        [Export] AnimatedSprite2D Sprite { get; set; }

        public event Action OnDeath;
        private bool _isDead;

        private uint _defaultBodyCollisionLayer;
        private uint _defaultAttackCollisionMask;
        private bool _defaultsCached = false;

        private void CacheDefaults()
        {
            if (_defaultsCached) return;
            if (CharacterBody != null)
            {
                _defaultBodyCollisionLayer = CharacterBody.CollisionLayer;
            }
            if (AttackComponent != null)
            {
                _defaultAttackCollisionMask = AttackComponent.CollisionMask;
            }
            _defaultsCached = true;
        }

        public override void _Ready()
        {
            if (Sprite == null)
            {
                GD.PrintErr("Sprite not assigned in Death State.");
                return;
            }
            if (HealthComponent == null)
            {
                GD.PrintErr("HealthComponent not assigned in Death State.");
                return;
            }
            if (Hurtbox == null)
            {
                GD.PrintErr("Hurtbox not assigned in Death State.");
                return;
            }

            CacheDefaults();

            Sprite.AnimationFinished += OnAnimationFinished;
            HealthComponent.FinalDamageEvent += CheckforDeath;
        }

        public void Reset()
        {
            CacheDefaults();
            _isDead = false;
            Hurtbox?.SetInvincibility(false);

            if (Sprite != null && Sprite.Animation == "die")
            {
                Sprite.Stop();
            }

            if (AttackComponent != null && _defaultAttackCollisionMask != 0)
            {
                AttackComponent.CollisionMask = _defaultAttackCollisionMask;
            }
            if (CharacterBody != null && _defaultBodyCollisionLayer != 0)
            {
                CharacterBody.CollisionLayer = _defaultBodyCollisionLayer;
            }
        }

        private void CheckforDeath(Attack attackData)
        {
            if (_isDead || HealthComponent.CurrentHealth > 0 || (CharacterBody is Enemy enemy && !enemy.IsActive))
            {
                return;
            }
            _isDead = true;
            FireInterrupt();
        }

        public override void Enter()
        {
            Stats.CurrentData.EnemiesKilled++;
            Hurtbox.SetInvincibility(true);
            if (AttackComponent != null)
            {
                AttackComponent.CollisionMask = 0;
            }
            if (CharacterBody != null)
            {
                CharacterBody.CollisionLayer = 0;
            }
            Sprite.Play("die");
        }

        public override void PhysicsUpdate(double delta)
        {
            VelocityComponent.Stop();
        }

        public override void _ExitTree()
        {
            if (Sprite != null)
            {
                Sprite.AnimationFinished -= OnAnimationFinished;
            }
            if (HealthComponent != null)
            {
                HealthComponent.FinalDamageEvent -= CheckforDeath;
            }
        }

        private void OnAnimationFinished()
        {
            if (Sprite.Animation != "die")
            {
                return;
            }
            OnDeath?.Invoke();

            if (CharacterBody is Enemy enemy)
            {
                enemy.Despawn();
            }
            else
            {
                CharacterBody?.QueueFree();
            }
        }

    }
}
