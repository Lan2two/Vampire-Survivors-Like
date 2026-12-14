namespace SurvivorsGame
{
    using Godot;
    public partial class Camera2d : Camera2D
    {
        [Export] public float Decay = 0.8f;
        [Export] public Vector2 MaxOffset = new(32f, 24f);
        [Export] public float MaxRoll = 0.05f;
        [Export] public float NoiseSpeed = 50f;

        private float _trauma = 0f;
        private float _traumaPower = 2;
        private float _noiseY = 0f;
        private readonly FastNoiseLite _noise = new();

        public override void _Ready()
        {
            _noise.Seed = (int)GD.Randi();
            _noise.Frequency = 0.5f;
        }

        public void AddTrauma(float amount)
        {
            _trauma = Mathf.Min(_trauma + amount, 1f);
        }

        public override void _Process(double delta)
        {
            if (_trauma > 0f)
            {
                _trauma = Mathf.Max(_trauma - Decay * (float)delta, 0f);
                Shake((float)delta);
            }
            else if (Offset != Vector2.Zero || Rotation != 0f)
            {
                Offset = Vector2.Zero;
                Rotation = 0f;
            }
        }

        private void Shake(float delta)
        {
            float amount = Mathf.Pow(_trauma, _traumaPower);
            _noiseY += delta * 100f;

            Rotation = MaxRoll * amount * _noise.GetNoise2D(_noise.Seed, _noiseY);
            Offset = new Vector2(
                MaxOffset.X * amount * _noise.GetNoise2D(_noise.Seed * 2, _noiseY),
                MaxOffset.Y * amount * _noise.GetNoise2D(_noise.Seed * 3, _noiseY)
            );
        }
    }
}