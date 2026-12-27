namespace SurvivorsGame
{
    using Godot;

    public sealed class LauncherPool
    {
        private readonly AttackLauncher _owner;
        private PackedScene _scene;
        private Node _parent;
        private bool _ownsPool;

        public ObjectPool<Projectile> Pool { get; private set; }

        public LauncherPool(AttackLauncher owner) => _owner = owner;

        public bool Ensure(AttackLauncherData data, PackedScene attackScene)
        {
            if (attackScene == null || !_owner.IsInsideTree()) return false;

            if (data.FollowNode)
            {
                Node followNode = ResolveFollowPath(data);
                if (Pool != null && _scene == attackScene && ReferenceEquals(_parent, followNode)) return true;

                Release();
                Pool = new ObjectPool<Projectile>(attackScene, followNode, data.InitialPoolCount);
                _parent = followNode;
                _ownsPool = true;
            }
            else
            {
                if (Pool != null && _scene == attackScene && _parent == null) return true;

                SceneTree tree = _owner.GetTree();
                Node poolParent = tree.CurrentScene ?? tree.Root;
                Release();
                Pool = (ObjectPool<Projectile>)(PoolManager.Instance?.GetPool(attackScene, poolParent)
                    ?? new ObjectPool<Projectile>(attackScene, poolParent, 0));
                _parent = null;
                _ownsPool = false;
            }

            _scene = attackScene;
            return Pool != null;
        }

        public void Return(Projectile attack) => Pool?.Return(attack);

        public void Release()
        {
            if (_ownsPool) Pool.Clear();
        }

        private Node ResolveFollowPath(AttackLauncherData data)
        {
            NodePath path = data.FollowNodePath;
            if (path == null || path.IsEmpty) return _owner;

            Node node = _owner.GetNodeOrNull(path);
            if (node == null)
            {
                GD.PrintErr($"{_owner.Name}: FollowNodePath '{path}' not found");
                return _owner;
            }
            return node;
        }
    }
}