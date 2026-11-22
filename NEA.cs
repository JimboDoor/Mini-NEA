//Main program.
var Map = new Map();
Map.CreateMap(Map.GameMap);
Map.MapDisplay(Map.GameMap);

//Characters (Needs selection screen at start + needs to inheret and have a seperate class + more moves/actions needed).
Entities[] Classes =
{
    
};

//Enemies (Needs to be implimented as bots + choosen randomly, maybe more than one at a time + Bosses needed in own entities/class)
Entities[] Enemies =
{
    
};



//Classs blueprint for the entities in the game.
class Entities (string pName, int pHP, string pAttack1, int pDamage1, string pAttack2, int pDamage2, int pDefence, int pCritChance, bool pStunned = false, int pStunDuration = 0, bool pDebuffed = false, int pDebuffDuration = 0, bool pBuffed = false, int pBuffDuration = 0)
{
    //Attributes given to objects (Constructor).
    private string Name {get; set;} = pName;
    public int HP {get; set;} = pHP;
    public int MaxHP {get; set;} = pHP;
    private string Attack1 {get; set;} = pAttack1;
    public int Damage1 {get; set;} = pDamage1;
    private string Attack2 {get; set;} = pAttack2;
    public int Damage2 {get; set;} = pDamage2;
    private int Defence {get; set;} = pDefence;
    private int CritChance {get; set;} = pCritChance;
    public bool Stunned {get; set;} = pStunned;
    public int StunDuration {get; set;} = pStunDuration;
    public bool Debuffed {get; set;} = pDebuffed;
    public int DebuffDuration {get; set;} = pDebuffDuration;
    public bool Buffed {get; set;} = pBuffed;
    public int BuffDuration {get; set;} = pBuffDuration;

    //Attacks 1 and 2.
    //Includes crits.
    //May want specific effects to go along with some attacks.
    public static void Attacking1(Entities Attacker, ref Entities Defender)
    {
        //Skips turn if the attacker is stunned.
        if (Attacker.Stunned)
        {
            Console.WriteLine($"{Attacker.Name} is stunned and cannot attack!");
            return;
        }

        //Attacker is not stunned, attack resumes.
        Random RND = new();

        //Creates a more random damage output.
        Attacker.Damage1 = RND.Next(Math.Max(0, Attacker.Damage1 - 20), Attacker.Damage1 + 20);

        //Determines if attack is a crit.
        int CritRoll = RND.Next (0,101);
        if (CritRoll <= Attacker.CritChance)
        {
            Attacker.Damage1 = int.Parse(Math.Round(Attacker.Damage1 * 1.5).ToString());
        }
        Attacker.Damage1 -= Defender.Defence;
        
        Defender.HP -= Attacker.Damage1;
    }

    //Identitcal to Attacking1, but the second attack values are used instead.
    public static void Attacking2(Entities Attacker, ref Entities Defender)
    {
        //Skips turn if the attacker is stunned.
        if (Attacker.Stunned)
        {
            Console.WriteLine($"{Attacker.Name} is stunned and cannot attack!");
            return;
        }

        //Attacker is not stunned, attack resumes.
        Random RND = new();

        //Creates a more random damage output.
        Attacker.Damage2 = RND.Next(Math.Max(0, Attacker.Damage2 - 20), Attacker.Damage2 + 20);

        //Determines if attack is a crit.
        int CritRoll = RND.Next (0,101);
        if (CritRoll <= Attacker.CritChance)
        {
            Attacker.Damage2 = int.Parse(Math.Round(Attacker.Damage2 * 1.5).ToString());
        }
        Attacker.Damage2 -= Defender.Defence;
        
        Defender.HP -= Attacker.Damage2;
    }

    public static void Defend(Entities Defender)
    {
        //Doubles the defence of the entity for the next turn.
        Defender.Defence *= 2;
        Defender.Defending = true;
    }

    //Random room events






    //Collection of items (Needs own class!!!!)





    //Battle choices (Bot required) + turns + Boss Detection + Continuations.
}
//Class for Player classes that inherit the Class Entities.
class Player : Entities
{
    //Attributes given to objects (Constructor).
    private string SkillName1 { get; set; }
    private string Skill1Type { get; set; }
    private int Skill1EffectVal { get; set; }
    private string SkillName2 { get; set; }
    private string Skill2Type { get; set; }
    private int Skill2EffectVal { get; set; }
    private int SkillTimer { get; set; }
    public int[] PlayerPos { get;} = [0,0];

    public Player(string pName, int pHP, string pAttack1, int pDamage1,
                   string pAttack2, int pDamage2, string pSkill1, string pSkill1Type,
                   int pSkill1EffectVal, string pSkill2, string pSkill2Type,
                   int pSkill2EffectVal, int pSkillTimer, int pDefence, int pCritChance)
                   : base(pName, pHP,pAttack1, pDamage1, pAttack2, pDamage2, pDefence, pCritChance)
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

