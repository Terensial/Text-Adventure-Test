using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Text_Adventure_Test
{
    internal class WeaponAttack
    {
        public string adjective;
        public int damage;
        public int cooldown;
        public int cooldownSet;
        public AttackType type;

        public WeaponAttack(string adjective, int damage, int cooldownSet, AttackType type)
        {
            this.adjective = adjective;
            this.damage = damage;
            this.cooldown = 0;
            this.cooldownSet = cooldownSet;
            this.type = type;
        }
    }

    internal class Weapon
    {
        public string weaponId; // Stays constant (e.g., "Sword") even when display name evolves!
        public string name;
        public int stage;
        public int maxStage;
        public List<WeaponAttack> attacks;

        public Weapon(string weaponId, string name, List<WeaponAttack> attacks, int stage = 0, int maxStage = 3)
        {
            this.weaponId = weaponId;
            this.name = name;
            this.attacks = attacks;
            this.stage = stage;
            this.maxStage = maxStage;
        }

        public bool CanUpgrade()
        {
            return stage < maxStage;
        }

        public string GetStageLabel()
        {
            if (stage <= maxStage)
                return $"Stage {stage}";

            int overchargeLevel = stage - maxStage;
            return $"Stage {maxStage}+{overchargeLevel}";
        }

        public void UpgradeStage()
        {
            stage++;

            // Infinite Overcharge once past maxStage (+10% damage per level!)
            if (stage > maxStage)
            {
                foreach (WeaponAttack atk in attacks)
                {
                    atk.damage = Math.Max(atk.damage + 1, Convert.ToInt32(atk.damage * 1.1));
                }
                return;
            }

            // Evolve weapon name & unlock new signature attacks per stage!
            if (weaponId == "StarterSword")
            {
                if (stage == 1)
                {
                    name = "Basic Sword";
                    attacks[0].damage = 35;
                    attacks[0].adjective = "Air Slash";
                    attacks.Add(new WeaponAttack("Cleave", 18, 3, AttackType.Area));
                }
                else if (stage == 2)
                {
                    name = "Great Sword";
                    attacks[0].damage = 52;
                    attacks[1].damage = 36;
                    attacks[1].adjective = "Great Cleave";
                    attacks.Add(new WeaponAttack("Giant Killer", 72, 11, AttackType.Single));
                }
                else if (stage == 3)
                {
                    name = "Almighty Sword";
                    attacks[0].damage = 80;
                    attacks[0].adjective = "Divine Smite";
                    attacks[1].damage = 63;
                    attacks[1].adjective = "Judgement Sweep";
                    attacks[2].damage = 150;
                    attacks[2].adjective = "DEMONS BEGONE!";
                    attacks[2].cooldownSet = 7;
                }
            }
            else if (weaponId == "StarterBow")
            {
                if (stage == 1)
                {
                    name = "Longbow";
                    attacks[0].damage = 42;
                    attacks[0].adjective = "Pinpoint Shot";
                    attacks[1].damage = 24;
                    attacks[1].adjective = "Arrow Barrage";
                }
                else if (stage == 2)
                {
                    name = "Magic Bow";
                    attacks[0].damage = 60;
                    attacks[0].adjective = "Homing Shot";
                    attacks[1].damage = 50;
                    attacks[1].adjective = "Electric Arrow";
                    attacks[1].cooldownSet = 2;
                }
                else if (stage == 3)
                {
                    name = "Divine Bow";
                    attacks[0].damage = 90;
                    attacks[0].adjective = "Shot of Light";
                    attacks[1].damage = 60;
                    attacks[1].adjective = "Ricocheting Holy Arrow";
                    attacks[1].cooldownSet = 2;
                    attacks.Add(new WeaponAttack("JUDGEMENT REIGN", 110, 4, AttackType.Area));
                }
            }
            else if (weaponId == "StarterStaff")
            {
                if (stage == 1)
                {
                    name = "Great Staff";
                    attacks[0].damage = 24;
                    attacks[0].adjective = "Icicle Burst";
                    attacks[1].damage = 40;
                    attacks.Add(new WeaponAttack("Thunder Bolt", 50, 3, AttackType.Single));
                }
                else if (stage == 2)
                {
                    name = "Great Staff + Magic Book";
                    attacks[0].damage = 32;
                    attacks[0].adjective = "Giant Icicle";
                    attacks[1].damage = 60;
                    attacks[2].damage = 45;
                    attacks[2].type = AttackType.Area;
                    attacks[2].adjective = "ElectroStatic Ball";
                }
                else if (stage == 3)
                {
                    name = "Divine Staff + Divine Book";
                    attacks[0].damage = 60;
                    attacks[0].adjective = "Blizzard";
                    attacks[1].damage = 90;
                    attacks[1].adjective = "THE SUN";
                    attacks[2].damage = 82;
                    attacks[2].adjective = "Lightning Storm";
                    attacks.Add(new WeaponAttack("DIVINE SMITE", 150, 6, AttackType.Single));
                }
            }
        }
    }

    internal static class WeaponPresets
    {
        public static Weapon GetStarterSword()
        {
            return new Weapon("StarterSword", "Wooden Sword", new List<WeaponAttack>
            {
                new WeaponAttack("Slash", 15, 0, AttackType.Single)
            }, stage: 0);
        }
        public static Weapon GetStarterBow()
        {
            return new Weapon("StarterBow", "Wooden Bow", new List<WeaponAttack>
            {
                new WeaponAttack("Arrow Shot", 20, 0, AttackType.Single),
                new WeaponAttack("Arrow Rain", 5, 3, AttackType.Area)
            }, stage: 0);
        }
        public static Weapon GetStarterStaff()
        {
            return new Weapon("StarterStaff", "Wooden Staff", new List<WeaponAttack>
            {
                new WeaponAttack("Water Bolt", 15, 0, AttackType.Single),
                new WeaponAttack("Fireball", 25, 5, AttackType.Area)
            }, stage: 0);
        }


        public static List<Weapon> GetAllUnlockableWeapons()
        {
            return new List<Weapon>
            {
                // 1. Heavy Single-Target Bruiser (Great for cracking high-SP tanks like Knights/Paladins)
                new Weapon("Warhammer", "Iron Warhammer", new List<WeaponAttack>
                {
                    new WeaponAttack("Heavy Smash", 26, 1, AttackType.Single)
                }, stage: 0, maxStage: 0),

                // 2. Fast Striker + Cooldown Finisher (Zero-cooldown poke + big burst)
                new Weapon("TwinDaggers", "Rusty Daggers", new List<WeaponAttack>
                {
                    new WeaponAttack("Quick Stab", 18, 0, AttackType.Single),
                    new WeaponAttack("Backstab", 38, 3, AttackType.Single)
                }, stage: 0, maxStage: 0),

                // 3. Dedicated Crowd-Control Relic (Gives Warrior an AoE option early!)
                new Weapon("StormTome", "Tattered Tome", new List<WeaponAttack>
                {
                    new WeaponAttack("Static Shock", 14, 0, AttackType.Single),
                    new WeaponAttack("Chain Lightning", 22, 3, AttackType.Area)
                }, stage: 0, maxStage: 0)
            };
        }
    }
}
