namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public partial class SceneLoader : CanvasLayer
    {
        public static SceneLoader Instance { get; private set; }

        private ColorRect _colorRect;
        private AnimationPlayer _animationPlayer;
        private AnimationPlayer _loadAnimation;
        private ProgressBar _progressBar;

        private Godot.Collections.Array _progress = new();
        private bool _useSubThreads = false;
        private string _targetScenePath;
        private bool _isLoading = false;
        private bool _isPrewarming = false;
        private bool _prewarmPools;
        private double _targetProgress = 0.0;
        private PackedScene _loadedScene;

        private const int MaxPrewarmPasses = 4;

        public override void _Ready()
        {
            _colorRect = GetNodeOrNull<ColorRect>("ColorRect");
            _animationPlayer = GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
            _loadAnimation = GetNodeOrNull<AnimationPlayer>("LoadAnimation");
            _progressBar = GetNodeOrNull<ProgressBar>("ProgressBar");

            if (_animationPlayer == null)
            {
                GD.PrintErr("SceneLoader: AnimationPlayer not found.");
                return;
            }

            Instance = this;
            SetProcess(false);
        }

        public override void _ExitTree()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void LoadScene(string targetScene, bool prewarmPools = false)
        {
            if (_isLoading) return;

            if (string.IsNullOrWhiteSpace(targetScene))
            {
                GD.PrintErr("SceneLoader: Scene path is empty.");
                return;
            }

            if (!IsInstanceValid(_animationPlayer))
            {
                GD.PrintErr("SceneLoader: Cannot load a scene without an AnimationPlayer.");
                return;
            }

            _targetScenePath = targetScene;
            _prewarmPools = prewarmPools;
            _targetProgress = 0.0;

            Error err = ResourceLoader.LoadThreadedRequest(
                _targetScenePath,
                "",
                _useSubThreads,
                ResourceLoader.CacheMode.Reuse
            );

            if (err == Error.Ok)
            {
                _isLoading = true;
                _isPrewarming = false;

                if (_progressBar != null)
                {
                    _progressBar.Visible = true;
                    _progressBar.Value = 0;
                }

                _colorRect.MouseFilter = Control.MouseFilterEnum.Stop;
                _animationPlayer.Play("fade");
                _loadAnimation?.Play("load");
                SetProcess(true);
            }
            else
            {
                GD.PrintErr($"SceneLoader: Failed to start loading '{_targetScenePath}'. Error: {err}");
            }
        }

        public override void _Process(double delta)
        {
            if (_progressBar != null)
            {
                _progressBar.Value = Mathf.Lerp(_progressBar.Value, _targetProgress, delta * 10.0);
            }

            if (_loadedScene != null) return;

            ResourceLoader.ThreadLoadStatus status = ResourceLoader.LoadThreadedGetStatus(_targetScenePath, _progress);

            switch (status)
            {
                case ResourceLoader.ThreadLoadStatus.InProgress:
                    float rawPct = _progress.Count > 0 ? (float)_progress[0] * 100f : 0f;
                    _targetProgress = _prewarmPools ? rawPct * 0.5f : rawPct;
                    break;

                case ResourceLoader.ThreadLoadStatus.Loaded:
                    _loadedScene = ResourceLoader.LoadThreadedGet(_targetScenePath) as PackedScene;
                    if (_loadedScene == null)
                    {
                        GD.PrintErr($"SceneLoader: Loaded resource is not a PackedScene: {_targetScenePath}");
                        CancelLoad();
                        break;
                    }
                    _ = FinishLoadingAsync();
                    break;

                case ResourceLoader.ThreadLoadStatus.Failed:
                case ResourceLoader.ThreadLoadStatus.InvalidResource:
                    GD.PrintErr($"SceneLoader: Failed to load scene '{_targetScenePath}'. Status: {status}");
                    CancelLoad();
                    if (_progressBar != null) _progressBar.Visible = false;
                    break;
            }
        }

        private async Task FinishLoadingAsync()
        {
            try
            {
                PoolManager.Instance?.ClearAllPools();

                _targetProgress = _prewarmPools ? 50.0 : 100.0;

                if (_animationPlayer.IsPlaying())
                {
                    await ToSignal(_animationPlayer, AnimationMixer.SignalName.AnimationFinished);
                }

                if (!_prewarmPools)
                {
                    await WaitForProgressBarAsync();
                    await HideLoadingBarAsync();
                    SetProcess(false);
                }

                ChangeToLoadedScene();
            }
            catch (Exception exception)
            {
                GD.PrintErr($"SceneLoader: loading '{_targetScenePath}' failed. {exception.Message}");
                CancelLoad();
            }
        }

        private async Task WaitForProgressBarAsync()
        {
            _targetProgress = 100.0;

            if (_progressBar == null) return;

            double elasped = 0.0;
            while (_progressBar.Value < 99.5 && elasped < 0.5)
            {
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                elasped += GetProcessDeltaTime();
            }
            _progressBar.Value = 100;
        }

        private async Task HideLoadingBarAsync()
        {
            if (_loadAnimation == null || !_loadAnimation.HasAnimation("load")) return;

            _colorRect.MouseFilter = Control.MouseFilterEnum.Ignore;
            _loadAnimation.PlayBackwards("load");
            await ToSignal(_loadAnimation, AnimationMixer.SignalName.AnimationFinished);
        }

        private async Task RevealAfterPrewarmAsync()
        {
            SceneTree tree = GetTree();

            bool wasPaused = tree.Paused;
            tree.Paused = true;

            try
            {
                await PrewarmLiveSceneAsync();
                await WaitForProgressBarAsync();
                await HideLoadingBarAsync();
            }
            catch (Exception exception)
            {
                GD.PrintErr($"Sceneloader: prewarming failed, continuing without it. {exception.Message}");
            }
            finally
            {
                tree.Paused = wasPaused;
                SetProcess(false);
                _loadedScene = null;
                _isLoading = false;
                _isPrewarming = false;
                _colorRect.MouseFilter = Control.MouseFilterEnum.Ignore;
                _animationPlayer.PlayBackwards("fade");
            }
        }

        private async Task PrewarmLiveSceneAsync()
        {
            PoolManager pools = PoolManager.Instance;
            Node sceneRoot = GetTree().CurrentScene;
            if (pools == null || sceneRoot == null) return;

            _isPrewarming = true;

            double budgetMs = 6.0;
            PrewarmBudget budget = new(GetTree(), budgetMs, ratio =>
            {
                _targetProgress = 50.0 + (ratio * 50.0);
            });

            for (int pass = 0; pass < MaxPrewarmPasses; pass++)
            {
                int totalBefore = budget.Total;

                List<(PackedScene scene, int count)> requirements = new();
                CollectPrewarmRequirements(sceneRoot, requirements);
                if (requirements.Count == 0) break;

                await pools.PrewarmAsync(requirements, sceneRoot, budget);

                if (budget.Total == totalBefore) break;
            }

            budget.Report();
            _isPrewarming = false;
        }

        private static void CollectPrewarmRequirements(Node node, List<(PackedScene, int)> results)
        {
            if (node is IPoolPrewarmer prewarmer)
            {
                results.AddRange(prewarmer.GetPoolRequirements());
            }

            foreach (Node child in node.GetChildren())
            {
                CollectPrewarmRequirements(child, results);
            }
        }

        private void ChangeToLoadedScene()
        {
            if (_loadedScene == null) return;

            SceneTree tree = GetTree();
            tree.SceneChanged += OnSceneChanged;
            tree.Paused = false;

            Error error = tree.ChangeSceneToPacked(_loadedScene);
            if (error != Error.Ok)
            {
                tree.SceneChanged -= OnSceneChanged;
                GD.PrintErr($"SceneLoader: Failed to change to scene '{_targetScenePath}'. Error: {error}");
                CancelLoad();
            }
        }

        private void OnSceneChanged()
        {
            GetTree().SceneChanged -= OnSceneChanged;

            if (_prewarmPools)
            {
                _ = RevealAfterPrewarmAsync();
                return;
            }
            SetProcess(false);
            _loadedScene = null;
            _isLoading = false;
            _isPrewarming = false;
            _animationPlayer.PlayBackwards("fade");
        }

        private void CancelLoad()
        {
            SetProcess(false);
            _loadedScene = null;
            _isLoading = false;
            _isPrewarming = false;
            _animationPlayer.PlayBackwards("fade");
        }
    }
}
