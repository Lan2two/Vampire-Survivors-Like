namespace SurvivorsGame
{
    using Godot;

    [GlobalClass]
    public partial class BurstSpreadPattern : FirePattern
    {
        public override void Execute(LauncherContext ctx)
        {
            if (ctx.ActiveConfig == null || ctx.BulletPool == null) return;

            int burstCount = Mathf.Max(1, (int)ctx.ActiveConfig.GetStat("Burst").CalculateFinal());
            float burstInterval = ctx.ActiveConfig.GetStat("BurstInterval").CalculateFinal();
            float halfSpread = ctx.ActiveConfig.GetStat("Spread").CalculateFinal() / 2f;
            int sign = 1;
            int generation = ctx.SpawnGeneration;
            SceneTree tree = ctx.Launcher.GetTree();

            for (int i = 0; i < burstCount; i++)
            {
                foreach (Marker2D shootPoint in ctx.ShootPoints)
                {
                    float delay = burstInterval * i;
                    int currentSign = sign;
                    sign *= -1;

                    if (delay <= 0f)
                    {
                        SpawnBullet(ctx, halfSpread, currentSign, shootPoint);
                    }
                    else
                    {
                        tree.CreateTimer(delay, false).Timeout += () =>
                        {
                            if (!IsInstanceValid(ctx.Launcher) || generation != ctx.SpawnGeneration) return;
                            SpawnBullet(ctx, halfSpread, currentSign, shootPoint);
                        };
                    }
                }
            }
        }

        private static void SpawnBullet(LauncherContext ctx, float halfSpread, int sign, Marker2D shootPoint)
        {
            if (ctx.BulletPool == null) return;

            float spread = (float)GD.RandRange(0.0, halfSpread);
            Projectile attack = ctx.BulletPool.Get();
            attack.Config = ctx.ActiveConfig;
            attack.GlobalPosition = shootPoint.GlobalPosition;
            attack.GlobalRotation = shootPoint.GlobalRotation + (spread * sign);
            attack.ReturnToPool = ctx.ReturnToPool;

            ctx.OnProjectileSpawned?.Invoke();
            attack.OnSpawn();
        }
    }
}