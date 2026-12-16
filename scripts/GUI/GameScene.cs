

namespace SurvivorsGame
{
    using System;

    using Godot;
    using Godot.Collections;
    public partial class GameScene : Node2D
    {
        [Export] private int AbsorbXpInterval { get; set; } = 100;
        private Control _gameOverNode;
        private Label _gameOverSubLabel;
        private CanvasLayer _hud;
        private Player _player;
        private ColorRect _dim;
        private bool _isChangingScene = false;
        private int _currentInterval = 1;
        private Tween _tween;

        public static event Action GameOverEvent;

        public override void _Ready()
        {
            Reset();

            _hud = GetNodeOrNull<CanvasLayer>("HUD");
            if (_hud != null)
            {
                _gameOverNode = _hud.GetNodeOrNull<Control>("GameOverNode");
                _dim = _hud.GetNodeOrNull<ColorRect>("Dim");
            }
            if (_gameOverNode != null)
            {
                _gameOverSubLabel = _gameOverNode.GetNodeOrNull<Label>("GameOverLabel/GameOverSubLabel");
            }
            if (_hud == null)
            {
                GD.PrintErr("HUD not found in GameScene");
                return;
            }
            if (_gameOverNode == null)
            {
                GD.PrintErr("GameOverNode not found in HUD");
                return;
            }
            if (_gameOverSubLabel == null)
            {
                GD.PrintErr("GameOverSubLabel not found in GameOverNode");
                return;
            }
            if (_dim == null)
            {
                GD.PrintErr("Dim not found in HUD");
                return;
            }
            _player = this.GetPlayer();
            if (_player == null)
            {
                GD.PrintErr("Player not found in GameScene");
                return;
            }
            _player.PlayerDead += PlayerDeath;
            EventBus.InflictStatusEvent += Status;
            GameTime.GameDurationTimeout += GameOver;
        }

        public override void _ExitTree()
        {
            if (IsInstanceValid(_player))
            {
                _player.PlayerDead -= PlayerDeath;
            }
            EventBus.InflictStatusEvent -= Status;
            GameTime.GameDurationTimeout -= GameOver;
        }

        public override void _PhysicsProcess(double delta)
        {
            if (Stats.CurrentData.EnemiesKilled >= AbsorbXpInterval * _currentInterval)
            {
                _currentInterval++;
                Callable.From(() =>
            {
                Array<Node> globalXpOrbs = GetTree().GetNodesInGroup("XpOrbs");
                foreach (XpOrb orbs in globalXpOrbs)
                {
                    orbs.SawPlayer = true;
                }
                //GD.Print("Mass absorb xp");
            }).CallDeferred();
            }
        }

        private void PlayerDeath()
        {
            CallDeferred(MethodName.GameOver, $"You Died");
        }

        private void GameOver(string message)
        {

            if (_isChangingScene || !IsInstanceValid(this) || !IsInsideTree()) return;
            _isChangingScene = true;
            if (_gameOverSubLabel != null)
            {
                _dim.Visible = true;
                _gameOverSubLabel.Text = message;
            }
            if (_gameOverNode != null)
            {
                _gameOverNode.PopTween(ref _tween);
                SaveData();
            }
            GD.Print("GameOver");
            GetTree().CreateTimer(.1).Timeout += PauseGame;
            GameOverEvent?.Invoke();
        }

        private void Status(StatusEffect status)
        {
            foreach (Enemy enemy in Enemy.ActiveEnemies)
            {
                enemy.StatusManager.ApplyStatus(status);
            }
        }

        private void PauseGame()
        {
            GetTree().Paused = true;
        }

        private void Reset()
        {
            Stats.ResetValues();
            Enemy.Alive = 0;
            Enemy.DespawnCounter = 0;
            GetTree().Paused = false;
        }

        public void SaveData()
        {
            Stats.FlushToSave();
        }
    }
}
