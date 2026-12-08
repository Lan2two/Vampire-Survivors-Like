namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Linq;


    public partial class Trail : Line2D
    {
        [Export] bool Fade { get; set; } = true;
        [Export] float TrailDuration { get; set; } = .5f;
        [Export] int TrailPoints { get; set; } = 20;
        private float _startingModulateA;
        private Node2D _parent;
        private SceneTree _tree;
        public override void _Ready()
        {
            _parent = GetParent() as Node2D;
            _tree = GetTree();
            TopLevel = true;
            _startingModulateA = SelfModulate.A;
            _parent.TreeExiting += OnParentExiting;
        }

        public override void _ExitTree()
        {
            base._ExitTree();
        }

        private void OnParentExiting()
        {
            _parent?.RemoveChild(this);
            _tree.CurrentScene.CallDeferred(Node.MethodName.AddChild, this);
            Fade = true;
        }

        public override void _Process(double delta)
        {

            if (Fade || !IsInstanceValid(_parent))
            {
                Color currentModulate = SelfModulate;
                currentModulate.A = Mathf.Max(0, currentModulate.A - (float)(_startingModulateA / TrailDuration * delta));
                SelfModulate = currentModulate;
                if (SelfModulate.A <= 0)
                {
                    QueueFree();
                }
            }
            if (IsInstanceValid(_parent))
            {
                AddPoint(_parent.GlobalPosition);
                if (Points.Count() > TrailPoints)
                {
                    RemovePoint(0);
                }
            }
        }
    }
}
