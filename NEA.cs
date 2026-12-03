class Program
{

    //Initiates a room event if needed.
    public static void RoomEvents(string MapIcon, Player player, BasicEnemy Enemy, Bosses Boss, Bosses FloorBoss)
    {
        switch (MapIcon)
        {
            case "[.]": //Normal event method.
                break;
            case "[E]":
                EncounterBattleLoop(player, Enemy);
                break;
            case "[H]": //Healing event.
                break;
            case "[?]":
                SpecialRoom();
                break;
            case "[!]": //Boss Method.
                break;
            case "[!!!]": //Final boss method.
                break;
            default:
                break;
        }
    }

    //Player enters normal room.
    public static void NormalRoom()
    {
        //Add texts.
    }

    //Player enters an encounter room.
    public static void EncounterRoom()
    {
        //Add texts + fights.
    }

    //Player enters a healing room.
    public static void HealingRoom()
    {
        //Add texts + healing.
    }

    //Player enters an event room.
    public static void SpecialRoom()
    {
        //Randomly generates an event for the player to encounter.
        Random rand = new();
        int eventType = rand.Next(1, 5); // Generates a random number between 1 and 4.

        switch (eventType)
        {
            case 1:
                Console.WriteLine("You find a few coins in the next room, why not take them?");
                Console.WriteLine("You gained 30 gold.");
                break;
            case 2:
            //Inventory. needs to be created.
                Console.WriteLine("You look around the room for supplies...this looks handy? (see it in the inventory)");
                break;
            case 3:
            //Shop needs to be created.
                Console.WriteLine("You encounter something? Someone? . It looks like they might be offering you something...");
                break;
            case 4:
                Console.WriteLine("As you drag yourself through the door, you are overcome by utter fear and fall to the floor..");
                Console.WriteLine("You took 20 damage...");
                break;
            //Defualt option.
            default:
                Console.WriteLine("Nothing happens.");
                break;
        }
    }

    //Player enters a Boss room.
    public static void BossRoom()
    {
        //Add texts + fights.
    }

    //Player enters a Floor Boss room.
    public static void FloorBossRoom()
    {
        //Add texts + fights.
    }

    //Player enters a fight.
    public  static bool EncounterBattleLoop(Player player, BasicEnemy enemy)
    {
        while (player.HP > 0 && enemy.HP > 0) //Ensures both entities are alive.
        {
            //Player's turn
            Console.WriteLine($"1. {player.Attack1} ({player.Damage1} Damage)");
            Console.WriteLine($"2. {player.Attack2} ({player.Damage2} Damage)");
            Console.WriteLine($"3. Use {player.SkillName1} ({player.Skill1Type})");
            Console.WriteLine($"4. Use {player.SkillName2} ({player.Skill2Type})");
            Console.WriteLine($"5. Defend");

            string choice = Console.ReadLine();

            //Decifering choice.
            switch (choice)
            {
                case "1":
                    player.Attacking1(player, enemy);
                    break;
                case "2":
                    player.Attacking2(player, enemy);
                    break;
                case "3":
                    player.SkillUsage1(player, enemy);
                    break;
                case "4":
                    player.SkillUsage2(player, enemy);
                    break;
                case "5": 
                    player.Defend(true, player);
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    continue;
            }

            //Check if enemy is defeated
            if (enemy.HP <= 0)
            {
                Console.WriteLine($"{enemy.Name} has been defeated!");
                //Give rewards (later).
                break;
            }

            if(enemy.GetStatus("Defend", enemy))
            {
                enemy.Defend(false, enemy);
            }

            //Enemy's turn
            Random rand = new();
            int enemyChoice = rand.Next(1, 4);

            if (enemyChoice == 1)
            {
                enemy.BasicEnemyAttacking1(enemy, player);
            }
            else if (enemyChoice == 2)
            {
                enemy.BasicEnemyAttacking2(enemy, player);
            }
            else
            {
                enemy.Defend(true, enemy);
            }

            //Check if player is defeated
            if (player.HP <= 0)
            {
                Console.WriteLine($"{player.Name} has been defeated!");
                break;
            }

            if(player.GetStatus("Defend", player))
            {
                player.Defend(false, player);
            }

            //Update skill timers
            player.SkillTimerCountdown(player, enemy);
        }

        return !(enemy.HP <= 0);
    }

    //Main program.
    public static void Main()
    {
        //Characters for the player.
        Player[] Classes =
        {
            new Player("Knight", 200, "Swing", 40, "Jab", 30,
                "Fearful Glance", "Stun", 2, "Honour to thy king!", "DamageDebuff", 20,
                2, 30, 15, false),
            new Player("Rogue", 150, "Grave Cut", 55, "Twin Fang", 38,
                "Veil of Ash", "Stun", 1, "Night Toxin", "DamageDebuff", 25,
                3, 12, 25, false),
            new Player("Warden", 250, "Iron Sweep", 32, "Crypt Slam", 42,
                "Last Rites", "Heal", 35, "Wither Brand", "DamageDebuff", 18,
                3, 40, 8, false),
            new Player("Hexer", 175, "Gravebolt", 45, "Witching Claw", 30,
                "Withering Mark", "DamageDebuff", 24, "Umbral Surge", "DamageBuff", 16,
                3, 18, 18, false)
        };

        //Allows the player to pick a class.
        var ChosenClass = Classes[0];

        while (true)
        {

            Console.WriteLine("Choose your class:");

            for (int classIndex = 0; classIndex < Classes.Length; classIndex++)
            {
                Console.WriteLine($"{classIndex + 1}. {Classes[classIndex].Name} (HP: {Classes[classIndex].MaxHP}, Defence: {Classes[classIndex].Defence})");
            }

            //User enetrs their choice + validation.
            Console.Write("Enter the number of your choice: ");
            int classNumber = int.Parse(Console.ReadLine());

            if (classNumber >= 1 && classNumber <= Classes.Length)
            {
                //Class is choosen.
                ChosenClass = Classes[classNumber - 1];
                break;
            }

            Console.WriteLine("Invalid choice. Enter a number from the list.");
        }

        //Dark and decayed enemies for encounters.
        BasicEnemy[] Enemies =
        {
            new BasicEnemy("Hollow Thrall", 75, "Rusted Swipe", 22, "Grave Lunge", 28, 5, 5, false),
            new BasicEnemy("Moldfang Hound", 90, "Rotten Bite", 27, "Carrion Pounce", 34, 4, 8, false),
            new BasicEnemy("Crypt Wisp", 60, "Cold Touch", 30, "Graveflame Bolt", 38, 2, 18, false),
            new BasicEnemy("Shattered Acolyte", 105, "Bone Staff", 24, "Funeral Hex", 36, 8, 10, false),
            new BasicEnemy("Mire-Crawled Knight", 130, "Blighted Cleave", 32, "Tomb Guard", 26, 14, 7, false),
            new BasicEnemy("Pale Bell-Ringer", 115, "Iron Clapper", 29, "Dirge of the Deep", 40, 9, 12, false)
        };

        Bosses[] Boss =
        {
            new Bosses("The Last Guard", 320, "Gravebreaker", 48, "Stone Coffin", 58, "Tomb Ward", "DamageBuff", 12, "Dust Choke", "DamageDebuff", 10, 22, false, 10),
            new Bosses("Mother of Mould", 290, "Spore Lash", 50, "Blight Bloom", 62, "Pestilent Haze", "DamageDebuff", 14, "Fungal Surge", "DamageBuff", 14, 16, false, 14),
            new Bosses("The Drowned Bell-Keeper", 350, "Sunken Toll", 54, "Crushing Chain", 64, "Low Tide", "DamageDebuff", 12, "Drowned Resolve", "DamageBuff", 16, 20, false, 12),
            new Bosses("Ashen Usurper", 310, "Cinder Crown", 60, "Sovereign's Fall", 70, "Ashen Decree", "DamageBuff", 18, "Kneel in Cinders", "DamageDebuff", 16, 18, false, 18),
            new Bosses("The Stitch-Hewn Abomination", 390, "Severing Seam", 58, "Unraveling Arms", 72, "Stitch Shut", "DamageDebuff", 15, "Patchwork Hide", "DamageBuff", 15, 24, false, 8),
            new Bosses("Pale-Eyed Oracle", 280, "Hollow Prophecy", 62, "Black Starfall", 74, "Foretold Ruin", "DamageDebuff", 18, "Dread Premonition", "DamageBuff", 20, 14, false, 20),
            new Bosses("The Iron Reliquary", 420, "Reliquary Slam", 64, "Saint's Shards", 76, "Relic Barrier", "DamageBuff", 16, "Burial Edict", "DamageDebuff", 12, 30, false, 8),
            new Bosses("Grave-Maw Colossus", 460, "Catacomb Crush", 70, "Maw of Night", 82, "Devour the Light", "DamageBuff", 20, "Grave-Rot Breath", "DamageDebuff", 18, 26, false, 12),
            new Bosses("The Unhallowed Regent", 500, "Thronebreaker", 76, "Eclipse Verdict", 90, "Regent's Command", "DamageBuff", 22, "Unhallowed Gaze", "DamageDebuff", 20, 32, false, 18)
        };

        Bosses[] FloorBoss =
        {
            new Bosses("Floor I: The Slave Warden", 400, "Ossuary Cleave", 58, "Bonewall Crash", 70, "Raise the Barrow", "DamageBuff", 15, "Dust of Ages", "DamageDebuff", 12, 26, false, 12),
            new Bosses("Floor II: The Rotwood Matron", 460, "Blackthorn Grasp", 64, "Rotwood Rupture", 76, "Rootbound Curse", "DamageDebuff", 16, "Barkskin of the Dead", "DamageBuff", 18, 28, false, 14),
            new Bosses("Floor III: The Sunken Abbot", 520, "Abyssal Crozier", 70, "Flooded Nave", 82, "Drown the Hymn", "DamageDebuff", 18, "Silt-Covered Vestment", "DamageBuff", 20, 30, false, 16),
            new Bosses("Floor IV: The Carrion Queen", 590, "Talon Procession", 76, "Carrion Storm", 90, "Feast of Crows", "DamageBuff", 22, "Sickening Perfume", "DamageDebuff", 20, 32, false, 18),
            new Bosses("Floor V: The Hollow King", 700, "Blackened Scepter", 84, "Endless Nightfall", 100, "Crown of Ruin", "DamageBuff", 26, "The Final Silence", "DamageDebuff", 24, 36, false, 22)
        };

        int FloorLevel = 0;
        string[,] GameMap = new string[10,10];
        bool PlayerAlive = true;

        //Allows 5 levels to be played.
        while(FloorLevel != 5)
        {
            //Player has died.
            if (PlayerAlive == false)
            {
                break; //Game loop breaks.
            }

            //Message to the user upon first enter and each floor.
            if (FloorLevel == 0)
            {
                Console.WriteLine("You enter the tower, the air is thick with decay and despair...");
            }
            else
            {
                Console.WriteLine($"You enter floor {FloorLevel + 1} of the tower...");
            }

            //Creates a new map every level.
            ChosenClass.PlayerPos[0] = 0;
            ChosenClass.PlayerPos[1] = 0;
            Map.CreateMap(GameMap);
            Map.MapDisplay(GameMap, ChosenClass);

            //Updates the current level boss.
            Bosses CurrentFloorBoss = FloorBoss[FloorLevel];

            //Verifies wether the player exits the current floor or dies.
            bool Done = false;

            while(!Done && PlayerAlive)
            {
                //Generates a random enemy and boss for the player to encounter each move.
                Random rand = new();
                Bosses CurrentBoss = Boss[rand.Next(0, Boss.Length)];
                BasicEnemy CurrentEnemy = Enemies[rand.Next(0, Enemies.Length)];

                if (ChosenClass.PlayerPos[0] == 9 && ChosenClass.PlayerPos[1] == 9) //Player has reached a new floor.
                {
                    //Clears the boared and updates variables for the next loop.
                    Console.Clear();
                    Console.WriteLine("You got to the next floor...");
                    FloorLevel++;
                    Done = true;
                }
                else //Player Moves.
                {
                    //Map displayed once more.
                    Map.MapDisplay(GameMap, ChosenClass);
                    //User enters movement.
                    Console.WriteLine("Enter your move (W/A/S/D): ");
                    string Move = Console.ReadLine().ToUpper();
                    //Move only when the destination is inside the existing map.
                    if (!Map.MapMovement(ref ChosenClass, GameMap, Move, out string NextRoom))
                    {
                        continue;
                    }

                    Map.MapDisplay(GameMap, ChosenClass);
                    //Room Event occurs only after a successful move.
                    RoomEvents(NextRoom, ChosenClass, CurrentEnemy, CurrentBoss, CurrentFloorBoss);
                    PlayerAlive = ChosenClass.HP > 0;
                }
            }
        }

        //Game ends, player has reached the top of the tower or has died.
        if (ChosenClass.HP <= 0)
        {
            Console.WriteLine("You have been defeated...may these walls remain uncounquored.");
        }
        else
        {
            //Player reaches the throne room after 5 floors.
            Console.WriteLine("You reach the top of the tower...all those below you fall to their knees as you claim your new throne.");
            Console.WriteLine("Was it worth it?");
        }

    }
}


