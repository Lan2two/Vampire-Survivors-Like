namespace SurvivorsGame
{
    using System.Collections.Generic;
    using System.Linq;
    using Godot;
    using Godot.Collections;

    public sealed class ShootPointSet
    {
        private readonly Marker2D _pivot;
        private readonly List<Marker2D> _sceneMarkers = new();
        private readonly List<Marker2D> _extraPool = new();

        public List<Marker2D> Active { get; } = new();

        public ShootPointSet(Marker2D pivot)
        {
            _pivot = pivot;
            if (pivot != null)
            {
                _sceneMarkers.AddRange(pivot.GetChildren().OfType<Marker2D>());
            }
        }

        public void Sync(Array<float> extraAnglesDegrees)
        {
            Active.Clear();
            Active.AddRange(_sceneMarkers);

            if (_pivot == null || extraAnglesDegrees == null || extraAnglesDegrees.Count == 0) return;

            while (_extraPool.Count < extraAnglesDegrees.Count)
            {
                Marker2D marker = new();
                _pivot.AddChild(marker);
                _extraPool.Add(marker);
            }

            Vector2 origin = _sceneMarkers.Count > 0 ? _sceneMarkers[0].GlobalPosition : _pivot.GlobalPosition;
            for (int i = 0; i < extraAnglesDegrees.Count; i++)
            {
                _extraPool[i].GlobalRotation = Mathf.DegToRad(extraAnglesDegrees[i]);
                _extraPool[i].GlobalPosition = origin;
                Active.Add(_extraPool[i]);
            }
        }
    }
}