using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Text_Adventure_Test
{
    internal class Program
    {
        enum EnemyType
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

        static void CreateEnemy(EnemyType enemyType, string name)
        {
            int health, damage;
            string type;

            switch (enemyType)
            {
                case EnemyType.Boss:
                    health = 1000;
                    damage = 50;
                    type = "Boss";
                    break;
                default:
                    health = 100;
                    damage = 5;
                    type = "Normal";
                    break;
            }

            EnemyClass enemy = new EnemyClass(health, damage, type, name);
            enemyClasses.Add(enemy);
        }

        static void Main(string[] args)
        {
            CreateEnemy(EnemyType.Normal, "Normal Enemy");
            CreateEnemy(EnemyType.Normal, "Normal Enemy");
            CreateEnemy(EnemyType.Normal, "Normal Enemy");

            ShowStats();
            Battle();
            ShowStats();
        }

        static void ShowStats()
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("=========================================================");
            Console.WriteLine("     STATS");
            Console.WriteLine("=========================================================");
            Console.WriteLine($" Health: {player.health} + {player.defence} / 100, Damage: {player.damage}");
            Console.WriteLine($" Attack Multiplier: {(decimal)player.attackMultiplier}x");
            Console.WriteLine("=========================================================");
            foreach (EnemyClass enemy in enemyClasses)
            {
                Console.WriteLine($" {enemy.type} | \"{enemy.name}\"");
                Console.WriteLine($" HP: {enemy.health} + {enemy.defence}");
                Console.WriteLine();
            }

            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Battle()
        {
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
                        for (int i = 0; i < playerAttackNames.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {playerAttackNames[i]} | {playerAttackCD[i]}");
                        }
                        Console.WriteLine("What attack? \n input \'q\' to quit");


                        // Checks if input can be turned into an integer.
                        // Then checks whether it is inside the List range.
                        // e.g. 1 -> true   abc -> false
                        bool isInt = false;
                        do
                        {
                            input = Console.ReadLine();
                            if (input == "q")
                                break;

                            isInt = TextSets.CheckIntParse(input);

                            if (isInt && (Convert.ToInt32(input) > playerAttackNames.Count || Convert.ToInt32(input) - 1 < 0))
                                isInt = false;

                            if (isInt && playerAttackCD[Convert.ToInt32(input) - 1] != 0)
                            {
                                isInt = false;
                                TextSets.BackLine(input.Length);
                            }

                            if (!isInt)
                                TextSets.BackLine(input.Length);
                        }
                        while (!isInt);

                        // Handles the case where the user inputs 'q' to quit the attack selection.
                        if (!isInt)
                        {
                            TextSets.BackLine(20, 11);
                            continue;
                        }

                        int weaponIndex = Convert.ToInt32(input) - 1;

                        if (playerAttackTypes[weaponIndex] == AttackType.Single)
                        {
                            Console.WriteLine("Which enemy?");

                            isInt = false;
                            do
                            {
                                input = Console.ReadLine();

                                isInt = TextSets.CheckIntParse(input);

                                if (isInt && (Convert.ToInt32(input) > enemyClasses.Count || Convert.ToInt32(input) - 1 < 0))
                                    isInt = false;

                                if (!isInt)
                                    TextSets.BackLine(input.Length);
                            }
                            while (!isInt);

                            int index = Convert.ToInt32(input) - 1;

                            // Removes the enemy from the list when hp reaches below or at 0
                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine($"You dealt {player.damage} to {enemyClasses[index].name}!");
                            Console.WriteLine($"{enemyClasses[index].health} -> {enemyClasses[index].health - player.damage * player.attackMultiplier}");

                            player.Attack(enemyClasses[index]);
                        }
                        else if (playerAttackTypes[weaponIndex] == AttackType.Area)
                        {
                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine($"You dealt {player.damage} to all enemies!");
                            foreach (EnemyClass enemy in enemyClasses)
                            {
                                Console.WriteLine($"{enemy.health} -> {enemy.health - player.damage * player.attackMultiplier}");

                                player.Attack(enemy);
                            }
                        }

                        for (int i = enemyClasses.Count - 1; i >= 0; i--)
                        {
                            if (enemyClasses[i].health <= 0)
                            {
                                Console.WriteLine($"{enemyClasses[i].name} has been killed!");
                                enemyClasses.RemoveAt(i);
                            }
                        }

                        playerAttackCD[weaponIndex] = playerAttackCDSet[weaponIndex];
                    }
                    else if (input == "2")
                    {
                        int healAmount = rng.Next(5, 16);
                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"You heal for {healAmount} HP!");
                        Console.WriteLine($"{player.health} -> {player.health + healAmount}");
                        player.Heal(healAmount);
                    }
                    else if (input == "3")
                    {
                        int defenceAmount = rng.Next(10, 31);
                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"Your defence increased by {defenceAmount}!");
                        Console.WriteLine($"{player.defence} -> {player.defence + defenceAmount}");
                        player.Defend(defenceAmount);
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

                        if (player.defence == 0)
                            Console.WriteLine($"{player.health} -> {player.health - enemyClasses[enemyIndex].damage}");

                        if (player.defence > 0)
                        {
                            Console.WriteLine($"{player.defence} -> {player.defence - enemyClasses[enemyIndex].damage}");
                            if (player.defence < 0)
                            {
                                Console.WriteLine($"{player.health} -> {player.health + (player.defence - enemyClasses[enemyIndex].damage)}");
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
                        Console.WriteLine($"{enemyClasses[enemyIndex].health} -> {enemyClasses[enemyIndex].health + healAmount}");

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
                        Console.WriteLine($"{enemyClasses[enemyTarget].health} -> {enemyClasses[enemyTarget].health + healAmount}");

                        enemyClasses[enemyIndex].HealTeamate(enemyClasses[enemyTarget], healAmount);
                    }
                    else if (action == 3)
                    {
                        int defenceAmount = rng.Next(10, 21);
                        Console.WriteLine($" > {enemyClasses[enemyIndex].name}'s turn");
                        Console.WriteLine($" > {enemyClasses[enemyIndex].name} defends");

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"{enemyClasses[enemyIndex].name} defends for {defenceAmount}!");

                        enemyClasses[enemyIndex].Defend(defenceAmount);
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
        }
    }


    class Class
    {
        public int health, maxHealth, damage, defence;
        public int damageTaken = 0;

        public void TakeDamage(int damage)
        {
            if (defence == 0)
                health -= Math.Max(0, damage);

            if (defence > 0)
            {
                defence -= damage;
                if (defence < 0)
                {
                    health += defence;
                    defence = 0;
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
            defence += amount;
        }
    }

    class PlayerClass : Class
    {
        public double attackMultiplier = 1;
        public PlayerClass(int health, int damage)
        {
            this.health = health;
            this.maxHealth = health;
            this.damage = damage;
        }

        public void Attack(EnemyClass enemy)
        {
            enemy.TakeDamage(Convert.ToInt32((decimal)damage * (decimal)attackMultiplier));
        }

        public void Strengthen()
        {
            attackMultiplier += 0.2;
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