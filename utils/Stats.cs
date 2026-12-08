namespace SurvivorsGame
{
    using Godot;
    using System;
    public partial class Stats : Node
    {
        public static event Action EnemyDied;

        public class Data
        {
            public int Coins;
            public float DamageDealt;
            public float DamageTaken;
            public float HealthHealed;
            private int _enemiesKilled;
            public int EnemiesKilled
            {
                get => _enemiesKilled;
                set
                {
                    if (_enemiesKilled != value)
                    {
                        _enemiesKilled = value;
                        EnemyDied?.Invoke();
                    }
                }
            }
            public int Seconds;
            public int CampfiresLit;
            public int Level;
            public float TotalXP;
        }
        public static Data CurrentData = new Data();
        public static Data SavedData = new Data();

        public static void ResetValues()
        {
            CurrentData = new Data();
            SavedData = new Data();
        }

        public static void FlushToSave()
        {
            int deltaSeconds = CurrentData.Seconds - SavedData.Seconds;
            int deltaKills = CurrentData.EnemiesKilled - SavedData.EnemiesKilled;
            int deltaDamageDealt = (int)CurrentData.DamageDealt - (int)SavedData.DamageDealt;
            int deltaDamageTaken = (int)CurrentData.DamageTaken - (int)SavedData.DamageTaken;
            int deltaHealthHealed = (int)CurrentData.HealthHealed - (int)SavedData.HealthHealed;
            int deltaCampfiresLit = CurrentData.CampfiresLit - SavedData.CampfiresLit;
            int deltaTotalXp = (int)CurrentData.TotalXP - (int)SavedData.TotalXP;
            int deltaCoins = CurrentData.Coins - SavedData.Coins;

            if (deltaSeconds <= 0 && deltaKills <= 0 && deltaDamageDealt <= 0 &&
                deltaDamageTaken <= 0 && deltaHealthHealed <= 0 && deltaCampfiresLit <= 0 &&
                deltaTotalXp <= 0 && deltaCoins <= 0)
            {
                return;
            }

            GameSaveData save = SaveSystem.Load<GameSaveData>();
            save.TotalSeconds += deltaSeconds;
            save.TotalKills += deltaKills;
            save.TotalDamageDealt += deltaDamageDealt;
            save.TotalDamageTaken += deltaDamageTaken;
            save.TotalHealthHealed += deltaHealthHealed;
            save.TotalCampfiresLit += deltaCampfiresLit;
            save.TotalTotalXp += deltaTotalXp;
            save.Coins += deltaCoins;
            save.TotalCoins += deltaCoins;
            SaveSystem.Save(save);

            SavedData.Seconds += deltaSeconds;
            SavedData.EnemiesKilled += deltaKills;
            SavedData.DamageDealt += deltaDamageDealt;
            SavedData.DamageTaken += deltaDamageTaken;
            SavedData.HealthHealed += deltaHealthHealed;
            SavedData.CampfiresLit += deltaCampfiresLit;
            SavedData.TotalXP += deltaTotalXp;
            SavedData.Coins += deltaCoins;
        }

    }
}