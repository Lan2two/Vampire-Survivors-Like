namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Collections.Generic;

    [GlobalClass]
    public partial class Absorbable : Area2D, IUpgradable, IPoolable<Absorbable>
    {
        [Export] private float MergeRadius { get; set; } = 25f;
        [Export] private float CollectRadius { get; set; } = 12f;
        [Export] private float BasePickupRadius { get; set; } = 10f;
        [Export] private PathfindComponent PathfindComponent { get; set; }
        [Export] private VelocityComponent VelocityComponent { get; set; }

        private AbsorbableData _baseConfig;
        public Resource CurrentConfig { get; set; }
        public IReadOnlyList<UpgradeTag> UpgradeTags { get; }

        public bool SawPlayer;
        public float DetectionRangePercent;
        private float _pickupRadius;
        private CollisionShape2D _collisionShape;
        private Player _player;

        protected bool IsActive = false;
        public Action<Absorbable> ReturnToPool { get; set; }

        public static readonly List<Absorbable> ActiveAbsorbables = new();

        public override void _Ready()
        {
            _collisionShape = GetNodeOrNull<CollisionShape2D>("CollisionShape2D");

            if (PathfindComponent == null)
            {
                GD.PrintErr("PathfindComponent not found in Absorbable");
                return;
            }
            if (VelocityComponent == null)
            {
                GD.PrintErr("VelocityComponent not found in Absorbable");
                return;
            }

            _pickupRadius = BasePickupRadius;

            _baseConfig = new AbsorbableData()
            {
                RadiusBase = BasePickupRadius,
                MoveSpeedBase = VelocityComponent.MaxSpeed
            };

            CurrentConfig ??= _baseConfig;

            OnUpgrade();

            EventBus.AbsorbableUpgrade += OnUpgrade;
        }

        public override void _ExitTree()
        {
            ActiveAbsorbables.Remove(this);
            EventBus.AbsorbableUpgrade -= OnUpgrade;
        }

        public virtual void OnSpawn()
        {
            if (Merge())
            {
                ReturnToPool?.Invoke(this);
                return;
            }
            SawPlayer = false;
            IsActive = true;
            if (!ActiveAbsorbables.Contains(this))
            {
                ActiveAbsorbables.Add(this);
            }

            VelocityComponent?.Stop();

            OnUpgrade();

            Show();
            ProcessMode = ProcessModeEnum.Inherit;
            if (_collisionShape != null)
            {
                _collisionShape.SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
            }
        }

        public virtual void OnDespawn()
        {
            IsActive = false;
            ActiveAbsorbables.Remove(this);
            SawPlayer = false;

            Hide();
            SetDeferred(Node.PropertyName.ProcessMode, (int)ProcessModeEnum.Disabled);
            VelocityComponent?.Stop();

            if (_collisionShape != null)
            {
                _collisionShape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
            }
        }

        public void Despawn()
        {
            if (!IsActive) return;
            IsActive = false;

            if (ReturnToPool != null)
            {
                ReturnToPool.Invoke(this);
            }
            else
            {
                CallDeferred(Node.MethodName.QueueFree);
            }
        }

        public void OnUpgrade()
        {
            CurrentConfig = _baseConfig.Duplicate(true);
            if (UpgradeManager.Instance == null || CurrentConfig == null)
            {
                return;
            }

            UpgradeManager.Instance.ApplyUpgrades(this, UpgradeTag.Absorbable);

            if (CurrentConfig is AbsorbableData activeConfig)
            {
                _pickupRadius = activeConfig.GetStat("Radius").CalculateFinal();
                VelocityComponent.MaxSpeed = activeConfig.GetStat("MoveSpeed").CalculateFinal();
            }
        }

        public override void _PhysicsProcess(double delta)
        {
            if (!IsActive) return;

            if (!IsInstanceValid(_player))
            {
                _player = this.GetPlayer();
                if (_player == null) return;
            }

            float distSq = GlobalPosition.DistanceSquaredTo(_player.GlobalPosition);

            if (SawPlayer || distSq <= _pickupRadius * _pickupRadius)
            {
                SawPlayer = true;
                PathfindComponent.PathfindToPlayer();
            }

            if (distSq <= CollectRadius * CollectRadius)
            {
                OnPickup(_player);
                Despawn();
            }
        }

        private bool Merge()
        {
            float mergeRadiusSq = MergeRadius * MergeRadius;
            Type targetType = GetType();
            for (int i = ActiveAbsorbables.Count - 1; i >= 0; i--)
            {
                Absorbable other = ActiveAbsorbables[i];
                if (!IsInstanceValid(other))
                {
                    ActiveAbsorbables.RemoveAt(i);
                    continue;
                }
                if (other == this || !other.IsActive || other.SawPlayer || other.GetType() != targetType)
                {
                    continue;
                }
                if (GlobalPosition.DistanceSquaredTo(other.GlobalPosition) <= mergeRadiusSq)
                {
                    other.AddAmount(GetAmount());
                    return true;
                }
            }

            return false;
        }

        protected virtual void OnPickup(Player player)
        {
        }

        public virtual float GetAmount() => 0f;

        public virtual void SetAmount(float amount)
        {
        }

        public virtual void AddAmount(float amount) => SetAmount(GetAmount() + amount);
    }
}
