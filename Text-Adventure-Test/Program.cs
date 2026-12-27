using System;
using System.Collections.Generic;
using System.Threading;

namespace Text_Adventure_Test
{
    public enum AttackType
    {
        Single,
        Area
    }

    internal class Program
    {
        public enum EnemyType
        {
            Normal,
            Healer,
            Boss
        }
        enum PlayerClassType
        {
            Warrior,
            Archer,
            Mage,
            Gambler
        }
        enum DifficultyType
        {
            Easy,
            Normal,
            Hard,
            Randomiser
        }

        static Random rng = new Random();

        static List<EnemyClass> enemyClasses = new List<EnemyClass>();
        static PlayerClass player = new PlayerClass(0, 0, new int[] { 0, 0 }, new int[] { 0, 0 });
        // Template Stats HP, DMG, SP RANGE, HEALING RANGE
        static int[] upgrades = { 0, 0, 0, 0 }; // 0 - Damage, 1 - Health, 2 - Min Shield Point Gain, 3 - Max Shield Point Gain

        static int round = 1;
        public static double difficultyMultiplier = 1.0; // 0.7 = Easy, 1.0 = Normal, 1.3 = Hard
        public static double rewardMultiplier = 1.0;
        
        static void CreateEnemy(EnemyType enemyType, string name)
        {
            int health, damage;
            int[] shieldPointRange;
            string type;

            switch (enemyType)
            {
                case EnemyType.Boss:
                    health = 500;
                    damage = 20;
                    shieldPointRange = new int[] { 5, 20 };
                    type = "Boss";
                    break;
                default:
                    health = 35;
                    damage = 5;
                    shieldPointRange = new int[] { 5, 20 };
                    type = "Normal";
                    break;
            }

            health = Math.Max(1, Convert.ToInt32(health * difficultyMultiplier));
            damage = Math.Max(1, Convert.ToInt32(damage * difficultyMultiplier));

            EnemyClass enemy = new EnemyClass(type, name, health, damage, shieldPointRange);
            enemyClasses.Add(enemy);
        }
        static void CreateEnemy(EnemyType enemyType, string name, int health, int damage, int[] shieldPointRange)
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

            health = Math.Max(1, Convert.ToInt32(health * difficultyMultiplier));
            damage = Math.Max(1, Convert.ToInt32(damage * difficultyMultiplier));

            EnemyClass enemy = new EnemyClass(type, name, health, damage, shieldPointRange);
            enemyClasses.Add(enemy);
        }

        static void Main(string[] args)
        {
            List<Rounds> allRounds = Rounds.GetAllRounds();

            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.White;

                StartGame();

                TextSets.BackLineTo(0, 0);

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

                    TextSets.BackLineTo(0, 0);

                    Upgrade();
                    ResetPlayer();
                }

                if (player.health > 0)
                {
                    Console.WriteLine("CONGRATULATIONS! You conquered Round 10!");
                    Console.WriteLine("Enter Endless Mode? (y/n)");
                    string endlessChoice = Console.ReadLine().Trim().ToLower();

                    if (endlessChoice == "y")
                    {
                        int endlessRoundNum = 11;
                        while (player.health > 0)
                        {
                            TextSets.BackLineTo(0, 0);
                            round = endlessRoundNum;
                            Console.WriteLine($"=== ENDLESS ROUND {round} ===");

                            Rounds endlessRound = Rounds.GenerateEndlessRound(endlessRoundNum);
                            Battle(endlessRound);
                            ResetPlayer();

                            if (player.health <= 0)
                            {
                                Console.WriteLine($"Game Over! You survived until Endless Round {endlessRoundNum}!");
                                break;
                            }

                            TextSets.BackLineTo(0, 0);
                            Upgrade();
                            endlessRoundNum++;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Press any key to retry again...");
                    Console.ReadKey(true);
                }
            }
        }

