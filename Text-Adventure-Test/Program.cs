using System;
using System.Collections.Generic;
using System.Threading;

namespace Text_Adventure_Test
{
    internal class Program
    {
        public enum EnemyType
        {
            Normal,
            Boss
        }
        enum AttackType
        {
            Single,
            Area
        }

        static Random rng = new Random();

        static List<EnemyClass> enemyClasses = new List<EnemyClass>();
        static PlayerClass player = new PlayerClass(100, 10);

        static List<string> playerAttackNames = new List<string>() { "Punch", "Sweep" };
        static List<int> playerAttackCD = new List<int>() { 0, 0 };
        static List<int> playerAttackCDSet = new List<int>() { 1, 3 };
        static List<AttackType> playerAttackTypes = new List<AttackType>() { AttackType.Single, AttackType.Area };

        static int round = 1;

        static void CreateEnemy(EnemyType enemyType, string name)
        {
            int health, damage;
            string type;

            switch (enemyType)
            {
                case EnemyType.Boss:
                    health = 200;
                    damage = 20;
                    type = "Boss";
                    break;
                default:
                    health = 50;
                    damage = 5;
                    type = "Normal";
                    break;
            }

            EnemyClass enemy = new EnemyClass(health, damage, type, name);
            enemyClasses.Add(enemy);
        }
        static void CreateEnemy(EnemyType enemyType, string name, int health, int damage)
        {
            string type;

            switch (enemyType)
            {
                case EnemyType.Boss:
                    type = "Boss";
                    break;
                default:
                    type = "Normal";
                    break;
            }

            EnemyClass enemy = new EnemyClass(health, damage, type, name);
            enemyClasses.Add(enemy);
        }

        static void Main(string[] args)
        {
            List<Rounds> allRounds = Rounds.GetAllRounds();

            foreach (Rounds currentRound in allRounds)
            {
                round = currentRound.roundNumber;
                Console.WriteLine($"=== STARTING ROUND {round} ===");

                Battle(currentRound);

                if (player.health <= 0)
                {
                    Console.WriteLine("Game Over!");
                    break;
                }
            }
        }