//Classs blueprint for the entities in the game.
abstract class Entities (string pName, int pHP, string pAttack1, int pDamage1, string pAttack2, int pDamage2, int pDefence,int pCritChance, bool pDefending = false, bool pDebuffed = false,  bool pStunned = false, int pStunDuration = 0, int pDebuffDuration = 0, bool pBuffed = false, int pBuffDuration = 0)
{
    //Attributes given to objects (Constructor).
    public string Name {get; set;} = pName;
    public int HP {get; set;} = pHP;
    public int MaxHP {get; set;} = pHP;
    public string Attack1 {get; set;} = pAttack1;
    public int Damage1 {get; set;} = pDamage1;
    public string Attack2 {get; set;} = pAttack2;
    public int Damage2 {get; set;} = pDamage2;
    public int Defence {get; set;} = pDefence;
    public bool Defending {get; set;} = pDefending;
    public int CritChance {get; set;} = pCritChance;
    public bool Stunned {get; set;} = pStunned;
    public int StunDuration {get; set;} = pStunDuration;
    public bool Debuffed {get; set;} = pDebuffed;
    public int DebuffDuration {get; set;} = pDebuffDuration;
    public bool Buffed {get; set;} = pBuffed;
    public int BuffDuration {get; set;} = pBuffDuration;

