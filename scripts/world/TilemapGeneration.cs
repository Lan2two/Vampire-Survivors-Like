namespace SurvivorsGame
{
    using Godot;
    using System;

    public partial class TilemapGeneration : Node2D
    {
        [Export] public PackedScene ChunkScene { get; set; }
        [Export] public Node2D Target { get; set; }
        [Export] public Vector2 ChunkSize { get; set; } = new Vector2(4416, 2272);

        private readonly Node2D[,] _chunks = new Node2D[3, 3];
        private Vector2I _currentCenterCell = new(int.MaxValue, int.MaxValue);

        public override void _Ready()
        {
            for (int x = 0; x < 3; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    Node2D chunk = ChunkScene.Instantiate<Node2D>();
                    AddChild(chunk);
                    _chunks[x, y] = chunk;
                }
            }
            UpdateGrid(Vector2I.Zero);
        }

        public override void _Process(double delta)
        {
            if (Target == null) return;

            Vector2I playerCell = new(
                Mathf.RoundToInt(Target.GlobalPosition.X / ChunkSize.X),
                Mathf.RoundToInt(Target.GlobalPosition.Y / ChunkSize.Y)
            );

            if (playerCell != _currentCenterCell)
            {
                UpdateGrid(playerCell);
            }
        }


        private void UpdateGrid(Vector2I centercell)
        {
            _currentCenterCell = centercell;

            for (int x = 0; x < 3; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    Vector2I cellcoord = centercell + new Vector2I(x - 1, y - 1);
                    _chunks[x, y].GlobalPosition = new Vector2(
                        cellcoord.X * ChunkSize.X,
                        cellcoord.Y * ChunkSize.Y
                    );
                }
            }
        }
    }
}