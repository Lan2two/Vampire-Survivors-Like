namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Threading.Tasks;

    public sealed class PrewarmBudget
    {
        private readonly SceneTree _tree;
        private readonly ulong _budgetUsec;
        private readonly Action<float> _onProgress;

        private ulong _frameStartUsec;
        private int _total;
        private int _done;
        private float _reported;

        public PrewarmBudget(SceneTree tree, double maxMsPerFrame, Action<float> onProgress)
        {
            _tree = tree;
            _budgetUsec = (ulong)(maxMsPerFrame * 1000.0);
            _onProgress = onProgress;
            _frameStartUsec = Time.GetTicksUsec();
        }

        public int Total => _total;

        public void AddWork(int Count)
        {
            if (Count > 0)
            {
                _total += Count;
            }
        }

        public async Task StepAsync()
        {
            _done++;
            if (Time.GetTicksUsec() - _frameStartUsec < _budgetUsec) return;

            Report();
            await _tree.ToSignal(_tree, SceneTree.SignalName.ProcessFrame);
            _frameStartUsec = Time.GetTicksUsec();
        }


        public void Report()
        {
            float ratio = _total > 0 ? Mathf.Clamp((float)_done / _total, 0f, 1f) : 1f;
            _reported = Mathf.Max(_reported, ratio);
            _onProgress?.Invoke(_reported);
        }
    }
}