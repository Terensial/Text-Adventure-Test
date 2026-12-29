using System;
using System.Collections.Generic;


namespace Text_Adventure_Test
{
    internal class EnemySpawn
    {
        public Program.EnemyType type { get; set; }
        public string name { get; set; }
        public int? healthOverride { get; set; }
        public int? damageOverride { get; set; }
        public int[] shieldPointOverride { get; set; }
        public int[] healingRangeOverride { get; set; }
        public double[] aiActionProbabilitiesOverride { get; set; }


        // Constructor for EnemySpawn, allowing for optional overrides stats.
        public EnemySpawn(
            Program.EnemyType type,
            string name,
            int? health = null,
            int? damage = null,
            int[] shieldPointRange = null,
            int[] healingRange = null,
            double[] aiActionProbabilities = null)
        {
            this.type = type;
            this.name = name;
            this.healthOverride = health;
            this.damageOverride = damage;
            this.shieldPointOverride = shieldPointRange;
            this.healingRangeOverride = healingRange;
            this.aiActionProbabilitiesOverride = aiActionProbabilities;
        }
    }
    

    internal class Rounds
    {
        public static double endlessScalingFactor = 1.18; // Base Scaling Factor for Endless Mode (18% increase per round)

        public int roundNumber { get; private set; }
        public List<EnemySpawn> enemies { get; private set; }
        public int currencyReward { get; private set; }

        public Rounds(int roundNumber, List<EnemySpawn> enemies, int currencyReward)
        {
            this.roundNumber = roundNumber;
            this.enemies = enemies;
            this.currencyReward = currencyReward;
        }

        public static List<Rounds> GetAllRounds()
        {
            // Note for creating new enemies:
            // EnemySpawn(type, name, healthOverride, damageOverride, shieldPointRange, healingRange, aiActionProbabilities)
            //
            // If you don't want to override a stat, just pass null for that parameter.
            // Base stats: (in order)
            // - health: 35(all types) 500(Boss)
            // - damage: 5(all types) 20(Boss)
            // - shieldPointRange: [5, 20]
            // - healingRange: [1, 15]
            // - healingRange: [30, 80] for healers
            // - aiActionProbabilities: [0.3, 0.2, 0.2, 0.3]
            // - aiActionProbabilities: [0.5, 0.1, 0.1, 0.3] for Boss
            // - aiActionProbabilities: [0.1, 0.2, 0.4, 0.3] for Healer

            return new List<Rounds>
            {
                // Round 1: Basic Peasant Encounter (Tests basic combat mechanics)
                new Rounds(1, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Peasant 1"),
                    new EnemySpawn(Program.EnemyType.Normal, "Peasant 2"),
                }, 150), // 1 Silver 50 Copper

                // Round 2: Guard and Archer (Tests mixed enemy types)
                new Rounds(2, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Guard", 80, 8, new int[] { 10, 25 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Archer", 50, 12, new int[] { 5, 10 }, new int[] { 10, 20 })
                }, 1000), // 10 Silver

                // Round 3: Dual Guards and Archer (Tests multiple enemies with similar stats)
                new Rounds(3, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Guard 1", 80, 8, new int[] { 10, 25 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Guard 2", 80, 8, new int[] { 10, 25 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Archer", 50, 12, new int[] { 5, 10 })
                }, 5000), // 50 Silver

                // Round 4: Farmer Horde (Tests multiple low-health enemies)
                new Rounds(4, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Farmer 1", 50, 8, new int[] { 7, 20 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Farmer 2", 50, 8, new int[] { 7, 20 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Farmer 3", 50, 8, new int[] { 7, 20 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Farmer 4", 50, 8, new int[] { 7, 20 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Farmer 5", 50, 8, new int[] { 7, 20 })
                }, 10000), // 1 Gold

                // Round 5: Knight and Giant (Tests high-health enemies and boss mechanics)
                new Rounds(5, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Knight", 80, 10, new int[] { 30, 50 }),
                    new EnemySpawn(Program.EnemyType.Boss, "Giant", shieldPointRange: new int[] { 10, 25 }, healingRange: new int[] { 0, 10 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Knight 2", 80, 10, new int[] { 30, 50 })
                }, 30000), // 3 Gold

                // Round 6: Healer and Knight (Introduces a new enemy type)
                new Rounds(6, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Healer, "Priest", 130, 2),
                    new EnemySpawn(Program.EnemyType.Normal, "Knight", 150, 10, new int[] { 30, 50 }),
                }, 15000), // 1 Gold 50 Silver

