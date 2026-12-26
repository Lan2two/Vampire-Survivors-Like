namespace SurvivorsGame
{
    using System.Collections.Generic;
    using Godot;

    [GlobalClass]
    public partial class BurstSpreadPattern : FirePattern
    {
        public override void Execute(LauncherContext ctx)
        {
            if (ctx.ActiveConfig == null || ctx.BulletPool == null) return;

            IReadOnlyList<Marker2D> shootPoints = ctx.ShootPoints;
            int burstCount = Mathf.Max(1, (int)ctx.ActiveConfig.GetStat("Burst").CalculateFinal());
            float burstInterval = ctx.ActiveConfig.GetStat("BurstInterval").CalculateFinal();
            float shootPointInterval = ctx.ActiveConfig.GetStat("ShootPointInterval").CalculateFinal();
            float halfSpread = ctx.ActiveConfig.GetStat("Spread").CalculateFinal() / 2f;

            int sign = 1;
            int generation = ctx.SpawnGeneration;
            SceneTree tree = ctx.Launcher.GetTree();

            for (int i = 0; i < shootPoints.Count; i++)
            {
                Marker2D point = shootPoints[i];
                float shootPointDelay = shootPointInterval * i;

                void BurstFire()
                {
                    if (!IsInstanceValid(ctx.Launcher) || !IsInstanceValid(point) || generation != ctx.SpawnGeneration) return;
                    for (int j = 0; j < burstCount; j++)
                    {
                        float burstDelay = burstInterval * j;
                        int currentSign = sign;
                        sign *= -1;

                        if (burstDelay <= 0f)
                        {
                            SpawnBullet(ctx, halfSpread, currentSign, shootPoints[i]);
                        }
                        else
                        {
                            tree.CreateTimer(burstDelay, false).Timeout += () =>
                            {
                                if (!IsInstanceValid(ctx.Launcher) || !IsInstanceValid(point) || generation != ctx.SpawnGeneration) return;
                                SpawnBullet(ctx, halfSpread, currentSign, shootPoints[i]);
                            };
                        }
                    }
                }

                if (shootPointDelay <= 0f)
                {
                    BurstFire();
                }
                else
                {
                    tree.CreateTimer(shootPointDelay, false).Timeout += BurstFire;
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