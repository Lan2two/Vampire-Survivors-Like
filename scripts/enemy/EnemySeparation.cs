namespace SurvivorsGame
{
    using Godot;
    using System.Collections.Generic;

    public partial class EnemySeparation : Node
    {
        [Export] public float BaseRadius { get; private set; } = 6f;
        [Export] public float SeparationStrength { get; private set; } = 120f;
        [Export(PropertyHint.Range, "1,6,1")] public int Slices { get; private set; } = 3;

        private readonly Dictionary<Vector2I, List<Enemy>> _grid = new();
        private readonly Stack<List<Enemy>> _listPool = new();
        private int _currentSlice = 0;

        public override void _PhysicsProcess(double delta)
        {
            var enemies = Enemy._activeEnemies;
            int count = enemies.Count;
            if (count < 2) return;

            int slices = Mathf.Max(1, Slices);
            _currentSlice = (_currentSlice + 1) % slices;
            float slicedDt = (float)delta * slices;

            foreach (var list in _grid.Values)
            {
                list.Clear();
                _listPool.Push(list);
            }
            _grid.Clear();

            float maxRadius = BaseRadius;
            for (int i = 0; i < count; i++)
            {
                Enemy e = enemies[i];
                if (e.IsActive && e.CurrentRadius > maxRadius)
                {
                    maxRadius = e.CurrentRadius;
                }
            }

            float cellSize = Mathf.Max(1f, maxRadius * 2f);
            float invCellSize = 1f / cellSize;

            for (int i = 0; i < count; i++)
            {
                Enemy e = enemies[i];
                if (!e.IsActive) continue;

                Vector2 pos = e.GlobalPosition;
                Vector2I cell = new(
                    Mathf.FloorToInt(pos.X * invCellSize),
                    Mathf.FloorToInt(pos.Y * invCellSize)
                );

                if (!_grid.TryGetValue(cell, out var bucket))
                {
                    bucket = _listPool.Count > 0 ? _listPool.Pop() : new List<Enemy>(8);
                    _grid[cell] = bucket;
                }
                bucket.Add(e);
            }

            for (int i = _currentSlice; i < count; i += slices)
            {
                Enemy a = enemies[i];
                if (!a.IsActive) continue;

                Vector2 posA = a.GlobalPosition;
                float radA = a.CurrentRadius;
                int cx = Mathf.FloorToInt(posA.X * invCellSize);
                int cy = Mathf.FloorToInt(posA.Y * invCellSize);

                Vector2 push = Vector2.Zero;

                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (!_grid.TryGetValue(new Vector2I(cx + dx, cy + dy), out var bucket))
                            continue;

                        for (int j = 0; j < bucket.Count; j++)
                        {
                            Enemy b = bucket[j];
                            if (a == b) continue;

                            float radB = b.CurrentRadius;
                            float combinedRad = radA + radB;
                            float combinedRadSq = combinedRad * combinedRad;

                            Vector2 diff = posA - b.GlobalPosition;
                            float distSq = diff.LengthSquared();

                            if (distSq < combinedRadSq)
                            {
                                float massRatio = radB / (radA + radB);

                                if (distSq > 0.0001f)
                                {
                                    float dist = Mathf.Sqrt(distSq);
                                    float weight = (1f - (dist / combinedRad)) * (massRatio * 2f);
                                    push += diff / dist * weight;
                                }
                                else
                                {
                                    float angle = i * 2.39996f % Mathf.Tau;
                                    push += Vector2.Right.Rotated(angle) * (massRatio * 2f);
                                }
                            }
                        }
                    }
                }

                if (push != Vector2.Zero)
                {
                    a.GlobalPosition += push * SeparationStrength * slicedDt;
                }
            }
        }
    }
}