        static void ShowStats()
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("=========================================================");
            Console.WriteLine("     STATS");
            Console.WriteLine("=========================================================");
            Console.WriteLine($" HP: {player.health} + {player.shieldPoints} SP / 100, Damage: {player.damage}");
            Console.WriteLine($" Attack Multiplier: {(decimal)player.attackMultiplier}x");
            Console.WriteLine("=========================================================");
            foreach (EnemyClass enemy in enemyClasses)
            {
                Console.WriteLine($" {enemy.type} | \"{enemy.name}\"");
                Console.WriteLine($" HP: {enemy.health} + {enemy.shieldPoints} SP");
                Console.WriteLine();
            }

            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Battle(Rounds currentRound)
        {
            enemyClasses.Clear();

            // Spawn enemies from the Rounds object
            foreach (EnemySpawn spawn in currentRound.enemies)
            {
                if (spawn.hasOverrides)
                    CreateEnemy(spawn.type, spawn.name, spawn.healthOverride, spawn.damageOverride);
                else
                    CreateEnemy(spawn.type, spawn.name);
            }

            ShowStats();

            int turnOrder = 0;

            while (enemyClasses.Count > 0)
            {
                if (turnOrder == 0)
                {
                    Console.WriteLine(" > Player's turn");

                    Console.WriteLine("1. Attack");
                    Console.WriteLine("2. Heal");
                    Console.WriteLine("3. Defend");
                    Console.WriteLine("4. Strengthen");

                    string input = Console.ReadLine();
                    if (input == "1")
                    {
                        TextSets.BackLine(20, 5);
                        for (int i = 0; i < playerAttackNames.Count; i++)
                        {
                            Console.WriteLine(playerAttackCD[i] == 0 ? 
                                $"{i + 1}. {playerAttackNames[i]} | Available" : 
                                $"{i + 1}. {playerAttackNames[i]} | {playerAttackCD[i]} turns left"
                                );
                        }
                        Console.WriteLine("What attack? \nInput \'q\' to quit");

                        int weaponIndex = TextSets.ReadLineToString(playerAttackNames, true);

                        if (weaponIndex == -1)
                            continue;


                        if (playerAttackTypes[weaponIndex] == AttackType.Single)
                        {
                            int playerTotalDamage = Convert.ToInt32(player.damage * player.attackMultiplier);

                            TextSets.BackLine(30, 5);
                            Console.WriteLine($" > using: {playerAttackNames[weaponIndex]}");
                            Console.WriteLine("Which enemy?");

                            int enemyIndex = TextSets.ReadLineToString(enemyClasses, false);

                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine($"You dealt {playerTotalDamage} to {enemyClasses[enemyIndex].name}!");

                            if (enemyClasses[enemyIndex].shieldPoints == 0)
                            {
                                Console.WriteLine($"{enemyClasses[enemyIndex].health} HP -> " +
                                    $"{enemyClasses[enemyIndex].health - playerTotalDamage} HP");
                            }
                            else
                            {
                                Console.WriteLine($"{enemyClasses[enemyIndex].shieldPoints} SP -> " +
                                    $"{enemyClasses[enemyIndex].shieldPoints - playerTotalDamage} SP");

                                if (enemyClasses[enemyIndex].shieldPoints - playerTotalDamage < 0)
                                {
                                    Console.WriteLine($"{enemyClasses[enemyIndex].health} HP -> " +
                                        $"{enemyClasses[enemyIndex].health + (enemyClasses[enemyIndex].shieldPoints - playerTotalDamage)} HP");
                                }
                            }

                            player.Attack(enemyClasses[enemyIndex]);
                        }
                        else if (playerAttackTypes[weaponIndex] == AttackType.Area)
                        {
                            int playerTotalDamage = Convert.ToInt32(player.damage / 1.5 * player.attackMultiplier);

                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine($"You dealt {playerTotalDamage} to all enemies!");
                            foreach (EnemyClass enemy in enemyClasses)
                            {
                                Console.Write($"{enemy.name}: ");
                                if (enemy.shieldPoints == 0)
                                {
                                    Console.WriteLine($"{enemy.health} HP -> " +
                                        $"{enemy.health - playerTotalDamage} HP");
                                }
                                else
                                {
                                    Console.WriteLine($"{enemy.shieldPoints} SP -> " +
                                        $"{enemy.shieldPoints - playerTotalDamage} SP");

                                    if (enemy.shieldPoints - playerTotalDamage < 0)
                                    {
                                        Console.WriteLine($"{enemy.health} HP -> " +
                                            $"{enemy.health + (enemy.shieldPoints - playerTotalDamage)} HP");
                                    }
                                }

                                player.Attack(enemy);
                            }
                        }

                        // Removes the enemy from the list when hp reaches below or at 0
                        for (int i = enemyClasses.Count - 1; i >= 0; i--)
                        {
                            if (enemyClasses[i].health <= 0)
                            {
                                Console.WriteLine($"{enemyClasses[i].name} has been killed!");
                                enemyClasses.RemoveAt(i);
                            }
                        }

                        Thread.Sleep(1000);

                        playerAttackCD[weaponIndex] = playerAttackCDSet[weaponIndex];
                    }
                    else if (input == "2")
                    {
                        int healAmount = rng.Next(5, 16);
                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"You heal for {healAmount} HP!");
                        Console.WriteLine($"{player.health} HP -> {player.health + healAmount} HP");
                        player.Heal(healAmount);
                    }
                    else if (input == "3")
                    {
                        int shieldPointsAmount = rng.Next(10, 31);
                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"Your SP increases by {shieldPointsAmount}!");
                        Console.WriteLine($"{player.shieldPoints} SP -> {player.shieldPoints + shieldPointsAmount} SP");
                        player.Defend(shieldPointsAmount);
                    }
                    else if (input == "4")
                    {
                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"Your attack multiplier increased by 0.2!");
                        Console.WriteLine($"{player.attackMultiplier} -> {player.attackMultiplier + 0.2}");
                        player.Strengthen();
                    }
                    else
                    {
                        TextSets.BackLine(input.Length, 6);
                        continue;
                    }