    //Parent Class Methods.

    //Sets the status of buffs/debuffed.
    public void SetStatus(string Status, bool Setter, Entities Entity)
    {
        if (Status == "Stunned")
        {
            Entity.Stunned = Setter;
        }
        else if (Status == "Debuffed")
        {
            Entity.Debuffed = Setter;
        }
        else if (Status == "Buffed")
        {
            Entity.Buffed = Setter;
        }
        else if (Status == "Defend")
        {
            Entity.Defending = Setter;
        }
    }

    public void SetDuration(string Status, int Timer, Entities Entity)
    {
        if (Status == "Stunned")
        {
            Entity.StunDuration = Timer;
        }
        else if (Status == "Debuffed")
        {
            Entity.DebuffDuration = Timer;
        }
        else if (Status == "Buffed")
        {
            Entity.BuffDuration = Timer;
        }
    }

    public void DecreaseDuration(string Status, Entities Entity)
    {
        if (Status == "Stunned")
        {
            Entity.StunDuration--;
        }
        else if (Status == "Debuffed")
        {
            Entity.DebuffDuration--;
        }
        else if (Status == "Buffed")
        {
            Entity.BuffDuration--;
        }
    }

    //Returns a choosen status state.
    public bool GetStatus(string Status, Entities Entity)
    {
        bool RealStatus = false;

        if (Status == "Stunned")
        {
            RealStatus = Entity.Stunned;
        }
        else if (Status == "Debuffed")
        {
            RealStatus = Entity.Debuffed;
        }
        else if (Status == "Buffed")
        {
            RealStatus = Entity.Buffed;
        }
        else if (Status == "Defend")
        {
            RealStatus = Entity.Defending;
        }

        return RealStatus;
    }

