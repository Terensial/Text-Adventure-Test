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
            Debuffer,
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
        static PlayerClass player = new PlayerClass(0, new int[] { 0, 0 }, new int[] { 0, 0 });
        // Template Stats HP, SP RANGE, HEALING RANGE
        static int[] upgrades = { 0, 0, 0 }; // 0 - Health, 1 - Min Shield Point Gain, 2 - Max Shield Point Gain

        static int round = 1;
        public static double difficultyMultiplier = 1.0; // 0.7 = Easy, 1.0 = Normal, 1.3 = Hard
        public static double rewardMultiplier = 1.0;
        static bool hasDied = false;
        
        static void CreateEnemy(
        EnemyType enemyType,
        string name,
        int? health = null,
        int? damage = null,
        int[] shieldPointRange = null,
        int[] healingRange = null,
        double[] aiActionProbabilities = null)
        {
            int defaultHealth;
            int defaultDamage;
            double[] defaultAI; // Attack, Heal Self, Heal Others, Defend
            string type = enemyType.ToString(); // Automatically becomes "Normal", "Boss", etc.!

            switch (enemyType)
            {
                case EnemyType.Boss:
                    defaultHealth = 500;
                    defaultDamage = 20;
                    defaultAI = new double[] { 0.5, 0.1, 0.1, 0.3 };
                    break;
                case EnemyType.Healer:
                    defaultHealth = 35;
                    defaultDamage = 5;
                    defaultAI = new double[] { 0.05, 0.35, 0.4, 0.2 };
                    healingRange = new int[] { 30, 80 };
                    break;
                case EnemyType.Debuffer:
                    defaultHealth = 35;
                    defaultDamage = 5;
                    defaultAI = new double[] { 0.3, 0.2, 0.2, 0.3 };
                    break;
                default: // EnemyType.Normal
                    defaultHealth = 35;
                    defaultDamage = 5;
                    defaultAI = new double[] { 0.3, 0.2, 0.2, 0.3 };
                    break;
            }

            // 2. Use custom stats if passed, otherwise fall back to the switch defaults
            int finalHealth = health ?? defaultHealth;
            int finalDamage = damage ?? defaultDamage;
            double[] finalAI = aiActionProbabilities ?? defaultAI;

            // 3. Fill in any missing arrays with defaults
            if (shieldPointRange == null)
            {
                shieldPointRange = new int[] { 5, 10 };
            }
            if (healingRange == null)
            {
                healingRange = new int[] { 1, 15 };
            }

            // 4. Apply difficulty scaling
            finalHealth = Math.Max(1, Convert.ToInt32(finalHealth * difficultyMultiplier));
            finalDamage = Math.Max(1, Convert.ToInt32(finalDamage * difficultyMultiplier));

            // 5. Create and add to the active battle list
            EnemyClass enemy = new EnemyClass(type, name, finalHealth, finalDamage, shieldPointRange, healingRange, finalAI);
            enemyClasses.Add(enemy);
        }

        static void Main(string[] args)
        {
            List<Rounds> allRounds = Rounds.GetAllRounds();

            TextSets.LockConsoleWindow();

            while (true)
            {
                Console.Clear();
                Console.ResetColor();

                // StartGame();

                CreatePlayer(PlayerClassType.Warrior); // Testing purposes
                DifficultySelect(DifficultyType.Normal);

                TextSets.BackLineTo(0, 0);

                foreach (Rounds currentRound in allRounds)
                {
                    if (currentRound.roundNumber < 3) continue; // Testing purposes

                    round = currentRound.roundNumber;
                    Console.WriteLine($"=== STARTING ROUND {round} ===");

                    Battle(currentRound);
                    if (player.health <= 0)
                    {
                        Console.WriteLine("Game Over!");
                        break;
                    }

                    TextSets.BackLineTo(0, 0);

                    if (round % 3 == 0) 
                        WeaponUpgrade();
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

                            if (player.health <= 0)
                            {
                                Console.WriteLine($"Game Over! You survived until Endless Round {endlessRoundNum}!");
                                break;
                            }

                            TextSets.BackLineTo(0, 0);

                            if (round % 3 == 0) 
                                WeaponUpgrade();

                            Upgrade();
                            ResetPlayer();
                            endlessRoundNum++;
                        }
                    }
                    else
                    {
                        Console.WriteLine("You chose not to enter Endless Mode.");
                        Console.WriteLine("Would you like to try again? (y/n)");
                        string retryChoice = Console.ReadLine().Trim().ToLower();
                        if (retryChoice == "y")
                            continue;
                        
                        break;
                    }
                }
                else // Retry Script
                {
                    Console.WriteLine("Press any key to retry again...");
                    Console.ReadKey(true);
                    hasDied = true;
                }
            }
        }

        static void StartGame()
        {
            TextScripts.CenterText("Welcome to the Text Adventure Game!");
            TextScripts.CenterText("");
            TextScripts.CenterText("Credits:");
            TextScripts.CenterText("");
            TextScripts.CenterText("Made by Terensial and hindered by TungTungTungIMSURE");
            TextScripts.CenterText("");
            TextScripts.CenterText("");
            TextScripts.CenterText("Press any key to continue...");
            Console.ReadKey(true);
            Console.Clear();

            TextScripts.WriteSpeech("You have awoken in a deep void...");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            TextSets.BackLineTo(0, 1);

            TextScripts.WriteSpeech("You see three statues infront of you...");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            TextSets.BackLineTo(0, 2);

            TextScripts.WriteSpeech("Each statue ...");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            TextSets.BackLineTo(0, 3);

            TextScripts.WriteSpeech("What statue do you approach?");
            Console.WriteLine("1. Left Pillar");
            Console.WriteLine("2. Middle Pillar");
            Console.WriteLine("3. Right Pillar");
            string choice = "";

            bool isChosePath = false;

            do
            {
                choice = Console.ReadLine().Trim();
                Console.CursorTop -= 1;

                if (choice == "1")
                {
                    TextScripts.WriteSpeech($"You approach the Left Pillar...");
                    TextScripts.WriteSpeech($"You see a sign at the base: \"Path of the Warrior.\"");
                    Console.WriteLine($" | HP: 120, WEAPON: Wooden Sword (15 dmg), SP RANGE: 10 - 30, HEALING RANGE: 10 - 15 |");
                    Console.WriteLine("Do you want to proceed? (y/n)");

                    string speech = "The Path of the Warrior resonates, great power flows through you";
                    isChosePath = PillarEncounter(PlayerClassType.Warrior, speech);
                }
                else if (choice == "2")
                {
                    TextScripts.WriteSpeech($"You approach the Middle Pillar...");
                    TextScripts.WriteSpeech($"You see a sign at the base: \"Path of the Archer.\"");
                    Console.WriteLine($" | HP: 60, WEAPON: Wooden Bow (20 dmg), SP RANGE: 20 - 40, HEALING RANGE: 10 - 25 |");
                    Console.WriteLine("Do you want to proceed? (y/n)");
    
                    string speech = "The Path of the Archer resonates, great power flows through you";
                    isChosePath = PillarEncounter(PlayerClassType.Archer, speech);
                }
                else if (choice == "3")
                {
                    TextScripts.WriteSpeech($"You approach the Right Pillar...");
                    TextScripts.WriteSpeech($"You see a sign at the base: \"Path of the Mage.\"");
                    Console.WriteLine($" | HP: 40, WEAPON: Wooden Staff (15 Single / 25 AoE dmg), SP RANGE: 0 - 50, HEALING RANGE: 0 - 35 |");
                    Console.WriteLine("Do you want to proceed? (y/n)");

                    string speech = "The Path of the Mage resonates, great power flows through you";
                    isChosePath = PillarEncounter(PlayerClassType.Mage, speech);
                }
                else if (choice.StartsWith("AllOnRed2") && !hasDied)
                {
                    TextScripts.WriteSpeech($"You ignore the pillars and move forward...");
                    TextScripts.WriteSpeech("You see a roulette wheel at the base, it's inscribed with: \"Path of the Gambler.\"");
                    Console.WriteLine(" | HP: ???, WEAPON: Mystery Gun???, SP RANGE: ???, HEALING RANGE: ??? |");
                    Console.WriteLine("Do you want to put it all on red? (y/n)");

                    string speech = "You bet it all on black";
                    isChosePath = PillarEncounter(PlayerClassType.Gambler, speech);
                }
                else
                {
                    TextSets.WarningText("Invalid choice. Please choose again.");
                    TextSets.BackLine(50, 1);
                }
            }
            while (!isChosePath);

            TextSets.BackLineTo(0, 0);

            TextScripts.WriteSpeech("A blinding light fills the area...");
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
                        TextSets.WarningText("Invalid choice. Please choose again.");
                        TextSets.BackLine(50, 1);
                        continue;
                }
                Thread.Sleep(500);
            }
            while (!isChosePath);
        }

        static bool PillarEncounter(PlayerClassType playerClass, string speech)
        {
            do
            {
                string choice = Console.ReadKey(true).KeyChar.ToString().ToLower();
                switch (choice)
                {
                    case "y":
                        TextScripts.WriteSpeech($"{speech}...");
                        CreatePlayer(playerClass);
                        Thread.Sleep(500);
                        return true;
                    case "n":
                        TextScripts.WriteSpeech("You decide to go back.");
                        Thread.Sleep(500);
                        TextSets.BackLine(100, 5);
                        return false;
                    default:
                        TextSets.WarningText("Invalid choice. Please choose again.");
                        TextSets.BackLine(70, 1);
                        continue;
                }
            }
            while (true);
        }

        static void CreatePlayer(PlayerClassType type)
        {
            switch (type)
            {
                case PlayerClassType.Warrior:
                    // Health, Min/Max Shield Range, Min/Max Healing Range
                    player = new PlayerClass(120, new int[] { 10, 30 }, new int[] { 10, 15 });
                    player.AddWeapon(WeaponPresets.GetStarterSword());
                    break;
                case PlayerClassType.Archer:
                    player = new PlayerClass(60, new int[] { 20, 40 }, new int[] { 10, 25 });
                    player.AddWeapon(WeaponPresets.GetStarterBow());
                    break;
                case PlayerClassType.Mage:
                    player = new PlayerClass(40, new int[] { 0, 50 }, new int[] { 0, 35 });
                    player.AddWeapon(WeaponPresets.GetStarterStaff());
                    break;

                case PlayerClassType.Gambler:
                    player = new PlayerClass(rng.Next(-2147483648, 200), new int[] { rng.Next(-1000, 100), rng.Next(101, 1000) }, new int[] { rng.Next(-1000, 100), rng.Next(101, 1000) });
                    player.AddWeapon("?", "Mystery Gun", new List<WeaponAttack>
                    {
                        new WeaponAttack("Random???", 0, 1, rng.Next(0, 2) == 0 ? AttackType.Single : AttackType.Area),
                        new WeaponAttack("Random???", 0, 1, rng.Next(0, 2) == 0 ? AttackType.Single : AttackType.Area),
                        new WeaponAttack("Random???", 0, 1, rng.Next(0, 2) == 0 ? AttackType.Single : AttackType.Area)
                    }); 
                    break;
            }
            player.type = type.ToString();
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

            Thread.Sleep(500);
        }

        static void ResetPlayer()
        {
            player.shieldPoints = 0;
            player.attackMultiplier = 1;
            player.health = Math.Min(player.maxHealth, player.health + Convert.ToInt32(player.maxHealth * 0.25));

            foreach (Weapon weapon in player.weapons)
            {
                foreach (WeaponAttack atk in weapon.attacks)
                {
                    atk.cooldown = 0;
                }
            }
        }
        static void ShowStats()
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("=========================================================");
            Console.WriteLine("     STATS");
            Console.WriteLine("=========================================================");
            Console.WriteLine($"| ({player.type}) | HP: {player.health} / {player.maxHealth} + {player.shieldPoints} SP");
            Console.WriteLine($"| Attack Multiplier: {player.attackMultiplier}");
            Console.WriteLine($"| SP Gain Range: {player.shieldPointRange[0]} - {player.shieldPointRange[1]}");
            Console.WriteLine($"| Healing Range: {player.healingRange[0]} - {player.healingRange[1]}");
            Console.WriteLine($"| Weapons: ");
            foreach (Weapon weapon in player.weapons)
            {
                Console.Write($"| {weapon.name} [{weapon.GetStageLabel()}] ");
            }
            Console.WriteLine();
            Console.WriteLine("=========================================================");
            foreach (EnemyClass enemy in enemyClasses)
            {
                Console.WriteLine($" {enemy.type} | \"{enemy.name}\"");
                Console.WriteLine($" HP: {enemy.health} / {enemy.maxHealth} + {enemy.shieldPoints} SP");
                Console.WriteLine();
            }

            Console.ResetColor();
        }

        static void Battle(Rounds currentRound)
        {
            enemyClasses.Clear();

            // Spawn enemies from the Rounds object
            foreach (EnemySpawn spawn in currentRound.enemies)
            {
                CreateEnemy(
                    spawn.type,
                    spawn.name,
                    spawn.healthOverride,
                    spawn.damageOverride,
                    spawn.shieldPointOverride,
                    spawn.healingRangeOverride,
                    spawn.aiActionProbabilitiesOverride
                    );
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

                    string input = Console.ReadKey(true).KeyChar.ToString();
                    if (input == "1")
                    {
                        TextSets.BackLine(20, 4);

                        // 1. Build a flat list of all attacks so 1, 2, 3, 4... maps cleanly to ReadLineToInt!
                        List<WeaponAttack> allAttacks = new List<WeaponAttack>();
                        List<Weapon> attackOwners = new List<Weapon>();
                        int totalMenuLines = 0;

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        for (int i = 0; i < player.weapons.Count; i++)
                        {
                            Console.WriteLine($" > {player.weapons[i].name} [{player.weapons[i].GetStageLabel()}]");
                            totalMenuLines++;

                            for (int j = 0; j < player.weapons[i].attacks.Count; j++)
                            {
                                WeaponAttack atk = player.weapons[i].attacks[j];
                                allAttacks.Add(atk);
                                attackOwners.Add(player.weapons[i]);

                                int displayNumber = allAttacks.Count;
                                string cdText = atk.cooldown > 0 ? $"Cooldown: {atk.cooldown}" : "Ready";
                                Console.WriteLine($"   {displayNumber}. {atk.adjective} | {cdText}");
                                Console.WriteLine($"      {atk.damage} damage ({atk.type})");
                                Console.WriteLine($"      {atk.damage * player.attackMultiplier} final damage");
                                totalMenuLines += 3;
                            }
                        }
                        Console.ResetColor();

                        Console.WriteLine("What attack? \nInput 'q' to quit");
                        totalMenuLines += 2;

                        int attackChoice = TextSets.ReadLineToInt(allAttacks, true, totalMenuLines + 1, true);

                        if (attackChoice == -1)
                            continue;

                        Weapon chosenWeapon = attackOwners[attackChoice];
                        WeaponAttack chosenAttack = allAttacks[attackChoice];

                        // Prevent using a move that is still on cooldown!
                        if (chosenAttack.cooldown > 0)
                        {
                            TextSets.WarningText($"{chosenWeapon.name} ({chosenAttack.adjective}) is on cooldown for {chosenAttack.cooldown} more turn(s)!");
                            TextSets.BackLine(70, totalMenuLines + 2);
                            continue;
                        }

                        if (chosenAttack.type == AttackType.Single)
                        {
                            int playerTotalDamage = Convert.ToInt32(chosenAttack.damage * player.attackMultiplier);

                            TextSets.BackLine(50, totalMenuLines);

                            Console.WriteLine($" > using: {chosenWeapon.name} ({chosenAttack.adjective}) | {chosenAttack.damage * player.attackMultiplier} damage");

                            int enemyIndex = 0;

                            if (enemyClasses.Count > 1)
                            {
                                Console.WriteLine("Which enemy?");
                                enemyIndex = TextSets.ReadLineToInt(enemyClasses, useReadKey: true);
                            }

                            EnemyClass targetEnemy = enemyClasses[enemyIndex];

                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine($"You dealt {playerTotalDamage} damage to {targetEnemy.name}!");

                            player.Attack(targetEnemy, playerTotalDamage);
                        }
                        else if (chosenAttack.type == AttackType.Area)
                        {
                            int playerTotalDamage = Convert.ToInt32(chosenAttack.damage * player.attackMultiplier);

                            TextSets.BackLine(50, totalMenuLines);
                            Console.WriteLine($" > using: {chosenWeapon.name} ({chosenAttack.adjective})");
                            Console.WriteLine("---------------------------------------------------------");
                            Console.WriteLine($"You dealt {playerTotalDamage} damage to all enemies!");

                            foreach (EnemyClass enemy in enemyClasses)
                            {
                                Console.Write($"{enemy.name}: ");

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

                        Thread.Sleep(1500);

                        chosenAttack.cooldown = chosenAttack.cooldownSet;
                    }
                    else if (input == "2")
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"You will heal {player.healingRange[0]} - {player.healingRange[1]}");
                        Console.WriteLine("Enter \"2\" again to confirm");
                        Console.ResetColor();

                        input = Console.ReadKey(true).KeyChar.ToString();

                        if (input != "2") { TextSets.BackLine(80, 7); continue; }

                        int healAmount = rng.Next(player.healingRange[0], player.healingRange[1] + 1);
                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"You heal for {healAmount} HP!");
                        Console.WriteLine($"{player.health} HP -> {Math.Min(player.maxHealth, player.health + healAmount)} HP");
                        player.Heal(healAmount);
                    }
                    else if (input == "3")
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"You will shield Points will increase by {player.shieldPointRange[0]} - {player.shieldPointRange[1]}");
                        Console.WriteLine("Enter \"3\" again to confirm");
                        Console.ResetColor();

                        input = Console.ReadKey(true).KeyChar.ToString();

                        if (input != "3") { TextSets.BackLine(80, 7); continue; }

                        int shieldPointsAmount = rng.Next(player.shieldPointRange[0], player.shieldPointRange[1] + 1);
                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"Your SP increases by {shieldPointsAmount}!");
                        Console.WriteLine($"{player.shieldPoints} SP -> {player.shieldPoints + shieldPointsAmount} SP");
                        player.Defend(shieldPointsAmount);
                    }
                    else if (input == "4")
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine($"You will attack Multiplier will increase by 0.2");
                        Console.WriteLine("Enter \"4\" again to confirm");
                        Console.ResetColor();

                        input = Console.ReadKey(true).KeyChar.ToString();

                        if (input != "4") { TextSets.BackLine(80, 7); continue; }

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"Your attack multiplier increased by 0.2!");
                        Console.WriteLine($"{player.attackMultiplier} -> {player.attackMultiplier + 0.2}");
                        player.Strengthen();
                    }
                    else
                    {
                        TextSets.BackLine(input.Length, 5);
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

                    int action = -1;

                    // AI
                    // 0 - Attack, 1 - Heal, 2 - Heal Others, 3 - Defend
                    int tries = 0;
                    bool isAcceptableAction;
                    double[] aiActionProbabilities = currentEnemy.aiActionProbabilities;

                    do
                    {
                        isAcceptableAction = true; // Reset to true at the start of every roll!
                        double roll = rng.NextDouble(); // Generates 0.0 to 0.9999...
                        double cumulative = 0.0;
                        action = aiActionProbabilities.Length - 1; // Safe fallback to the last action

                        for (int i = 0; i < aiActionProbabilities.Length; i++)
                        {
                            cumulative += aiActionProbabilities[i];
                            if (roll < cumulative)
                            {
                                action = i;
                                break;
                            }
                        }

                        // Check 1: Don't Heal Self if at full HP
                        if (action == 1 && currentEnemy.damageTaken == 0)
                        {
                            isAcceptableAction = false;
                        }

                        // Check 2: Don't Heal Others unless an *actual teammate* (not self) is damaged
                        if (action == 2)
                        {
                            bool isTeammateDamaged = false;
                            foreach (EnemyClass enemy in enemyClasses)
                            {
                                if (enemy != currentEnemy && enemy.damageTaken > 0)
                                {
                                    isTeammateDamaged = true;
                                    break; // Found one injured ally, no need to keep checking!
                                }
                            }
                            isAcceptableAction = isTeammateDamaged;
                        }

                        if (!isAcceptableAction)
                        {
                            tries++;
                            if (tries >= 20)
                            {
                                action = 3; // Defend as a safe fallback if no acceptable action is found after 20 tries
                                isAcceptableAction = true;
                            }
                        }
                    }
                    while (!isAcceptableAction);

                    // 0 - Attack, 1 - Heal, 2 - Heal Others, 3 - Defend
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
                        int healAmount = rng.Next(currentEnemy.healingRange[0], currentEnemy.healingRange[1] + 1);
                        Console.WriteLine($" > {currentEnemy.name}'s turn");
                        Console.WriteLine($" > {currentEnemy.name} heals themself");

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"{currentEnemy.name} heals {healAmount} HP!");
                        Console.WriteLine($"{currentEnemy.health} HP -> {Math.Min(currentEnemy.maxHealth, currentEnemy.health + healAmount)} HP");

                        currentEnemy.Heal(healAmount);
                    }
                    else if (action == 2)
                    {
                        int healAmount = rng.Next(currentEnemy.healingRange[0], currentEnemy.healingRange[1] + 1);
                        EnemyClass enemyTarget = null;
                        for (int i = 0; i < enemyClasses.Count; i++)
                        {
                            if (enemyClasses[i] != currentEnemy && enemyClasses[i].damageTaken > 0)
                            { enemyTarget = enemyClasses[i]; break; }
                        }

                        Console.WriteLine($" > {currentEnemy.name}'s turn");
                        Console.WriteLine($" > {currentEnemy.name} heals {enemyTarget.name}");

                        Console.WriteLine("---------------------------------------------------------");
                        Console.WriteLine($"{enemyTarget.name} heals {healAmount} HP!");
                        Console.WriteLine($"{enemyTarget.health} HP -> {Math.Min(enemyTarget.maxHealth, enemyTarget.health + healAmount)} HP");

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
                    Console.ResetColor();
                }
                else
                {
                    turnOrder = 0;
                    ShowStats();

                    foreach (Weapon weapon in player.weapons)
                    {
                        foreach (WeaponAttack atk in weapon.attacks)
                        {
                            if (atk.cooldown > 0)
                                atk.cooldown--;
                        }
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

        static void WeaponUpgrade()
        {
            string input = "";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=========================================================");
            Console.WriteLine("     WEAPON UPGRADES");
            Console.WriteLine("=========================================================");

            do
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("1. Upgrade Weapon");
                Console.WriteLine("2. Obtain New Weapon");
                Console.WriteLine("Q. Skip");
                Console.WriteLine("=========================================================");
                input = Console.ReadLine().Trim().ToLower();

                if (input == "1")
                {
                    int chosenWeapon = 0;

                    if (player.weapons.Count > 1)
                    {
                        Console.WriteLine("Which weapon would you like to upgrade?");
                        for (int i = 0; i < player.weapons.Count; i++)
                        {
                            Weapon w = player.weapons[i];
                            string actionTag = w.stage >= w.maxStage ? "OVERCHARGE +10%" : $"Stage {w.stage} -> {w.stage + 1}";
                            Console.WriteLine($" {i + 1}. {w.name} [{w.GetStageLabel()}] ({actionTag})");
                        }
                        chosenWeapon = TextSets.ReadLineToInt(player.weapons, false);
                    }

                    Weapon playerWeapon = player.weapons[chosenWeapon];
                    string oldName = playerWeapon.name;
                    bool wasMaxed = playerWeapon.stage >= playerWeapon.maxStage;

                    playerWeapon.UpgradeStage();

                    Console.ForegroundColor = ConsoleColor.Green;
                    if (wasMaxed)
                        Console.WriteLine($"OVERCHARGED {playerWeapon.name} to {playerWeapon.GetStageLabel()} (+10% DMG)!");
                    else
                        Console.WriteLine($"Upgraded {oldName} -> {playerWeapon.name} ({playerWeapon.GetStageLabel()})!");
                    Console.ResetColor();
                    Thread.Sleep(1200);
                }
                else if (input == "2")
                {
                    // 1. Filter out weapons the player already owns by weaponId
                    List<Weapon> availableWeapons = new List<Weapon>();
                    foreach (Weapon preset in WeaponPresets.GetAllUnlockableWeapons())
                    {
                        bool alreadyOwned = false;
                        foreach (Weapon owned in player.weapons)
                        {
                            if (owned.weaponId == preset.weaponId)
                            {
                                alreadyOwned = true;
                                break;
                            }
                        }
                        if (!alreadyOwned)
                            availableWeapons.Add(preset);
                    }

                    // Edge case: Player already unlocked every weapon in the pool!
                    if (availableWeapons.Count == 0)
                    {
                        TextSets.WarningText("You already own every weapon! Choose '1' to upgrade an existing weapon.");
                        TextSets.BackLineTo(0, 3);
                        continue;
                    }

                    // 2. Shuffle availableWeapons using Fisher-Yates
                    for (int i = availableWeapons.Count - 1; i > 0; i--)
                    {
                        int swapIndex = rng.Next(i + 1);
                        Weapon temp = availableWeapons[i];
                        availableWeapons[i] = availableWeapons[swapIndex];
                        availableWeapons[swapIndex] = temp;
                    }

                    // 3. Pick up to 2 random weapons for the draft (safely handles 1 left in pool!)
                    int draftCount = Math.Min(2, availableWeapons.Count);
                    List<Weapon> draftChoices = availableWeapons.GetRange(0, draftCount);

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Choose 1 of your random weapon drops:");
                    for (int i = 0; i < draftChoices.Count; i++)
                    {
                        Weapon w = draftChoices[i];
                        Console.WriteLine($" {i + 1}. {w.name}");
                        foreach (WeaponAttack atk in w.attacks)
                        {
                            string cdInfo = atk.cooldownSet > 0 ? $", CD: {atk.cooldownSet}" : "";
                            Console.WriteLine($"     - {atk.adjective}: {atk.damage} DMG ({atk.type}{cdInfo})");
                        }
                    }

                    // 4. Player picks 1 of the 2 drafted weapons
                    int pick = TextSets.ReadLineToInt(draftChoices, false);
                    Weapon chosenDrop = draftChoices[pick];
                    player.AddWeapon(chosenDrop);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Obtained {chosenDrop.name}!");
                    Console.ResetColor();
                    Thread.Sleep(1500);
                }
                else if (input != "q")
                {
                    TextSets.WarningText("Invalid choice. Please choose again.");
                    TextSets.BackLineTo(0, 4);
                    continue;
                }

                break;
            }
            while (true);
            TextSets.BackLineTo(0, 0);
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

                int healthUpgradeCosts = Convert.ToInt32(20 * Math.Pow(costMultiplier, upgrades[0]));
                int minDefenceGainUpgradeCosts = Convert.ToInt32(500 * Math.Pow(costMultiplier, upgrades[1]));
                int maxDefenceGainUpgradeCosts = Convert.ToInt32(500 * Math.Pow(costMultiplier, upgrades[2]));


                int[] amountGain = { 10, 5, 5 };

                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine($"Current Currency: {FormatCurrency(player.currency)}");
                Console.WriteLine("=========================================================");
                Console.WriteLine($"1. Health Upgrade {FormatCurrency(healthUpgradeCosts)} \n" +
                    $"  {player.maxHealth} -> {player.maxHealth + amountGain[0]}");
                Console.WriteLine(player.shieldPointRange[0] < player.shieldPointRange[1] ?
                    $"2. Min Shield Point Gain Upgrade {FormatCurrency(minDefenceGainUpgradeCosts)} \n" +
                    $"  {player.shieldPointRange[0]} -> {player.shieldPointRange[0] + amountGain[1]}" :
                    $"2. Min Shield Point Gain Upgrade (Unavailable)");
                Console.WriteLine($"3. Max Shield Point Gain Upgrade {FormatCurrency(maxDefenceGainUpgradeCosts)} \n" +
                    $"  {player.shieldPointRange[1]} -> {player.shieldPointRange[1] + amountGain[2]}");

                Console.WriteLine("Q. Finish Upgrading");
                Console.WriteLine("=========================================================");
                Console.WriteLine("<option>, \"<- place comma\" <amount (-1 for max)>. \"end with dot to skip wait\"");
                Console.WriteLine("<option> \"if only once\"");
                Console.WriteLine("\'q\' to quit.");

                Console.ResetColor();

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
                    int oldMaxHealth = player.maxHealth;

                    if (!BuyUpgrade("Health Upgrade", "max health", 20, costMultiplier, amount, amountGain[0], skipSleep, ref upgrades[0], ref player.maxHealth))
                        continue;

                    double healthRatio = (double)player.maxHealth / oldMaxHealth;
                    player.health = Math.Min(player.maxHealth, Math.Max(1, Convert.ToInt32(player.health * healthRatio)));
                }
                else if (input.StartsWith("2"))
                {
                    if (player.shieldPointRange[0] >= player.shieldPointRange[1])
                    {
                        Console.WriteLine("Upgrade is unavailable because your min SP gain is equal to or greater than your max SP gain.");
                        Thread.Sleep(2000);
                        TextSets.BackLineTo(0, 3);
                        continue;
                    }

                    int maxAllowed = (player.shieldPointRange[1] - player.shieldPointRange[0]) / 5;

                    if (amount == -1)
                    {
                        // Calculate max affordable levels using geometric series formula, then cap by maxAllowed!
                        double currentCost = 500 * Math.Pow(costMultiplier, upgrades[1]);
                        int affordable = (int)Math.Floor(Math.Log(1 + (player.currency * (costMultiplier - 1)) / currentCost) / Math.Log(costMultiplier));
                        amount = Math.Min(maxAllowed, Math.Max(1, affordable));
                    }
                    else if (amount > maxAllowed)
                    {
                        amount = maxAllowed;
                    }

                    if (!BuyUpgrade("Min SP Gain Upgrade", "min SP gain", 500, costMultiplier, amount, amountGain[1], skipSleep, ref upgrades[1], ref player.shieldPointRange[0]))
                        continue;
                }
                else if (input.StartsWith("3"))
                {
                    if (!BuyUpgrade("Max SP Gain Upgrade", "max SP gain", 500, costMultiplier, amount, amountGain[2], skipSleep, ref upgrades[2], ref player.shieldPointRange[1]))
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
                    TextSets.WarningText("Not enough money for even 1 upgrade!", 500);
                    TextSets.BackLineTo(0, 3);
                    return false;
                }
            }
            else if (amount <= 0)
            {
                TextSets.WarningText("Invalid amount!", 500);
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
                TextSets.WarningText("Too much!", 500);
                TextSets.BackLineTo(0, 3);
                return false;
            }

            while (amount > 1 && cost > player.currency)
            {
                amount--;
                cost = Convert.ToInt32(baseCost * (
                    Math.Pow(costMultiplier, upgradeLevel + amount) -
                    Math.Pow(costMultiplier, upgradeLevel)) / (costMultiplier - 1));
            }

            if (player.currency >= cost)
            {
                player.currency -= cost;
                targetStat += statGain * amount;
                upgradeLevel += amount;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"That costs {FormatCurrency(cost)}!");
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
                TextSets.WarningText($"Not enough Currency! ({FormatCurrency(cost)})", 500);
                TextSets.BackLineTo(0, 3);
                return false;
            }
        }
    }


    class Class
    {
        public double attackMultiplier = 1;
        public int[] shieldPointRange = new int[2], healingRange = new int[2];
        public int health, maxHealth, shieldPoints;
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
        private static readonly Random rng = new Random();

        // Stored in Copper (Conversion: 1 Gold = 100 Silver, 1 Silver = 100 Copper)
        public int currency = 0;
        public List<Weapon> weapons = new List<Weapon>();
        public string type;

        public PlayerClass(int health, int[] shieldPointRange, int[] healingRange)
        {
            this.health = health;
            this.maxHealth = health;
            this.shieldPointRange = shieldPointRange;
            this.healingRange = healingRange;
        }

        public void AddWeapon(Weapon newWeapon)
        {
            weapons.Add(newWeapon);
        }

        public void AddWeapon(string id, string name, List<WeaponAttack> attacks, int stage = 1, int maxStage = 3)
        {
            weapons.Add(new Weapon(id, name, attacks, stage, maxStage));
        }

        public void Attack(EnemyClass enemy, int finalDamage)
        {
            if (type == "Gambler")
                finalDamage = rng.Next(-1000, 1000);

            // Display the damage dealt to the enemy, considering shield points and health
            if (enemy.shieldPoints == 0)
            {
                Console.WriteLine($"{enemy.health} HP -> " +
                    $"{enemy.health - finalDamage} HP");
            }
            else
            {
                Console.WriteLine($"{enemy.shieldPoints} SP -> " +
                    $"{enemy.shieldPoints - finalDamage} SP");

                if (enemy.shieldPoints - finalDamage < 0)
                {
                    Console.WriteLine($"{enemy.health} HP -> " +
                        $"{enemy.health + (enemy.shieldPoints - finalDamage)} HP");
                }
            }
            enemy.TakeDamage(finalDamage);

        }
    }

    class EnemyClass : Class
    {
        public int damage;
        public string type, name;
        public double[] aiActionProbabilities;

        public EnemyClass(string type, string name, int health, int damage, int[] defenceRange, int[] healingRange, double[] aiActionProbabilities)
        {
            this.type = type;
            this.name = name;
            this.health = health;
            this.maxHealth = health;
            this.damage = damage;
            this.shieldPointRange = defenceRange;
            this.healingRange = healingRange;
            this.aiActionProbabilities = aiActionProbabilities;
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