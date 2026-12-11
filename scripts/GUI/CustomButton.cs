namespace SurvivorsGame
{
    using Godot;
    using System;
    [GlobalClass]
    public partial class CustomButton : Button
    {
        public event Action<CustomButton> CustomButtonPressed;
        public event Action<CustomButton> CustomButtonHovered;

        private float _initialRotation;
        private Vector2 _initialScale;

        private Tween _scaleTween;
        private Tween _rotationTween;

        public override void _Ready()
        {
            _initialRotation = Rotation;
            _initialScale = Scale;

            Pressed += OnButtonPressed;
            MouseEntered += OnMouseEntered;
            FocusEntered += OnFocusEntered;
        }

        private void OnButtonPressed()
        {
            AnimateButtonScale(new Vector2(.9f, .9f));
            CustomButtonPressed?.Invoke(this);
        }

        private void OnMouseEntered()
        {
            CustomButtonHovered?.Invoke(this);
            GrabFocus();
        }

        private void OnFocusEntered()
        {
            AnimateButtonRotation(Rotation + .1f, 1);
        }

        public void SetShader(Color targetColor, Color replacementColor, float threshold, bool enable = false)
        {
            ShaderMaterial shader = (ShaderMaterial)Material;
            shader.SetShaderParameter("TargetColor", targetColor);
            shader.SetShaderParameter("ReplacementColor", replacementColor);
            shader.SetShaderParameter("Threshold", threshold);
            shader.SetShaderParameter("Enable", enable);
        }

        public void AnimateButtonRotation(float targetRotation, double duration = 0.085f)
        {
            if (_rotationTween != null && IsInstanceValid(_rotationTween))
            {
                _rotationTween.Kill();
            }

            _rotationTween = CreateTween();

            _rotationTween.TweenProperty(this, new NodePath(Control.PropertyName.Rotation.ToString()), _initialRotation, duration)
            .From(targetRotation)
            .SetTrans(Tween.TransitionType.Elastic)
            .SetEase(Tween.EaseType.Out);

            _rotationTween.Finished += () => _rotationTween = null;
        }

        public void AnimateButtonScale(Vector2 targetScale, double duration = 0.085f)
        {
            if (_scaleTween != null)
            {
                _scaleTween.Kill();
                _scaleTween = null;
            }
            _scaleTween = CreateTween();
            _scaleTween.TweenMethod(
                Callable.From<Vector2>((currentScale) => Scale = currentScale),
                _initialScale,
                targetScale,
                duration
            ).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
            _scaleTween.Finished += () =>
            {
                if (_scaleTween != null)
                {
                    _scaleTween.Dispose();
                    _scaleTween = null;
                }
            };
        }
    }
}