    public int GetDuration(string Status, Entities Entity)
    {
        int RealDuration = 0;

        if (Status == "Stunned")
        {
            RealDuration = Entity.StunDuration;
        }
        else if (Status == "Debuffed")
        {
            RealDuration = Entity.DebuffDuration;
        }
        else if (Status == "Buffed")
        {
            RealDuration = Entity.BuffDuration;
        }

        return RealDuration;
    }

    public void AddDamage(int Damage , Entities Entity)
    {
        Entity.Damage1 += Damage;
        Entity.Damage2 += Damage;
    }

    public void RemoveDamage(int Damage, Entities Entity)
    {
        Entity.Damage1 -= Damage;
        Entity.Damage2 -= Damage;
    }



    //Allows Basic Enemies to attack the player.
        public void BasicEnemyAttacking1(Entities Attacker, Entities Defender)
    {
        //Skips turn if the attacker is stunned.
        if (Attacker.GetStatus("Stunned", Attacker))
        {
            Console.WriteLine($"{Attacker.Name} is stunned...");
            return;
        }

        //Attacker is not stunned, attack resumes.
        Defender.TakeDamage1(Attacker, Defender);
    }

    public void BasicEnemyAttacking2(Entities Attacker, Entities Defender)
    {
        //Skips turn if the attacker is stunned.
        if (Attacker.GetStatus("Stunned", Attacker))
        {
            Console.WriteLine($"{Attacker.Name} is stunned...");
            return;
        }

        //Attacker is not stunned, attack resumes.
        Defender.TakeDamage2(Attacker, Defender);
    }

    //Allows the entity to take damage.
    public void TakeDamage1(Entities Attacker, Entities Entity)
    {
        Random RND = new();

        //Creates a more random damage output.
        int RealDamage = RND.Next(Math.Max(0, Attacker.Damage1 - 20), Attacker.Damage1 + 20);

        //Determines if attack is a crit.
        int CritRoll = RND.Next (0,101);
        if (CritRoll <= Attacker.CritChance)
        {
            RealDamage = (int)Math.Round(RealDamage * 1.5);
        }

        Entity.HP -= Math.Max(0, RealDamage - Entity.Defence);
    }

