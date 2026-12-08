namespace SurvivorsGame
{
    using Godot;
    using System;
    [GlobalClass]
    public partial class CustomButton : Button
    {
        public event Action<CustomButton> CustomButtonPressed;
        public event Action<CustomButton> CustomButtonHovered;
        private Tween _tween;

        public override void _Ready()
        {
            Pressed += OnButtonPressed;
            MouseEntered += OnMouseEntered;
        }

        private void OnButtonPressed()
        {
            AnimateButtonScale(new Vector2(.9f, .9f));
            CustomButtonPressed?.Invoke(this);
        }

        private void OnMouseEntered()
        {
            CustomButtonHovered?.Invoke(this);
        }

        public void SetShader(Color targetColor, Color replacementColor, float threshold, bool enable = false)
        {
            ShaderMaterial shader = (ShaderMaterial)Material;
            shader.SetShaderParameter("TargetColor", targetColor);
            shader.SetShaderParameter("ReplacementColor", replacementColor);
            shader.SetShaderParameter("Threshold", threshold);
            shader.SetShaderParameter("Enable", enable);
        }

        public void AnimateButtonScale(Vector2 targetScale, double duration = 0.085f)
        {
            if (_tween != null)
            {
                _tween.Kill();
                _tween = null;
            }
            _tween = CreateTween();
            Vector2 initialScale = Scale;
            _tween.TweenMethod(
                Callable.From<Vector2>((currentScale) => Scale = currentScale),
                initialScale,
                targetScale,
                duration
            ).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
            _tween.Finished += () =>
            {
                if (_tween != null)
                {
                    _tween.Dispose();
                    _tween = null;
                }
            };
        }
    }
}