        static void StartGame()
        {
            Console.WriteLine("Welcome to the Text Adventure Game!");
            Console.WriteLine("Made by Terensial and hindered by TungTungTungIMSURE");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();

            TextScripts.WriteSpeech("You have awoken in a deep void...");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            TextSets.BackLineTo(0, 1);

            TextScripts.WriteSpeech("Pillars are extending into the skies surrounding you...");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            TextSets.BackLineTo(0, 2);

            TextScripts.WriteSpeech("What pillar do you approach?");
            Console.WriteLine("1. Left Pillar");
            Console.WriteLine("2. Middle Pillar");
            Console.WriteLine("3. Right Pillar");
            Console.WriteLine("4. Suspicous Pillar");
            string choice = "";

            bool isChosePath = false;

            do
            {
                choice = Console.ReadLine().Trim();
                Console.CursorTop -= 1;

                if (choice == "1")
                {
                    string pillarName = "Left Pillar";
                    int maxHealth = 120;
                    int baseDamage = 10;
                    int[] shiledPointRange = new int[] { 10, 30 };
                    int[] healingRange = new int[] { 10, 15 };
                    
                    TextScripts.WriteSpeech($"You approach the {pillarName}...");
                    TextScripts.WriteSpeech($"You see a sign at the base: \"Path of the Mage.\"");
                    Console.WriteLine($" | HP: {maxHealth}, DMG: {baseDamage}, SP RANGE: {shiledPointRange[0]} - {shiledPointRange[1]}, HEALING RANGE: {healingRange[0]} - {healingRange[1]} |");
                    Console.WriteLine("Do you want to proceed? (y/n)");

                    isChosePath = PillarEncounter(PlayerClassType.Warrior, pillarName, maxHealth, baseDamage, shiledPointRange, healingRange);
                }
                else if (choice == "2")
                {
                    string pillarName = "Middle Pillar";
                    int maxHealth = 60;
                    int baseDamage = 20;
                    int[] shiledPointRange = new int[] { 20, 40 };
                    int[] healingRange = new int[] { 10, 25 };

                    TextScripts.WriteSpeech($"You approach the {pillarName}...");
                    TextScripts.WriteSpeech($"You see a sign at the base: \"Path of the Mage.\"");
                    Console.WriteLine($" | HP: {maxHealth}, DMG: {baseDamage}, SP RANGE: {shiledPointRange[0]} - {shiledPointRange[1]}, HEALING RANGE: {healingRange[0]} - {healingRange[1]} |");
                    Console.WriteLine("Do you want to proceed? (y/n)");

                    isChosePath = PillarEncounter(PlayerClassType.Archer, pillarName, maxHealth, baseDamage, shiledPointRange, healingRange);
                }
                else if (choice == "3")
                {
                    string pillarName = "Right Pillar";
                    int maxHealth = 40;
                    int baseDamage = 30;
                    int[] shiledPointRange = new int[] { 0, 50 };
                    int[] healingRange = new int[] { 0, 35 };

                    TextScripts.WriteSpeech($"You approach the {pillarName}...");
                    TextScripts.WriteSpeech($"You see a sign at the base: \"Path of the Mage.\"");
                    Console.WriteLine($" | HP: {maxHealth}, DMG: {baseDamage}, SP RANGE: {shiledPointRange[0]} - {shiledPointRange[1]}, HEALING RANGE: {healingRange[0]} - {healingRange[1]} |");
                    Console.WriteLine("Do you want to proceed? (y/n)");

                    isChosePath = PillarEncounter(PlayerClassType.Mage, pillarName, maxHealth, baseDamage, shiledPointRange, healingRange);
                }
                else if (choice.StartsWith("AllOnRed2"))
                {
                    string pillarName = "Suspicious Pillar";
                    int maxHealth = -1;
                    int baseDamage = -1;
                    int[] shiledPointRange = new int[] { -1, -1 };
                    int[] healingRange = new int[] { -1, -1 };
                    
                    TextScripts.WriteSpeech($"You approach the {pillarName}?...");
                    TextScripts.WriteSpeech("You see a roulette wheeel at the base, its inscirbed with: \"Path of the Gambler.\"");
                    Console.WriteLine(" | HP: Idk, DMG: this is, SP RANGE: pure rng , HEALING RANGE: put it all on red |");
                    Console.WriteLine("Do you want to put it all on red? (y/n)");

                    isChosePath = PillarEncounter(PlayerClassType.Gambler, pillarName, maxHealth, baseDamage, shiledPointRange, healingRange);
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please choose again.");
                    Thread.Sleep(1000);
                    TextSets.BackLine(50, 1);
                }
            }
            while (!isChosePath);

            TextSets.BackLineTo(0, 0);

            TextScripts.WriteSpeech("The pillar resonates with energy...");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            TextSets.BackLineTo(0, 1);

            TextScripts.WriteSpeech("What difficulty do you choose?");
            Console.WriteLine("1. Easy (Recommended for beginners)");
            Console.WriteLine("2. Normal (Recommended playthrough)");
            Console.WriteLine("3. Hard (For those who want a challenge)");

            isChosePath = false;

            do
            {
                choice = Console.ReadKey(true).KeyChar.ToString();
                switch (choice)
                {
                    case "1":
                        DifficultySelect(DifficultyType.Easy);
                        isChosePath = true;
                        break;
                    case "2":
                        DifficultySelect(DifficultyType.Normal);
                        isChosePath = true;
                        break;
                    case "3":
                        DifficultySelect(DifficultyType.Hard);
                        isChosePath = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please choose again.");
                        Thread.Sleep(1000);
                        TextSets.BackLine(50, 1);
                        continue;
                }
            }
            while (!isChosePath);
        }