                    turnOrder++;

                    Thread.Sleep(1000);

                    TextSets.BackLineTo(0, 0);
                }
                else if (turnOrder <= enemyClasses.Count)
                {
                    Console.ForegroundColor = ConsoleColor.Red;

                    int enemyIndex = turnOrder - 1;
                    bool isAcceptableAction = true;

                    // 0 - Attack, 1 - Heal, 2 - Heal Others, 3 - Defend
                    int action = rng.Next(4);
                    int tries = 0;

                    // AI
                    do
                    {
                        if (action == 1 && enemyClasses[enemyIndex].damageTaken == 0)
                            isAcceptableAction = false;

                        if (action == 2)
                        {
                            bool isTeamateDamaged = false;
                            foreach (EnemyClass enemy in enemyClasses)
                            {
                                if (enemy.damageTaken > 0)
                                    isTeamateDamaged = true;
                            }
                            isAcceptableAction = isTeamateDamaged;
                        }

                        if (!isAcceptableAction)
                        { action = rng.Next(4); tries++; }

                        if (tries == 20)
                        { isAcceptableAction = true; action = 0; }
                    }
                    while (!isAcceptableAction);

                    if (action == 0)
                    {
                        Console.WriteLine($" > {enemyClasses[enemyIndex].name}'s turn");
                        Console.WriteLine($" > {enemyClasses[enemyIndex].name} attacks");

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"{enemyClasses[enemyIndex].name} dealt {enemyClasses[enemyIndex].damage} to you!");

                        if (player.shieldPoints == 0)
                            Console.WriteLine($"{player.health} HP -> {player.health - enemyClasses[enemyIndex].damage} HP");

                        if (player.shieldPoints > 0)
                        {
                            Console.WriteLine($"{player.shieldPoints} SP -> {player.shieldPoints - enemyClasses[enemyIndex].damage} SP");
                            if (player.shieldPoints - enemyClasses[enemyIndex].damage < 0)
                            {
                                Console.WriteLine($"{player.health} HP -> {player.health + (player.shieldPoints - enemyClasses[enemyIndex].damage)} HP");
                            }
                        }

                        enemyClasses[enemyIndex].Attack(player);
                    }
                    else if (action == 1)
                    {
                        int healAmount = rng.Next(2, 11);
                        Console.WriteLine($" > {enemyClasses[enemyIndex].name}'s turn");
                        Console.WriteLine($" > {enemyClasses[enemyIndex].name} heals themself");

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"{enemyClasses[enemyIndex].name} heals {healAmount} HP!");
                        Console.WriteLine($"{enemyClasses[enemyIndex].health} HP -> {enemyClasses[enemyIndex].health + healAmount} HP");