    //Skill Usage in battle.
    public static void SkillUsage1(ref Player Attacker, ref Entities Defender)
    {
            switch (Attacker.Skill1Type)
            {
                //Applies stun values.
                case "Stun":
                    Defender.Stunned = true;
                    Defender.StunDuration = Attacker.Skill1EffectVal;
                    break;
                //Heals the player to max HP or lower.
                case "Heal":
                    Attacker.HP = Math.Min(Attacker.MaxHP, Attacker.HP + Attacker.Skill1EffectVal);
                    break;
                //Gives the player a damage buff.
                case "DamageBuff":
                    Attacker.Damage1 = Defender.Damage1 + Attacker.Skill1EffectVal;
                    Attacker.Damage2 = Defender.Damage2 + Attacker.Skill1EffectVal;
                    Attacker.Buffed = true;
                    Attacker.BuffDuration = Attacker.SkillTimer;
                    break;
                //Gives the enemy a damage debuff.
                case "DamageDebuff":
                    Defender.Damage1 -= Attacker.Skill1EffectVal;
                    Defender.Damage2 -= Attacker.Skill1EffectVal;
                    Defender.Debuffed = true;
                    Defender.DebuffDuration = Attacker.SkillTimer;
                    break;
                //Skill is not functional.
                default:
                    break;
            }
    }

    //Identitcal to SkillUsage1, but the second skill values are used instead.
    public static void SkillUsage2(ref Player Attacker, ref Entities Defender)
    {
            switch (Attacker.Skill2Type)
            {
                //Applies stun values.
                case "Stun":
                    Defender.Stunned = true;
                    Defender.StunDuration = Attacker.Skill2EffectVal;
                    break;
                //Heals the player to max HP or lower.
                case "Heal":
                    Attacker.HP = Math.Min(Attacker.MaxHP, Attacker.HP + Attacker.Skill2EffectVal);
                    break;
                //Gives the player a damage buff.
                case "DamageBuff":
                    Attacker.Damage1 = Defender.Damage1 + Attacker.Skill2EffectVal;
                    Attacker.Damage2 = Defender.Damage2 + Attacker.Skill2EffectVal;
                    Attacker.Buffed = true;
                    Attacker.BuffDuration = Attacker.SkillTimer;
                    break;
                //Gives the enemy a damage debuff.
                case "DamageDebuff":
                    Defender.Damage1 -= Attacker.Skill2EffectVal;
                    Defender.Damage2 -= Attacker.Skill2EffectVal;
                    Defender.Debuffed = true;
                    Defender.DebuffDuration = Attacker.SkillTimer;
                    break;
                //Skill is not functional.
                default:
                    break;
            }
    }