        public void TakeDamage2(Entities Attacker, Entities Entity)
    {
        Random RND = new();

        //Creates a more random damage output.
        int RealDamage = RND.Next(Math.Max(0, Attacker.Damage2 - 20), Attacker.Damage2 + 20);

        //Determines if attack is a crit.
        int CritRoll = RND.Next (0,101);
        if (CritRoll <= Attacker.CritChance)
        {
            RealDamage = (int)Math.Round(RealDamage * 1.5);
        }

        Entity.HP -= Math.Max(0, RealDamage - Entity.Defence);
    }

    //Allows the entity to increase their defence during a turn.
    public abstract void Defend(bool State, Entities Entity);

}
//Class for Player classes that inherit the Class Entities.
class Player : Entities
{
    //Attributes given to objects (Constructor).
    public string SkillName1 { get; set; }
    public string Skill1Type { get; set; }
    public int Skill1EffectVal { get; set; }
    public string SkillName2 { get; set; }
    public string Skill2Type { get; set; }
    public int Skill2EffectVal { get; set; }
    public int SkillTimer { get; set; }
    public int[] PlayerPos { get;} = [0,0];

    public Player(string pName, int pHP, string pAttack1, int pDamage1,
                   string pAttack2, int pDamage2, string pSkill1, string pSkill1Type,
                   int pSkill1EffectVal, string pSkill2, string pSkill2Type,
                   int pSkill2EffectVal, int pSkillTimer, int pDefence, int pCritChance, bool pDefending)
                   : base(pName, pHP,pAttack1, pDamage1, pAttack2, pDamage2, pDefence, pCritChance,pDefending)
    {
        MaxHP = pHP;
        SkillName1 = pSkill1;
        Skill1Type = pSkill1Type;
        Skill1EffectVal = pSkill1EffectVal;
        SkillName2 = pSkill2;
        Skill2Type = pSkill2Type;
        Skill2EffectVal = pSkill2EffectVal;
        SkillTimer = pSkillTimer;
    }

    //Class Methods.


    public void Attacking1(Player Attacker, Entities Defender)
    {
        //Skips turn if the attacker is stunned.
        if (Attacker.GetStatus("Stunned", Attacker))
        {
            Console.WriteLine($"{Attacker.Name} is stunned...");
            return;
        }

        //Attacker is not stunned, attack resumes.
        Defender.TakeDamage2(Attacker, Defender);
    }

    
    //Identical to attacking 1, but with the second player attack.
    public void Attacking2(Player Attacker, Entities Defender)
    {
        //Skips turn if the attacker is stunned.
        if (Attacker.GetStatus("Stunned", Attacker))
        {
            Console.WriteLine($"{Attacker.Name} is stunned...");
            return;
        }

        //Attacker is not stunned, attack resumes.
        Defender.TakeDamage2(Attacker, Defender);
    }

    //Skill Usage in battle.
    public void SkillUsage1(Player Attacker, Entities Defender)
    {
            switch (Attacker.Skill1Type)
            {
                //Applies stun values.
                case "Stun":
                    Defender.SetStatus("Stunned", true, Defender);
                    Defender.SetDuration("Stunned", Attacker.Skill1EffectVal, Defender);
                    break;
                
                //Heals the player to max HP or lower.
                case "Heal":
                    Attacker.HP = Math.Min(Attacker.MaxHP, Attacker.HP + Attacker.Skill1EffectVal);
                    break;
                
                //Gives the player a damage buff.
                case "DamageBuff":
                    Attacker.AddDamage(Attacker.Skill1EffectVal, Attacker);
                    Attacker.SetStatus("Buffed", true, Attacker);
                    Attacker.SetDuration("Buffed", Attacker.SkillTimer, Attacker);
                    break;
                
                //Gives the enemy a damage debuff.
                case "DamageDebuff":
                    Defender.RemoveDamage(Attacker.Skill1EffectVal, Defender);
                    Defender.SetStatus("Debuffed", true, Defender);
                    Defender.SetDuration("Debuffed", Attacker.SkillTimer, Defender);
                    break;
                
                //Skill is not functional.
                default:
                    break;
            }
    }

