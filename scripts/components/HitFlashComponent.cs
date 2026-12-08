namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class HitFlashComponent : Node
    {
        [Export] AnimatedSprite2D Sprite { get; set; }
        [Export] HealthComponent HealthComponent { get; set; }
        [Export] Color FlashColor { get; set; } = new Color(1, 0, 0); // Red flash color
        [Export] float HitFlashDuration { get; set; } = 0.1f;
        [Export] float HealFlashDuartion { get; set; } = 0.3f;
        private Tween _flashTween;
        public override void _Ready()
        {
            if (Sprite == null)
            {
                GD.PrintErr("Sprite not assigned in HitFlashComponent.");
                return;
            }
            if (HealthComponent == null)
            {
                GD.PrintErr("HealthComponent not assigned in HitFlashComponent.");
                return;
            }
            HealthComponent.FinalDamageEvent += Flash;
        }

        public override void _ExitTree()
        {
            if (HealthComponent != null)
            {
                HealthComponent.FinalDamageEvent -= Flash;
            }
        }


        private void Flash(Attack attackData)
        {
            Color targetColor;
            float targetDuration;
            if (Sprite == null)
            {
                return;
            }
            if (_flashTween != null)
            {
                _flashTween.Dispose();
                _flashTween = null;
            }
            if (attackData.HitFlash == default)
            {
                targetColor = FlashColor;
                targetDuration = HitFlashDuration;
            }
            else
            {
                targetColor = attackData.HitFlash;
                targetDuration = attackData.FlashDuration;
            }
            _flashTween = CreateTween();
            _flashTween.TweenProperty(Sprite, "self_modulate", targetColor, HitFlashDuration)
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.InOut);
            _flashTween.TweenProperty(Sprite, "self_modulate", Colors.White, targetDuration)
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.InOut);

            _flashTween.Finished += () =>
            {
                if (_flashTween != null)
                {
                    _flashTween.Dispose();
                    _flashTween = null;
                }
            };
        }
    }
}