    //Ticks the timer on all effects and resets them accordingly.
    public static void SkillTimerCountdown(ref Player Attacker, ref Entities Defender)
    {
        //Resetting the player damage buff.
        if (Attacker.Buffed)
        {
            Attacker.BuffDuration--;
            if (Attacker.BuffDuration <= 0)
            {
                Attacker.Buffed = false;
                Attacker.Damage1 = Defender.Damage1 - Attacker.Skill1EffectVal;
                Attacker.Damage2 = Defender.Damage2 - Attacker.Skill1EffectVal;
            }
        }
        //Resetting the enemy damage debuff.
        if (Defender.Debuffed)
        {
            Defender.DebuffDuration--;
            if (Defender.DebuffDuration <= 0)
            {
                Defender.Debuffed = false;
                Defender.Damage1 += Attacker.Skill1EffectVal;
                Defender.Damage2 += Attacker.Skill1EffectVal;
            }
        }
        //Resetting the enemy stun.
        if (Defender.Stunned)
        {
            Defender.StunDuration--;
            if (Defender.StunDuration <= 0)
            {
                Defender.Stunned = false;
            }
        }
        //Resets the defending state of the player and enemy (Includes boolean logic and defence values).
        if (Attacker.Defending)
        {
            Attacker.Defending = false;
            Attacker.Defence /= 2;
        }
        if (Defender.Defending)
        {
            Defender.Defending = false;
            Defender.Defence /= 2;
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
        //Places the starting player position at index [0,0].
        GameMap[0,0] = "[X]";

        //Places the final boss on the last square for now.
        GameMap[9,9] = "[!!!]";
    }


    //Displays the map to the player.
    public static void MapDisplay(string[,] Map)
    {
        //Displays the map.
        for (int x = 0 ; x < Map.GetLength(0) ; x++)
        {
            for (int y = 0 ; y < Map.GetLength(1) ; y++)
            {
                Console.Write($" {Map[x, y]} "); //Requies formatting.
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
    public static void MapMovement(ref Player player, string[,] GameMap)
    {
        Console.WriteLine("Enter your move (W/A/S/D): ");
        string move = Console.ReadLine().ToUpper();

        switch (move)
        {
            case "W":
                MapUpdater(ref player, -1, 0, GameMap);
                break;
            case "A":
                MapUpdater(ref player, 0, -1, GameMap);
                break;
            case "S":
                MapUpdater(ref player, 1, 0, GameMap);
                break;
            case "D":
                MapUpdater(ref player, 0, 1, GameMap);
                break;
            default:
                Console.WriteLine("Invalid move. Please enter W, A, S, or D.");
                break;
        }
    }


    //Updates the map with player movement and checks to see if the move is valid.
    public static void MapUpdater(ref Player player, int Horizontal, int Vertical, string[,] GameMap)
    {
        if (player.PlayerPos[0] + Horizontal < 0 || player.PlayerPos[0] + Horizontal >= 10 ||
            player.PlayerPos[1] + Vertical < 0 || player.PlayerPos[1] + Vertical >= 10)
        {
            Console.WriteLine("You cannot move outside the map boundaries.");
            return;
        }
        //Updates the map with the new player position.
        player.PlayerPos[0] += Horizontal;
        player.PlayerPos[1] += Vertical;


        //Updates the map display with the new player position.
        for (int x = 0; x < GameMap.GetLength(0); x++)
        {
            for (int y = 0; y < GameMap.GetLength(1); y++)
            {
                if (x == player.PlayerPos[0] && y == player.PlayerPos[1])
                {
                    GameMap[x, y] = "[X]";
                }
                else if (GameMap[x, y] == "[X]")
                {
                    GameMap[x, y] = "[.]"; // Reset previous position to empty
                }
            }
        }
    }

}

class Rooms : Map
{
    //Attributes given to objects (Constructor).
    private string RoomType { get; set; }
    private string RoomDescription { get; set; }

    public Rooms(string pRoomType, string pRoomDescription)
    {
        RoomType = pRoomType;
        RoomDescription = pRoomDescription;
    }


    public static void EventRoom()
    {
        //Randomly generates an event for the player to encounter.
        Random rand = new();
        int eventType = rand.Next(1, 5); // Generates a random number between 1 and 4

        switch (eventType)
        {
            case 1:
                Console.WriteLine("You found a treasure chest! You gain some gold.");
                break;
            case 2:
                Console.WriteLine("You found a treasure chest! You found an item. (see it in the inventory)");
                break;
            case 3:
                Console.WriteLine("You encounter a wandering merchant. You can buy items here.");
                break;
            case 4:
                Console.WriteLine("You stumble upon a hidden trap! You lose some health.");
                break;
            default:
                Console.WriteLine("Nothing happens.");
                break;
        }
    }
}

class BattleSystem
{
    //Attributes given to objects (Constructor).
    private Entities Player { get; set; }
    private Entities Enemy { get; set; }

    public BattleSystem(Player pPlayer, Entities pEnemy)
    {
        Player = pPlayer;
        Enemy = pEnemy;
    }

    //Battle System Methods.

    //Battle Loop.
    public static void BattleLoop(ref Player player, ref Entities enemy)
    {
        while (player.HP > 0 && enemy.HP > 0)
        {
            //Player's turn
            Console.WriteLine("Choose your action: 1. Attack 1 2. Attack 2 3. Use Skill");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Entities.Attacking1(player, ref enemy);
                    break;
                case "2":
                    Entities.Attacking2(player, ref enemy);
                    break;
                case "3":
                    Player.SkillUsage1(ref player, ref enemy);
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    continue;
            }

            //Check if enemy is defeated
            if (enemy.HP <= 0)
            {
                Console.WriteLine($"{enemy.Name} has been defeated!");
                break;
            }

            //Enemy's turn
            Random rand = new();
            int enemyChoice = rand.Next(1, 3); // Randomly choose between attack 1 and attack 2

            if (enemyChoice == 1)
            {
                Entities.Attacking1(enemy, ref player);
            }
            else
            {
                Entities.Attacking2(enemy, ref player);
            }

            //Check if player is defeated
            if (player.HP <= 0)
            {
                Console.WriteLine($"{player.Name} has been defeated!");
                break;
            }

            //Update skill timers
            Player.SkillTimerCountdown(ref player, ref enemy);
        }
    }
}

class Bosses : Entities
{
    //Attributes given to objects (Constructor).
    private string BossSkillName1 { get; set; }
    private string BossSkill1Type { get; set; }
    private int BossSkill1EffectVal { get; set; }
    private string BossSkillName2 { get; set; }
    private string BossSkill2Type { get; set; }
    private int BossSkill2EffectVal { get; set; }

    public Bosses(string pName, int pHP, string pAttack1, int pDamage1,
                   string pAttack2, int pDamage2, string pBossSkill1, string pBossSkill1Type,
                   int pBossSkill1EffectVal, string pBossSkill2, string pBossSkill2Type,
                   int pBossSkill2EffectVal, int pDefence, int pCritChance)
                   : base(pName, pHP,pAttack1, pDamage1, pAttack2, pDamage2, pDefence, pCritChance)
    {
        MaxHP = pHP;
        BossSkillName1 = pBossSkill1;
        BossSkill1Type = pBossSkill1Type;
        BossSkill1EffectVal = pBossSkill1EffectVal;
        BossSkillName2 = pBossSkill2;
        BossSkill2Type = pBossSkill2Type;
        BossSkill2EffectVal = pBossSkill2EffectVal;
    }
}