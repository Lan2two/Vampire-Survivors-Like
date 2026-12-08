namespace SurvivorsGame
{
    using Godot;
    using System;

    public partial class StatsDisplay : Panel
    {
        private Label _statsLabel;
        private Player _player;

        public override void _Ready()
        {
            _statsLabel = GetNodeOrNull<Label>("%StatsLabel");
            _player = this.GetPlayer();
            if (_statsLabel == null)
            {
                GD.PrintErr("StatsLabel not found in StatsDisplay");
                return;
            }
            if (_player == null)
            {
                GD.PrintErr("Player not found in StatsDisplay");
                return;
            }
            GameScene.GameOverEvent += OnGameOver;
        }

        public override void _ExitTree()
        {
            GameScene.GameOverEvent -= OnGameOver;
        }

        private void OnGameOver()
        {
            TimeSpan time = TimeSpan.FromSeconds(Stats.CurrentData.Seconds);
            string[] stats =
            [
                $"Time Elapsed: {time.Hours:D2}:{time.Minutes:D2}:{time.Seconds:D2}",
                $"Coins Collected: {Stats.CurrentData.Coins}",
                $"Enemies Killed: {Stats.CurrentData.EnemiesKilled}",
                $"Level: {Stats.CurrentData.Level}",
                $"XP Collected: {(int)Stats.CurrentData.TotalXP}",
                $"Damage Dealt: {(int)Stats.CurrentData.DamageDealt}",
                $"Damage Taken: {(int)Stats.CurrentData.DamageTaken}",
                $"Health Healed: {(int)Stats.CurrentData.HealthHealed}",
                $"Max Health: {(int)_player.HealthComponent.MaxHealth}",
                $"Max Speed: {(int)_player.VelocityComponent.MaxSpeed}",
                $"Campfires Lit: {Stats.CurrentData.CampfiresLit}"
            ];
            _statsLabel.Text = string.Join(System.Environment.NewLine, stats);
        }

    }
}