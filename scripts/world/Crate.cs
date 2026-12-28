namespace SurvivorsGame
{
    using System;

    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Godot;
    using Godot.Collections;

    public partial class Crate : Node2D, IPoolable<Crate>
    {
        [ExportGroup("Drop Tabel")]
        [Export] private Array<Strategy> CommonTable { get; set; }
        [Export] private Array<Strategy> RareTable { get; set; }
        [Export] private Array<Strategy> EpicTable { get; set; }
        [Export] private Array<Strategy> LegendaryTable { get; set; }

        [Export] private float CommonWeight { get; set; } = 30;
        [Export] private float RareWeight { get; set; } = 40;
        [Export] private float EpicWeight { get; set; } = 27;
        [Export] private float LegendaryWeight { get; set; } = 3;

        [ExportGroup("Reel Settings")]
        [Export] private int PaddingAmount { get; set; } = 3;
        [Export] private int ScrollAmount { get; set; } = 30;
        [Export] private PackedScene Scene { get; set; }
        [Export] private float ReelDuration { get; set; } = 3.5f;
        [Export] private float ResultDuration { get; set; } = 1.5f;

        private readonly List<CustomButton> _buttons = new();
        private UpgradeRoller _roller;
        private CanvasLayer _canvasLayer;
        private InteractableComponent _interactableComponent;
        private CarouselMenuContainer _carouselMenuContainer;
        private Control _carouselOffset;
        private Tween _reelTween;
        private UpgradeChoice _reward;
        private bool _pausedByCrate;

        public Action<Crate> ReturnToPool { get; set; }

        private int FinalIndex => ScrollAmount + PaddingAmount;
        private InventoryManager Inventory => this.GetPlayer().InventoryManager;

        private float _initialOpacityStrength;
        private float _initialSelectedScale;
        private float _initialUnselectedScale;
        private float _initialScaleStrength;
        private float _initialScaleMin;
        private float _initialSmoothingSpeed;

        public override void _Ready()
        {
            _interactableComponent = GetNodeOrNull<InteractableComponent>("InteractableComponent");
            _canvasLayer = GetNodeOrNull<CanvasLayer>("CanvasLayer");
            _carouselMenuContainer = _canvasLayer?.GetNodeOrNull<CarouselMenuContainer>("CarouselMenuContainer");
            _carouselOffset = _carouselMenuContainer?.GetNodeOrNull<Control>("Offset");

            if (_interactableComponent == null)
            {
                GD.PrintErr("InteractableComponent not found in Crate");
                return;
            }

            if (_canvasLayer == null)
            {
                GD.PrintErr("CanvasLayer not found in Crate");
                return;
            }

            if (_carouselMenuContainer == null)
            {
                GD.PrintErr("CarouselMenuContainer not found in Crate");
                return;
            }

            if (Scene == null)
            {
                GD.PrintErr("Scene is not set int Crate");
                return;
            }

            _roller = new UpgradeRoller(
                CommonTable, RareTable, EpicTable, LegendaryTable,
                CommonWeight, RareWeight, EpicWeight, LegendaryWeight,
                null
            )
            {
                IncludeEvolutions = false,
                AllowDuplicates = true,
                IsEligible = PruneStrategies
            };

            _initialOpacityStrength = _carouselMenuContainer.OpacityStrength;
            _initialSelectedScale = _carouselMenuContainer.SelectedScale;
            _initialUnselectedScale = _carouselMenuContainer.UnselectedScale;
            _initialScaleStrength = _carouselMenuContainer.ScaleStrength;
            _initialScaleMin = _carouselMenuContainer.ScaleMin;
            _initialSmoothingSpeed = _carouselMenuContainer.SmoothingSpeed;

            _canvasLayer.ProcessMode = ProcessModeEnum.Always;
            _canvasLayer.Visible = false;
            SetupReel();

            string keyName = this.GetActionKeyName("interact");
            _interactableComponent.InteractName = $"Open [{keyName}]";

            _interactableComponent.Interact += OnInteract;
        }

        public override void _ExitTree()
        {
            if (_interactableComponent != null)
            {
                _interactableComponent.Interact -= OnInteract;
            }

            _reelTween?.Kill();

            if (_pausedByCrate && IsInsideTree())
            {
                GetTree().Paused = false;
            }
        }

        public void OnSpawn()
        {
            Reset();
            _interactableComponent?.SetDeferred(Area2D.PropertyName.Monitorable, true);
            if (_interactableComponent != null)
            {
                _interactableComponent.IsInteractable = true;
            }

            Show();
            ProcessMode = ProcessModeEnum.Inherit;
        }

        public void OnDespawn()
        {
            Reset();
            _interactableComponent?.SetDeferred(Area2D.PropertyName.Monitorable, false);
            if (_interactableComponent != null)
            {
                _interactableComponent.IsInteractable = false;
            }

            Hide();
            SetDeferred(Node.PropertyName.ProcessMode, (int)ProcessModeEnum.Disabled);
        }

        private void Reset()
        {
            _reelTween?.Kill();
            _reelTween = null;

            if (_pausedByCrate && IsInsideTree())
            {
                GetTree().Paused = false;
            }
            _pausedByCrate = false;
            _reward = null;

            if (_canvasLayer != null)
            {
                _canvasLayer.Visible = false;
                _canvasLayer.ProcessMode = ProcessModeEnum.Disabled;
            }
            if (_carouselMenuContainer != null)
            {
                _carouselMenuContainer.SelectedIndex = PaddingAmount;
                ResetReelScale();
            }
        }

        public void ResetReelScale()
        {
            _carouselMenuContainer.OpacityStrength = _initialOpacityStrength;
            _carouselMenuContainer.SelectedScale = _initialSelectedScale;
            _carouselMenuContainer.UnselectedScale = _initialUnselectedScale;
            _carouselMenuContainer.ScaleStrength = _initialScaleStrength;
            _carouselMenuContainer.ScaleMin = _initialScaleMin;
            _carouselMenuContainer.SmoothingSpeed = _initialSmoothingSpeed;
        }

        private void SetupReel()
        {
            for (int i = 0; i < ScrollAmount + (PaddingAmount * 2); i++)
            {
                CustomButton instance = Scene.Instantiate<CustomButton>();
                instance.Material = instance.Material?.Duplicate() as Material;
                _carouselOffset.AddChild(instance);
                _buttons.Add(instance);
            }
            _carouselMenuContainer.SelectedIndex = PaddingAmount;
        }

        private bool PruneStrategies(Strategy strategy)
        {
            return Inventory == null || EvolutionRecipe.CountOwned(Inventory, strategy) < strategy.MaxStackSize;
        }

        private void OnInteract()
        {
            if (_roller == null || Inventory == null || GetTree().Paused) return;
            _interactableComponent.IsInteractable = false;

            List<UpgradeChoice> choices = _roller.Roll(_buttons.Count, Inventory);
            _reward = FinalIndex < choices.Count ? choices[FinalIndex] : null;

            if (_reward == null)
            {
                GD.Print("Crate: no upgrade available, crate empty");
                Release();
                return;
            }

            FillReel(choices);

            _canvasLayer.ProcessMode = ProcessModeEnum.Always;
            _canvasLayer.Visible = true;
            _carouselMenuContainer.SelectedIndex = PaddingAmount;

            GetTree().Paused = true;
            _pausedByCrate = true;

            _reelTween = CreateTween();
            _reelTween.SetPauseMode(Tween.TweenPauseMode.Process);
            _reelTween.TweenProperty(_carouselMenuContainer, "SelectedIndex", FinalIndex, ReelDuration)
                .SetTrans(Tween.TransitionType.Cubic)
                .SetEase(Tween.EaseType.Out);
            _reelTween.Finished += OnReelFinished;
        }

        private void FillReel(List<UpgradeChoice> choices)
        {
            for (int i = 0; i < _buttons.Count; i++)
            {
                UpgradeChoice choice = choices[i] ?? _reward;
                Strategy strategy = choice.Strategy;
                CustomButton btn = _buttons[i];

                btn.SetShader(Colors.Black, choice.Rarity.Color(), 0.1f, true);
                btn.Icon = strategy.ItemIcon;
                btn.Text = $"{strategy.ItemName}\n{strategy.GetDescription()}";
            }
        }

        private void OnReelFinished()
        {
            Inventory?.AddItem(_reward.Strategy);
            _buttons[FinalIndex].PivotOffsetRatio = new Vector2(0.5f, 0.5f);
            _carouselMenuContainer.SmoothingSpeed = 10;
            _carouselMenuContainer.OpacityStrength = 1;
            _carouselMenuContainer.SelectedScale = 1.5f;

            GetTree().CreateTimer(ResultDuration, true).Timeout += Release;
        }

        private void Release()
        {
            if (!IsInstanceValid(this) || !IsInsideTree()) return;

            if (ReturnToPool != null)
            {
                ReturnToPool.Invoke(this);
            }
            else
            {
                Reset();
                QueueFree();
            }
        }
    }
}