        static bool PillarEncounter(PlayerClassType playerClass, string pillarName, int hp, int dmg, int[] spRange, int[] healingRange)
        {
            string choice = Console.ReadKey(true).KeyChar.ToString().ToLower();
            Console.CursorLeft = 0;
            switch (choice)
            {
                case "y":
                    TextScripts.WriteSpeech($"You connect with the {pillarName}...");
                    CreatePlayer(playerClass);
                    return true;
                case "n":
                    TextScripts.WriteSpeech("You decide to go back.");
                    Thread.Sleep(1000);
                    TextSets.BackLineTo(0, 6);
                    return false;
                default:
                    Console.WriteLine("Invalid choice. Please choose again.");
                    Thread.Sleep(1000);
                    TextSets.BackLineTo(0, 6);
                    return false;   
            }
        }

        static void CreatePlayer(PlayerClassType type)
        {
            switch (type)
            {
                case PlayerClassType.Warrior:
                    // Health, Damage, Min/Max Shield Range, Min/Max Healing Range
                    player = new PlayerClass(120, 10, new int[] { 10, 30 }, new int[] { 10, 15 });
                    player.AddAttacks(
                        new List<string> { "Slash", "Cleave" },
                        new List<int> { 1, 3 },
                        new List<AttackType> { AttackType.Single, AttackType.Area });
                    player.type = "Warrior";
                    break;
                case PlayerClassType.Archer:
                    player = new PlayerClass(60, 20, new int[] { 20, 40 }, new int[] { 10, 25 });
                    player.AddAttacks(
                        new List<string> { "Arrow Shot", "Arrow Rain" },
                        new List<int> { 1, 3 },
                        new List<AttackType> { AttackType.Single, AttackType.Area });
                    player.type = "Archer";
                    break;
                case PlayerClassType.Mage:
                    player = new PlayerClass(40, 30, new int[] { 0, 50 }, new int[] { 0, 35 });
                    player.AddAttacks(
                        new List<string> { "Magic Missile", "Icicle Barrage" },
                        new List<int> { 1, 3 },
                        new List<AttackType> { AttackType.Single, AttackType.Area });
                    player.type = "Mage";
                    break;
                case PlayerClassType.Gambler:
                    player = new PlayerClass(rng.Next(0, 1001), rng.Next(0, 1001), new int[] { rng.Next(-1000, 100), rng.Next(101, 1000) }, new int[] { rng.Next(-1000, 100), rng.Next(101, 1000) });
                    player.AddAttacks(
                        new List<string> { "Random", "Random", "Random", },
                        new List<int> { 1, 1, 1 },
                        new List<AttackType> { 
                            rng.Next(0, 2) == 0 ? AttackType.Single : AttackType.Area,
                            rng.Next(0, 2) == 0 ? AttackType.Single : AttackType.Area,
                            rng.Next(0, 2) == 0 ? AttackType.Single : AttackType.Area });
                    player.type = "Gambler";
                    break;
            }
        }
        static void DifficultySelect(DifficultyType difficulty)
        {
            if (difficulty == DifficultyType.Easy)
            {
                TextScripts.WriteSpeech("You have chosen Easy difficulty.");
                Rounds.endlessScalingFactor = 1.10;
                difficultyMultiplier = 0.7;
                rewardMultiplier = 1.0;
            }
            else if (difficulty == DifficultyType.Normal)
            {
                TextScripts.WriteSpeech("You have chosen Normal difficulty.");
                Rounds.endlessScalingFactor = 1.18;
                difficultyMultiplier = 1.0;
                rewardMultiplier = 1.0;
            }
            else if (difficulty == DifficultyType.Hard)
            {
                TextScripts.WriteSpeech("You have chosen Hard difficulty.");
                Rounds.endlessScalingFactor = 1.30;
                difficultyMultiplier = 1.3;
                rewardMultiplier = 1.25;
            }
        }