    //Identitcal to SkillUsage1, but the second skill values are used instead.
    public void SkillUsage2(Player Attacker, Entities Defender)
    {
            switch (Attacker.Skill2Type)
            {
                //Applies stun values.
                case "Stun":
                    Defender.SetStatus("Stunned", true, Defender);
                    Defender.SetDuration("Stunned", Attacker.Skill2EffectVal, Defender);
                    break;
                
                //Heals the player to max HP or lower.
                case "Heal":
                    Attacker.HP = Math.Min(Attacker.MaxHP, Attacker.HP + Attacker.Skill2EffectVal);
                    break;
                
                //Gives the player a damage buff.
                case "DamageBuff":
                    Attacker.AddDamage(Attacker.Skill2EffectVal, Attacker);
                    Attacker.SetStatus("Buffed", true, Attacker);
                    Attacker.SetDuration("Buffed", Attacker.SkillTimer, Attacker);
                    break;
                
                //Gives the enemy a damage debuff.
                case "DamageDebuff":
                    Defender.RemoveDamage(Attacker.Skill2EffectVal, Defender);
                    Defender.SetStatus("Debuffed", true, Defender);
                    Defender.SetDuration("Debuffed", Attacker.SkillTimer, Defender);
                    break;
                
                //Skill is not functional.
                default:
                    break;
            }
    }

    //Lower defence bonus is given to the player when defending.
    override public void Defend(bool State, Entities player)
    {
        //Defend is used.
        if (State == true)
        {
            //Increases player defence by 1.5 times.
            player.Defence = int.Parse(Math.Round(player.Defence * 1.5).ToString());
            player.Defending = true;
        }

        //Defend runs out next turn.
        else if (State == false)
        {
            player.Defence = int.Parse(Math.Round(player.Defence / 1.5).ToString());
            player.Defending = false;
        }
    }

    
    //Ticks the timer on all effects and resets them once the timers hit 0.
    public void SkillTimerCountdown(Player Attacker, Entities Defender)
    {
        //Resetting the player damage buff.
        if (Attacker.GetStatus("Buffed", Attacker))
        {
            Attacker.DecreaseDuration("Buffed", Attacker);
            if (Attacker.GetDuration("Buffed", Attacker) <= 0)
            {
                Attacker.SetStatus("Buffed", false, Attacker);
                Attacker.RemoveDamage(Attacker.Skill1EffectVal, Attacker);
            }
        }
        //Resetting the enemy damage debuff.
        if (Defender.GetStatus("Debuffed", Defender))
        {
            Defender.DecreaseDuration("Debuffed", Defender);
            if (Defender.GetDuration("Debuffed", Defender) <= 0)
            {
                Defender.SetStatus("Debuffed", false, Defender);
                Defender.AddDamage(Attacker.Skill1EffectVal, Defender);
            }
        }
        //Resetting the enemy stun.
        if (Defender.GetStatus("Stunned", Defender))
        {
            Defender.DecreaseDuration("Stunned", Defender);
            if (Defender.GetDuration("Stunned", Defender) <= 0)
            {
                Defender.SetStatus("Stunned", false, Defender);
            }
        }

        //Resets the defending state of the player and enemy (Includes boolean logic and defence values).
        
    }
}

//Class for the bosses.
class Bosses : Entities
{
    //Attributes given to objects (Constructor).
    private string BossSkillName1 { get; set; }
    private string BossSkill1Type { get; set; }
    public int BossSkill1EffectVal { get; set; }
    private string BossSkillName2 { get; set; }
    private string BossSkill2Type { get; set; }
    public int BossSkill2EffectVal { get; set; }

    public Bosses(string pName, int pHP, string pAttack1, int pDamage1,
                   string pAttack2, int pDamage2, string pBossSkill1, string pBossSkill1Type,
                   int pBossSkill1EffectVal, string pBossSkill2, string pBossSkill2Type,
                   int pBossSkill2EffectVal, int pDefence, bool pDefending, int pCritChance)
                   : base(pName, pHP,pAttack1, pDamage1, pAttack2, pDamage2, pDefence, pCritChance, pDefending)
                   
    {
        MaxHP = pHP;
        BossSkillName1 = pBossSkill1;
        BossSkill1Type = pBossSkill1Type;
        BossSkill1EffectVal = pBossSkill1EffectVal;
        BossSkillName2 = pBossSkill2;
        BossSkill2Type = pBossSkill2Type;
        BossSkill2EffectVal = pBossSkill2EffectVal;
    }

    //Own Defence values.
    override public void Defend(bool State, Entities Boss)
    {
        //Defend is used.
        if (State == true)
        {
            //Increases player defence by 2 times.
            Boss.Defence *= 2;
            Boss.Defending = true;
        }

        //Defend runs out next turn.
        else if (State == false)
        {
            Boss.Defence /= 2;
            Boss.Defending = false;
        }
    }
}

