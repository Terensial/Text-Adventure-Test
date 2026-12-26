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

        public EnemySpawn(Program.EnemyType type, string name)
        {
            this.type = type;
            this.name = name;
            this.hasOverrides = false;
        }

        // Constructor for custom stats
        public EnemySpawn(Program.EnemyType type, string name, int health, int damage)
        {
            this.type = type;
            this.name = name;
            this.hasOverrides = true;
            this.healthOverride = health;
            this.damageOverride = damage;
        }
    }

    internal class Rounds
    {
        public int roundNumber { get; private set; }
        public List<EnemySpawn> enemies { get; private set; }
        public int goldReward { get; private set; }
        public int silverReward { get; private set; }
        public int copperReward { get; private set; }

        public Rounds(int roundNumber, List<EnemySpawn> enemies, int goldReward, int silverReward, int copperReward)
        {
            this.roundNumber = roundNumber;
            this.enemies = enemies;
            this.goldReward = goldReward;
            this.silverReward = silverReward;
            this.copperReward = copperReward;
        }

        public static List<Rounds> GetAllRounds()
        {
            return new List<Rounds>
            {
                new Rounds(1, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Peasant"),
                    new EnemySpawn(Program.EnemyType.Normal, "Peasant"),
                }, 0, 0, 50),

                new Rounds(2, new List<EnemySpawn>
                {
                    new EnemySpawn(Program.EnemyType.Normal, "Guard", 100, 8),
                    new EnemySpawn(Program.EnemyType.Normal, "Archer", 60, 14)
                }, 0, 1, 20)
            };
        }
    }
}
