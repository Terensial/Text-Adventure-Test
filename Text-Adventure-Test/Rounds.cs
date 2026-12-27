using System;
using System.Collections.Generic;


namespace Text_Adventure_Test
{
    internal class EnemySpawn
    {
        public Program.EnemyType type { get; set; }
        public string name { get; set; }
        public bool hasOverrides { get; set; }
        public int healthOverride { get; set; }
        public int damageOverride { get; set; }
        public int[] shieldPointOverride { get; set; }

        public EnemySpawn(Program.EnemyType type, string name)
        {
            this.type = type;
            this.name = name;
            this.hasOverrides = false;
        }

        // Constructor for custom stats
        public EnemySpawn(Program.EnemyType type, string name, int health, int damage, int[] shieldPointRange)
        {
            this.type = type;
            this.name = name;
            this.hasOverrides = true;
            this.healthOverride = health;
            this.damageOverride = damage;
            this.shieldPointOverride = shieldPointRange;
        }
    }

    internal class Rounds
    {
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
            return new List<Rounds>
            {
                new Rounds(1, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Peasant 1"),
                    new EnemySpawn(Program.EnemyType.Normal, "Peasant 2"),
                }, 150),

                new Rounds(2, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Guard", 80, 8, new int[] { 10, 25 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Archer", 50, 12, new int[] { 5, 10 })
                }, 1000),

                new Rounds(3, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Guard 1", 80, 8, new int[] { 10, 25 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Guard 2", 80, 8, new int[] { 10, 25 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Archer", 50, 12, new int[] { 5, 10 })
                }, 5000),

                new Rounds(4, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Farmer 1", 50, 8, new int[] { 10, 20 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Farmer 2", 50, 8, new int[] { 10, 20 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Farmer 3", 50, 8, new int[] { 10, 20 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Farmer 4", 50, 8, new int[] { 10, 20 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Farmer 5", 50, 8, new int[] { 10, 20 })
                }, 10000),

                new Rounds(5, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Knight", 80, 10, new int[] { 30, 50 }),
                    new EnemySpawn(Program.EnemyType.Boss, "Giant", 500, 20, new int[] { 10, 20 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Knight", 80, 10, new int[] { 10, 20 })
                }, 30000),

                new Rounds(6, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Fire Bat", 150, 10, new int[] { 5, 20 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Lava Slime", 100, 20, new int[] { 5, 20 })
                }, 15000),

                new Rounds(7, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Water Wizard", 175, 15, new int[] { 5, 30 }),
                    new EnemySpawn(Program.EnemyType.Normal, "Fire Wizard", 100, 30, new int[] { 5, 30 }),
                }, 30000),
            };
        }
    }
}