//Class for Basic Enemies in encounters.
class BasicEnemy(string pName, int pHP, string pAttack1, int pDamage1,
               string pAttack2, int pDamage2, int pDefence, int pCritChance, bool pDefending) : Entities(pName, pHP,pAttack1, pDamage1, pAttack2, pDamage2, pDefence, pCritChance, pDefending)
{

    override public void Defend(bool State, Entities Enemy)
    {
        //Defend is used.
        if (State == true)
        {
            //Increases player defence by 1.5 times.
            Enemy.Defence = int.Parse(Math.Round(Enemy.Defence * 1.5).ToString());
            Enemy.Defending = true;
        }

        //Defend runs out next turn.
        else if (State == false)
        {
            Enemy.Defence = int.Parse(Math.Round(Enemy.Defence / 1.5).ToString());
            Enemy.Defending = false;
        }
    }
}

//Used as a tool for naviagtion and displaying the map to the payer.
class Map
{
    //Attributes given to objects (Constructor).
    public string[,] GameMap {get; set;} = new string[10, 10];


    //Creates the map used within the game and navigation.
    public static void CreateMap(string[,] GameMap)
    {
        for (int row = 0; row < GameMap.GetLength(0); row++)
        {
            for (int column = 0; column < GameMap.GetLength(1); column++)
            {
                GameMap[row, column] = "[.]";
            }
        }

        int Copies = 0;
        Random rand = new();
        //Rows == X and Y coordinates, Columns == number of positions.
        int[,] Boss = new int[2, 3];
        int[,] Event = new int[2, 7];
        int[,] Encounters = new int[2, 14];
        int[,] HealingWells = new int[2, 3];

        //Ensuring there are no copies of set coordinates (Except for copies withing the same array).
        while(true)
        {
            //Encounter Coordinates.
            Encounters = new int[,]
            {
                {rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0))},
                {rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1))}
            };

            //Healing Well Coordinates.
            HealingWells = new int[,]
            {
                {rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0))},
                {rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1))}
            };
            
            //Boss Coordinates.
            Boss = new int[,]
            {
                {rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0))},
                {rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1))}
            };

            //Event Coordiantes.
            Event = new int[,]
            {
                {rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0)), rand.Next(GameMap.GetLength(0))},
                {rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1)), rand.Next(GameMap.GetLength(1))}
            };

            //Checking for copies.
            for (int boss = 0; boss < Boss.GetLength(1); boss++)
            {
                for (int evt = 0; evt < Event.GetLength(1); evt++)
                {
                    for (int enc = 0; enc < Encounters.GetLength(1); enc++)
                    {
                        for (int hw = 0; hw < HealingWells.GetLength(1); hw++)
                        {
                            if (Boss[0, boss] == Event[0, evt] && Boss[1, boss] == Event[1, evt]
                                || Boss[0, boss] == Encounters[0, enc] && Boss[1, boss] == Encounters[1, enc]
                                || Event[0, evt] == Encounters[0, enc] && Event[1, evt] == Encounters[1, enc]
                                || Boss[0, boss] == HealingWells[0, hw] && Boss[1, boss] == HealingWells[1, hw]
                                || Event[0, evt] == HealingWells[0, hw] && Event[1, evt] == HealingWells[1, hw]
                                || Encounters[0, enc] == HealingWells[0, hw] && Encounters[1, enc] == HealingWells[1, hw]
                                )
                                
                            {
                                Copies++; //Copy is found.
                            }
                        }
                    }
                }
            }

            if (Copies > 0)
            {
                //Resseting for next check.
                Copies = 0;
            }
            else
            {
                break; //Exits while loop if there are no copies.
            }
        }

        //Implimenting values into the passed array.

        //Inputs a "!" at the Boss coordiantes.
        for (int i = 0; i < Boss.GetLength(1); i++)
        {
            GameMap[Boss[0, i], Boss[1, i]] = "[!]";
        }

        //Inputs a "?" at the Events coordinates.
        for (int i = 0; i < Event.GetLength(1); i++)
        {
            GameMap[Event[0, i], Event[1, i]] = "[?]";
        }

        //Inputs a "E" at the Encounters coordinates.
        for (int i = 0; i < Encounters.GetLength(1); i++)
        {
            GameMap[Encounters[0, i], Encounters[1, i]] = "[E]";
        }

        //Inputs a "H" at the Healing Well coordinates.
        for (int i = 0; i < HealingWells.GetLength(1); i++)
        {
            GameMap[HealingWells[0, i], HealingWells[1, i]] = "[H]";
        }

        //Imnplementing base values for the rest of the map.
        for (int x = 0; x < GameMap.GetLength(0); x++)
        {
            for (int y = 0; y < GameMap.GetLength(1); y++)
            {
                //If no Boss or Event is at cordinates, base values are added.
                if (GameMap[x,y] == null)
                {
                    GameMap[x,y] = "[.]";
                }
            }
        }
        //The player marker is drawn separately from the room underneath it.
        GameMap[0,0] = "[.]";

        //Places the final boss on the last square for now.
        GameMap[9,9] = "[!!!]";
    }


    //Displays the map to the player.
    public static void MapDisplay(string[,] Map, Player player)
    {
        //Displays the map.
        for (int x = 0 ; x < Map.GetLength(0) ; x++)
        {
            for (int y = 0 ; y < Map.GetLength(1) ; y++)
            {
                string room = x == player.PlayerPos[0] && y == player.PlayerPos[1]
                    ? "[X]"
                    : Map[x, y];
                Console.Write($" {room} "); //Requies formatting.
            }
            Console.WriteLine();
        }
        //Map Key incuded.
        Console.WriteLine("X = Player");
        Console.WriteLine("H = Healing Well");
        Console.WriteLine("E = Encounter");
        Console.WriteLine("? = Event");
        Console.WriteLine("! = Boss");
        Console.WriteLine("!!! = Final Boss"); //To be decided...
    }

    //Allows the player to move across rooms in the map.
    public static bool MapMovement(ref Player player, string[,] GameMap, string move, out string enteredRoom)
    {
        int horizontal = 0;
        int vertical = 0;

        switch (move)
        {
            case "W":
                horizontal = -1;
                break;
            case "A":
                vertical = -1;
                break;
            case "S":
                horizontal = 1;
                break;
            case "D":
                vertical = 1;
                break;
            default:
                Console.WriteLine("Invalid move. Please enter W, A, S, or D.");
                enteredRoom = string.Empty;
                return false;
        }

        int nextRow = player.PlayerPos[0] + horizontal;
        int nextColumn = player.PlayerPos[1] + vertical;

        if (nextRow < 0 || nextRow >= GameMap.GetLength(0) ||
            nextColumn < 0 || nextColumn >= GameMap.GetLength(1))
        {
            Console.WriteLine("You cannot move outside the map boundaries.");
            enteredRoom = string.Empty;
            return false;
        }

        enteredRoom = GameMap[nextRow, nextColumn];
        player.PlayerPos[0] = nextRow;
        player.PlayerPos[1] = nextColumn;
        return true;
    }

}

