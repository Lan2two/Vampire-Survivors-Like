namespace SurvivorsGame
{
    using Godot;
    public partial class Camera2d : Camera2D
    {
        [ExportGroup("Shake")]
        [Export] public float Decay = 1.2f;
        [Export] public Vector2 MaxOffset = new(28f, 20f);
        [Export] public float MaxRoll = 0.0f;
        [Export] public float NoiseSpeed = 50f;
        [Export(PropertyHint.Range, "0,1,0.05")] public float MaxTrauma { get; set; } = 0.8f;
        [Export(PropertyHint.Range, "0,2,0.05")] public float ShakeScale { get; set; } = 1f;
        [Export] public float WorldSlashTrauma { get; set; } = 0.8f;

        private float _trauma = 0f;
        private float _traumaPower = 2f;
        private float _noiseY = 0f;
        private readonly FastNoiseLite _noise = new();
        private Vector2 _startingZoom;

        public override void _EnterTree()
        {
            EventBus.ShakeCameraEvent += AddTrauma;
            EventBus.WorldSlashEvent += OnWorldSlash;
        }

        public override void _ExitTree()
        {
            EventBus.ShakeCameraEvent -= AddTrauma;
            EventBus.WorldSlashEvent -= OnWorldSlash;
        }

        public override void _Ready()
        {
            _startingZoom = Zoom;
            ProcessMode = ProcessModeEnum.Always;

            _noise.Seed = (int)GD.Randi();
            _noise.Frequency = 0.5f;

            if (MaxRoll > 0f)
            {
                IgnoreRotation = false;
            }
            UpdateZoom();
        }

        public void AddTrauma(float amount)
        {
            if (!GameSettings.ScreenShake || ShakeScale <= 0f || amount <= 0f) return;

            float target = Mathf.Min(_trauma + amount * ShakeScale, MaxTrauma);
            _trauma = Mathf.Max(_trauma, target);
        }

        private void UpdateZoom()
        {
            Zoom = _startingZoom * (1 + (30 * (GameSettings.Zoom / 100) / 100));
        }

        private void OnWorldSlash() => AddTrauma(WorldSlashTrauma);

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
            _noiseY += delta * NoiseSpeed;

            Vector2 offset = new Vector2(
                MaxOffset.X * amount * _noise.GetNoise2D(0f, _noiseY),
                MaxOffset.Y * amount * _noise.GetNoise2D(100f, _noiseY)
            );

            Offset = offset.Round();
            Rotation = MaxRoll * amount * _noise.GetNoise2D(200f, _noiseY);
        }
    }
}