                // Round 7: Elemental Duo
                new Rounds(7, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Water Wizard", 220, 15, new int[] { 5, 30 }, new int[] { 5, 30}),
                    new EnemySpawn(Program.EnemyType.Normal, "Fire Wizard", 150, 30, new int[] { 5, 30 }),
                }, 30000), // 3 Gold

                // Round 8: Elemental Trio (Tests AoE vs. Single-Target priority)
                new Rounds(8, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Earth Golem", 350, 18, new int[] { 25, 45 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Storm Spirit", 260, 32, new int[] { 5, 15 }),
                    new EnemySpawn(Program.EnemyType.Healer, "Frost Priest", 200, 14, new int[] { 15, 30 })
                }, 50000), // 5 Gold

                // Round 9: Royal Vanguard (Multi-type enemies excelling at different roles)
                new Rounds(9, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Royal Paladin", 400, 22, new int[] { 35, 60 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Shadow Assassin", 190, 45, new int[] { 0, 10 }, aiActionProbabilities: new double[] { 0.8, 0.05, 0, 0.15}),
                    new EnemySpawn(Program.EnemyType.Healer, "Royal Priest", 210, 5)
                }, 200000), // 20 Gold

                // Round 10: Campaign Finale (Boss + Twin Elemental Guards)
                new Rounds(10, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Void Acolyte", 350, 25, new int[] { 15, 30 }),
                    new EnemySpawn(Program.EnemyType.Boss, "Archmage Malakor", 1260, 38, new int[] { 20, 45 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Void Acolyte 2", 350, 25, new int[] { 15, 30 })
                }, 500000), // 50 Gold
            };
        }

        private static Random rng = new Random();

        private static string[] endlessAdjectives = { "Corrupted", "Abyssal", "Ancient", "Frenzied", "Void-Touched", "Ascended" };
        private static string[] endlessMonsters = { "Knight", "Wizard", "Golem", "Slime", "Assassin", "Wraith", "Dragonkin" };

        public static Rounds GenerateEndlessRound(int roundNumber)
        {
            int endlessLevel = roundNumber - 10; // Round 11 = 1, Round 12 = 2, etc.
            double scale = Math.Pow(endlessScalingFactor, endlessLevel);

            // Every 5th endless round (15, 20, 25...) spawns a Boss + 2 minions; otherwise 2-4 normal enemies
            bool isBossWave = roundNumber % 5 == 0;
            int enemyCount = isBossWave ? 3 : rng.Next(2, 5);

            List<EnemySpawn> enemies = new List<EnemySpawn>();

            for (int i = 0; i < enemyCount; i++)
            {
                string adj = endlessAdjectives[rng.Next(endlessAdjectives.Length)];
                string mon = endlessMonsters[rng.Next(endlessMonsters.Length)];

                if (isBossWave && i == 1)
                {
                    int bossHp = Convert.ToInt32(950 * scale);
                    int bossDmg = Convert.ToInt32(38 * scale);
                    int[] bossSp = new int[] { Convert.ToInt32(20 * scale), Convert.ToInt32(45 * scale) };

                    enemies.Add(new EnemySpawn(Program.EnemyType.Boss, $"{adj} Overlord", bossHp, bossDmg, bossSp));
                }
                else
                {
                    int hp = Convert.ToInt32(rng.Next(160, 241) * scale);
                    int dmg = Convert.ToInt32(rng.Next(22, 36) * scale);
                    int minSp = Convert.ToInt32(rng.Next(10, 26) * scale);
                    int maxSp = Convert.ToInt32(rng.Next(30, 51) * scale);

                    enemies.Add(new EnemySpawn(Program.EnemyType.Normal, $"{adj} {mon} {i + 1}", hp, dmg, new int[] { minSp, maxSp }));
                }
            }

            int reward = Convert.ToInt32(500000 * scale);
            return new Rounds(roundNumber, enemies, reward);
        }

    }
}