class Rooms
{
    //Attributes.
    public string RoomType { get; set; }
    public string RoomDescription { get; set; }
    public Player Player { get; set; }
    public BasicEnemy basicEnemy { get; set; }
    public Bosses Boss { get; set; }
    //public BattleSystem Battle { get; set; }

    //Constructor
    public Rooms(string pRoomType, string pRoomDescription, Player pPlayer, BasicEnemy pbasicEnemy, Bosses pBoss /*,BattleSystem pBattle*/)
    {
        RoomType = pRoomType;
        RoomDescription = pRoomDescription;
        Player Player = pPlayer;
        BasicEnemy basicEnemy = pbasicEnemy;
        Bosses Boss = pBoss;
        //BattleSystem Battle = pBattle;
    }

    //Room interaction with an event room.
    public void EventRoom()
    {
        //Randomly generates an event for the player to encounter.
        Random rand = new();
        int eventType = rand.Next(1, 5); // Generates a random number between 1 and 4.

        switch (eventType)
        {
            case 1:
                Console.WriteLine("You found a treasure chest! You gain some gold.");
                break;
            case 2:
            //Inventory needs to be created.
                Console.WriteLine("You found a treasure chest! You found an item. (see it in the inventory)");
                break;
            case 3:
                Console.WriteLine("You encounter a wandering merchant. You can buy items here.");
                break;
            case 4:
            //Will be randomised with different text.
                Console.WriteLine("You stumble upon a hidden trap! You lose some health.");
                break;
            default:
                Console.WriteLine("Nothing happens.");
                break;
        }
    }

    //Player encounters a normal enemy.
    /* public void BasicEncounterRoom(Player player, BasicEnemy basicEnemy, BattleSystem Battle)
    {
        Battle.BattleLoop(player, basicEnemy);
    }

    //Player encounters a boss enemy.
    public void BossEncounterRoom(Player player, Bosses Boss, BattleSystem Battle)
    {
        Battle.BattleLoop(player, Boss);
    }*/

    public void HealingFountain(Player player)
    {
        Random rand = new();
        int Selected = rand.Next(1,5);

        switch(Selected)
        {
            case 1: Console.WriteLine("Within the rooms lies a fountain, crumbling at the edges of the bowl...it almost looks broken."); break;
            case 2: Console.WriteLine("As the last room fades to darkness, a statue lights up in the new rooms ahead of you. It holds some bright liquid."); break;
            case 3: Console.WriteLine("Something revolting brews from a barrel in the middle of the room..."); break;
            case 4: Console.WriteLine("Oddly, I river flows through this room...although it is blocking travel through itself. The water looks mostly consumable."); break;
    }
}
}