                        enemyClasses[enemyIndex].Heal(healAmount);
                    }
                    else if (action == 2)
                    {
                        int healAmount = rng.Next(2, 11);
                        int enemyTarget = 0;
                        for (int i = 0; i < enemyClasses.Count; i++)
                        {
                            if (enemyClasses[i].damageTaken > 0)
                            { enemyTarget = i; break; }
                        }

                        Console.WriteLine($" > {enemyClasses[enemyIndex].name}'s turn");
                        Console.WriteLine($" > {enemyClasses[enemyIndex].name} heals {enemyClasses[enemyTarget].name}");

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"{enemyClasses[enemyTarget].name} heals {healAmount} HP!");
                        Console.WriteLine($"{enemyClasses[enemyTarget].health} HP -> {enemyClasses[enemyTarget].health + healAmount} HP");

                        enemyClasses[enemyIndex].HealTeamate(enemyClasses[enemyTarget], healAmount);
                    }
                    else if (action == 3)
                    {
                        int shieldPointsAmount = rng.Next(10, 21);
                        Console.WriteLine($" > {enemyClasses[enemyIndex].name}'s turn");
                        Console.WriteLine($" > {enemyClasses[enemyIndex].name} defends");

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"{enemyClasses[enemyIndex].name} increases their SP by {shieldPointsAmount}!");
                        Console.WriteLine($"{enemyClasses[enemyIndex].shieldPoints} SP -> {enemyClasses[enemyIndex].shieldPoints + shieldPointsAmount} SP");

                        enemyClasses[enemyIndex].Defend(shieldPointsAmount);
                    }

                    turnOrder++;
                    Console.WriteLine();
                }
                else
                {
                    turnOrder = 0;
                    ShowStats();

                    for(int i = 0; i < playerAttackCD.Count; i++)
                    {
                        if (playerAttackCD[i] == 0)
                            continue;

                        playerAttackCD[i]--;
                    }
                }

                Thread.Sleep(1000);
            }

            if (player.health > 0)
            {
                Console.WriteLine("You Win!");

                player.currency[0] += currentRound.goldReward;
                player.currency[1] += currentRound.silverReward;
                player.currency[2] += currentRound.copperReward;

                if (player.currency[2] > 100)
                {
                    player.currency[1] += player.currency[2] / 100;
                    player.currency[2] %= 100;
                }
                if (player.currency[1] > 100)
                {
                    player.currency[0] += player.currency[1] / 100;
                    player.currency[1] %= 100;
                }

                if (currentRound.goldReward > 0)
                    Console.WriteLine($"You have gained {currentRound.goldReward} Gold!");
                if (currentRound.silverReward > 0)
                    Console.WriteLine($"You have gained {currentRound.silverReward} Silver!");
                if (currentRound.copperReward > 0)
                    Console.WriteLine($"You have gained {currentRound.copperReward} Copper!");
            }
        }
    }


    class Class
    {
        public double attackMultiplier = 1;
        public int health, maxHealth, damage, shieldPoints;
        public int damageTaken = 0;

        public void TakeDamage(int damage)
        {
            if (shieldPoints == 0)
                health -= Math.Max(0, damage);

            if (shieldPoints > 0)
            {
                shieldPoints -= damage;
                if (shieldPoints < 0)
                {
                    health += shieldPoints;
                    shieldPoints = 0;
                }
            }

            damageTaken = maxHealth - health;
        }

        public void Heal(int amount)
        {
            health = Math.Min(maxHealth, health + amount);
            damageTaken = maxHealth - health;
        }

        public void Defend(int amount)
        {
            shieldPoints += amount;
        }

        public void Strengthen()
        {
            attackMultiplier += 0.2;
        }
    }

    class PlayerClass : Class
    {
        // 0 - Gold, 1 - Silver, 2 - Bronze. Conversion: 1 Gold = 100 Silver, 1 Silver = 100 Bronze
        public int[] currency = new int[3]; 

        public PlayerClass(int health, int damage)
        {
            this.health = health;
            this.maxHealth = health;
            this.damage = damage;
        }

        public void Attack(EnemyClass enemy)
        {
            enemy.TakeDamage(Convert.ToInt32(damage * (decimal)attackMultiplier));
        }
    }

    class EnemyClass : Class
    {
        public string type, name;

        public EnemyClass(int health, int damage, string type, string name)
        {
            this.health = health;
            this.maxHealth = health;
            this.damage = damage;
            this.type = type;
            this.name = name;
        }

        public void Attack(PlayerClass player)
        {
            player.TakeDamage(damage);
        }

        public void HealTeamate(EnemyClass enemy, int amount)
        {
            enemy.Heal(amount);
        }
    }
}