        static void ResetPlayer()
        {
            player.shieldPoints = 0;
            player.attackMultiplier = 1;
            player.health = player.maxHealth;

            for (int i = 0; i < player.attackCD.Count; i++)
                player.attackCD[i] = 0;
        }
        static void ShowStats()
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("=========================================================");
            Console.WriteLine("     STATS");
            Console.WriteLine("=========================================================");
            Console.WriteLine($" {player.type}");
            Console.WriteLine($" HP: {player.health} / {player.maxHealth} + {player.shieldPoints} SP , Damage: {player.damage}");
            Console.WriteLine($" Attack Multiplier: {(decimal)player.attackMultiplier}x");
            Console.WriteLine($" SP Gain Range: {player.shieldPointRange[0]} - {player.shieldPointRange[1]}");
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
                    CreateEnemy(spawn.type, spawn.name, spawn.healthOverride, spawn.damageOverride, spawn.shieldPointOverride);
                else
                    CreateEnemy(spawn.type, spawn.name);
            }

            ShowStats();

            int turnOrder = 0;

            while (enemyClasses.Count > 0 && player.health > 0)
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
                        for (int i = 0; i < player.attackNames.Count; i++)
                        {
                            Console.WriteLine(player.attackCD[i] == 0 ? 
                                $"{i + 1}. {player.attackNames[i]} | Available" : 
                                $"{i + 1}. {player.attackNames[i]} | {player.attackCD[i]} turns left"
                                );
                        }
                        Console.WriteLine("What attack? \nInput \'q\' to quit");

                        int weaponIndex = TextSets.ReadLineToInt(player.attackNames, true);

                        if (weaponIndex == -1)
                            continue;

                        if (player.attackTypes[weaponIndex] == AttackType.Single)
                        {
                            int playerTotalDamage = Convert.ToInt32(player.damage * player.attackMultiplier);

                            TextSets.BackLine(50, 5);

                            Console.WriteLine($" > using: {player.attackNames[weaponIndex]}");

                            int enemyIndex = 0;

                            if (enemyClasses.Count > 1)
                            {
                                Console.WriteLine("Which enemy?");
                                enemyIndex = TextSets.ReadLineToInt(enemyClasses, false);
                            }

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

                            player.Attack(enemyClasses[enemyIndex], playerTotalDamage);
                        }
                        else if (player.attackTypes[weaponIndex] == AttackType.Area)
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

                                player.Attack(enemy, playerTotalDamage);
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

                        player.attackCD[weaponIndex] = player.attackCDSet[weaponIndex];
                    }
                    else if (input == "2")
                    {
                        int healAmount = rng.Next(player.healingRange[0], player.healingRange[1] + 1);
                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"You heal for {healAmount} HP!");
                        Console.WriteLine($"{player.health} HP -> {player.health + healAmount} HP");
                        player.Heal(healAmount);
                    }
                    else if (input == "3")
                    {
                        int shieldPointsAmount = rng.Next(player.shieldPointRange[0], player.shieldPointRange[1] + 1);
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

                    EnemyClass currentEnemy = enemyClasses[turnOrder - 1];
                    bool isAcceptableAction = true;

                    // 0 - Attack, 1 - Heal, 2 - Heal Others, 3 - Defend
                    int action = rng.Next(4);
                    int tries = 0;

                    // AI
                    do
                    {
                        if (action == 1 && currentEnemy.damageTaken == 0)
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
                        Console.WriteLine($" > {currentEnemy.name}'s turn");
                        Console.WriteLine($" > {currentEnemy.name} attacks");

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"{currentEnemy.name} dealt {currentEnemy.damage} to you!");

                        if (player.shieldPoints == 0)
                            Console.WriteLine($"{player.health} HP -> {player.health - currentEnemy.damage} HP");

                        if (player.shieldPoints > 0)
                        {
                            Console.WriteLine($"{player.shieldPoints} SP -> {player.shieldPoints - currentEnemy.damage} SP");
                            if (player.shieldPoints - currentEnemy.damage < 0)
                            {
                                Console.WriteLine($"{player.health} HP -> {player.health + (player.shieldPoints - currentEnemy.damage)} HP");
                            }
                        }

                        currentEnemy.Attack(player);
                    }
                    else if (action == 1)
                    {
                        int healAmount = rng.Next(2, 11);
                        Console.WriteLine($" > {currentEnemy.name}'s turn");
                        Console.WriteLine($" > {currentEnemy.name} heals themself");

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"{currentEnemy.name} heals {healAmount} HP!");
                        Console.WriteLine($"{currentEnemy.health} HP -> {currentEnemy.health + healAmount} HP");

                        currentEnemy.Heal(healAmount);
                    }
                    else if (action == 2)
                    {
                        int healAmount = rng.Next(2, 11);
                        EnemyClass enemyTarget = enemyClasses[0];
                        for (int i = 0; i < enemyClasses.Count; i++)
                        {
                            if (enemyClasses[i].damageTaken > 0)
                            { enemyTarget = enemyClasses[i]; break; }
                        }

                        Console.WriteLine($" > {currentEnemy.name}'s turn");
                        Console.WriteLine($" > {currentEnemy.name} heals {enemyTarget.name}");

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"{enemyTarget.name} heals {healAmount} HP!");
                        Console.WriteLine($"{enemyTarget.health} HP -> {enemyTarget.health + healAmount} HP");

                        currentEnemy.HealTeamate(enemyTarget, healAmount);
                    }
                    else if (action == 3)
                    {
                        int shieldPointsAmount = rng.Next(currentEnemy.shieldPointRange[0], currentEnemy.shieldPointRange[1] + 1);
                        Console.WriteLine($" > {currentEnemy.name}'s turn");
                        Console.WriteLine($" > {currentEnemy.name} defends");

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"{currentEnemy.name} increases their SP by {shieldPointsAmount}!");
                        Console.WriteLine($"{currentEnemy.shieldPoints} SP -> {currentEnemy.shieldPoints + shieldPointsAmount} SP");

                        currentEnemy.Defend(shieldPointsAmount);
                    }

                    Thread.Sleep(500);

                    turnOrder++;
                    Console.WriteLine();
                }
                else
                {
                    turnOrder = 0;
                    ShowStats();

                    for(int i = 0; i < player.attackCD.Count; i++)
                    {
                        if (player.attackCD[i] == 0)
                            continue;

                        player.attackCD[i]--;
                    }
                }
            }

            if (player.health > 0)
            {
                int finalReward = Convert.ToInt32(currentRound.currencyReward * rewardMultiplier);

                Console.WriteLine("You Win!");

                player.currency += finalReward;

                Console.WriteLine($"You earned {FormatCurrency(finalReward)}!");
            }

            Thread.Sleep(1000);
        }

        static void Upgrade()
        {
            string input = "";

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("=========================================================");
            Console.WriteLine("     UPGRADES");
            Console.WriteLine("=========================================================");

            do
            {
                double costMultiplier = 1.5;

                int damageUpgradeCosts = Convert.ToInt32(20 * Math.Pow(costMultiplier, upgrades[0]));
                int healthUpgradeCosts = Convert.ToInt32(20 * Math.Pow(costMultiplier, upgrades[1]));
                int minDefenceGainUpgradeCosts = Convert.ToInt32(500 * Math.Pow(costMultiplier, upgrades[2]));
                int maxDefenceGainUpgradeCosts = Convert.ToInt32(500 * Math.Pow(costMultiplier, upgrades[3]));

                int[] amountGain = { 2, 5, 5, 5 };

                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine($"Current Currency: {FormatCurrency(player.currency)}");
                Console.WriteLine("=========================================================");
                Console.WriteLine($"1. Damage Upgrade {FormatCurrency(damageUpgradeCosts)}");
                Console.WriteLine($"2. Health Upgrade {FormatCurrency(healthUpgradeCosts)}");
                Console.WriteLine(player.shieldPointRange[0] < player.shieldPointRange[1] ?
                    $"3. Min Shield Point Gain Upgrade {FormatCurrency(minDefenceGainUpgradeCosts)}" :
                    $"3. Min Shield Point Gain Upgrade (Unavailable)");
                Console.WriteLine($"4. Max Shield Point Gain Upgrade {FormatCurrency(maxDefenceGainUpgradeCosts)}");

                Console.WriteLine("Q. Finish Upgrading");
                Console.WriteLine("=========================================================");
                Console.WriteLine("<option>, \"<- place comma\" <amount (-1 for max)>. \"end with dot to skip wait\"");
                Console.WriteLine("<option> \"if only once\"");

                Console.ForegroundColor = ConsoleColor.White;

                input = Console.ReadLine().ToLower();

                // Helper to grab the amount whether they typed "1" or "1, 5" or "1, -1."
                int amount = 1;
                if (input.IndexOf(',') == 1 && input.Length > 2)
                {
                    string numPart = input.Substring(2).Trim().TrimEnd('.');
                    if (!int.TryParse(numPart, out amount))
                        amount = 0; // Forces "Invalid amount!" if they typed "1, abc"
                }

                bool skipSleep = input.EndsWith(".");

                if (input.StartsWith("1"))
                {
                    if (!BuyUpgrade("Damage Upgrade", "base damage", 20, costMultiplier, amount, amountGain[0], skipSleep, ref upgrades[0], ref player.damage))
                        continue;
                }
                else if (input.StartsWith("2"))
                {
                    if (!BuyUpgrade("Health Upgrade", "max health", 20, costMultiplier, amount, amountGain[1], skipSleep, ref upgrades[1], ref player.maxHealth))
                        continue;
                }
                else if (input.StartsWith("3"))
                {
                    if (player.shieldPointRange[0] >= player.shieldPointRange[1])
                    {
                        Console.WriteLine("Upgrade is unavailable because your min SP gain is equal to or greater than your max SP gain.");
                        Thread.Sleep(2000);
                        TextSets.BackLineTo(0, 3);
                        continue;
                    }

                    int maxAllowed = (player.shieldPointRange[1] - player.shieldPointRange[0]) / 5;
                    if (amount == -1 || amount > maxAllowed)
                        amount = maxAllowed;

                    if (!BuyUpgrade("Min SP Gain Upgrade", "min SP gain", 500, costMultiplier, amount, amountGain[2], skipSleep, ref upgrades[2], ref player.shieldPointRange[0]))
                        continue;
                }
                else if (input.StartsWith("4"))
                {
                    if (!BuyUpgrade("Max SP Gain Upgrade", "max SP gain", 500, costMultiplier, amount, amountGain[3], skipSleep, ref upgrades[3], ref player.shieldPointRange[1]))
                        continue;
                }
                else if (input != "q")
                {
                    Thread.Sleep(500);
                    TextSets.BackLineTo(0, 3);
                    continue;
                }

                if (!input.EndsWith(".") && input != "q")
                    Thread.Sleep(1000);

                TextSets.BackLineTo(0, 3);
            }
            while (input != "q");

            TextSets.BackLineTo(0, 0);
        }
        static string FormatCurrency(int totalCopper)
        {
            int gold = totalCopper / 10000;
            int silver = (totalCopper / 100) % 100;
            int copper = totalCopper % 100;

            string result = "";
            if (gold > 0) result += $"({gold} Gold)";
            if (silver > 0) result += $"({silver} Silver)";
            if (copper > 0) result += $"({copper} Copper)";

            return result == "" ? " (Free)" : $"[{result}]";
        }
        static bool BuyUpgrade(
            string upgradeName,
            string statName,
            int baseCost,
            double costMultiplier,
            int amount,
            int statGain,
            bool skipSleep,
            ref int upgradeLevel,
            ref int targetStat)
            {
                int cost = 0;

                if (amount == -1)
                {
                    double currentTerm = Math.Pow(costMultiplier, upgradeLevel);
                    double maxTerm = (player.currency * (costMultiplier - 1) / (double)baseCost) + currentTerm;

                    amount = (int)Math.Floor(Math.Log(maxTerm) / Math.Log(costMultiplier)) - upgradeLevel;

                    if (amount <= 0)
                    {
                        Console.WriteLine("Not enough money for even 1 upgrade!");
                        Thread.Sleep(500);
                        TextSets.BackLineTo(0, 3);
                        return false;
                    }
                }
                else if (amount <= 0)
                {
                    Console.WriteLine("Invalid amount!");
                    Thread.Sleep(500);
                    TextSets.BackLineTo(0, 3);
                    return false;
                }

                try
                {
                    cost = Convert.ToInt32(baseCost * (
                        Math.Pow(costMultiplier, upgradeLevel + amount) -
                        Math.Pow(costMultiplier, upgradeLevel)) / (costMultiplier - 1));
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Too much!!!");
                    Thread.Sleep(500);
                    TextSets.BackLineTo(0, 3);
                    return false;
                }

                if (player.currency >= cost)
                {
                    player.currency -= cost;
                    targetStat += statGain * amount;
                    upgradeLevel += amount;

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"That costed {FormatCurrency(cost)}!");
                    Console.WriteLine($"{FormatCurrency(player.currency + cost)} -> {FormatCurrency(player.currency)}");
                    Console.ForegroundColor = ConsoleColor.White;

                    Console.WriteLine($"You bought a {upgradeName} {amount}x! Your {statName} increased by {statGain * amount}.");
                    Console.WriteLine($"{targetStat - statGain * amount} -> {targetStat}");

                    if (!skipSleep)
                        Thread.Sleep(500);

                    return true;
                }
                else
                {
                    Console.WriteLine($"Not enough Currency! ({FormatCurrency(cost)})");
                    TextSets.BackLineTo(0, 3);
                    Thread.Sleep(500);
                    return false;
                }
            }
    }


    class Class
    {
        public double attackMultiplier = 1;
        public int[] shieldPointRange = { 0 , 0 };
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
        // Stored in Copper (Conversion: 1 Gold = 100 Silver, 1 Silver = 100 Copper)
        public int currency = 0;
        public int[] healingRange = { 0, 0 };
        public List<string> attackNames = new List<string>();
        public List<int> attackCD = new List<int>(), attackCDSet = new List<int>();
        public List<AttackType> attackTypes = new List<AttackType>();
        
        public string type;

        public PlayerClass(int health, int damage, int[] defenceRange, int[] healingRange)
        {
            this.health = health;
            this.maxHealth = health;
            this.damage = damage;
            this.shieldPointRange = defenceRange;
            this.healingRange = healingRange;
        }

        public void AddAttacks(List<string> name, List<int> cooldown, List<AttackType> type)
        {
            attackNames = name;
            attackCD = new List<int>(new int[cooldown.Count]);
            attackCDSet = new List<int>(cooldown);
            attackTypes = type;
        }


        public void Attack(EnemyClass enemy, int finalDamage)
        {
            if (type == "Gambler")
                finalDamage = new Random().Next(-1000, 1000);

            enemy.TakeDamage(finalDamage);
        }
    }

    class EnemyClass : Class
    {
        public string type, name;

        public EnemyClass(string type, string name, int health, int damage, int[] defenceRange)
        {
            this.type = type;
            this.name = name;
            this.health = health;
            this.maxHealth = health;
            this.damage = damage;
            this.shieldPointRange = defenceRange;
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