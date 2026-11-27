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
abstract class Entities (string pName, int pHP, string pAttack1, int pDamage1, string pAttack2, int pDamage2, int pDefence, bool pDefending = false, int pCritChance, bool pStunned = false, int pStunDuration = 0, bool pDebuffed = false, int pDebuffDuration = 0, bool pBuffed = false, int pBuffDuration = 0)
{
    //Attributes given to objects (Constructor).
    private string Name {get; set;} = pName;
    private int HP {get; set;} = pHP;
    private int MaxHP {get; set;} = pHP;
    private string Attack1 {get; set;} = pAttack1;
    public int Damage1 {get; set;} = pDamage1;
    private string Attack2 {get; set;} = pAttack2;
    public int Damage2 {get; set;} = pDamage2;
    private int Defence {get; set;} = pDefence;
    private bool Defending {get; set;} = pDefending;
    private int CritChance {get; set;} = pCritChance;
    public bool Stunned {get; set;} = pStunned;
    public int StunDuration {get; set;} = pStunDuration;
    public bool Debuffed {get; set;} = pDebuffed;
    public int DebuffDuration {get; set;} = pDebuffDuration;
    public bool Buffed {get; set;} = pBuffed;
    public int BuffDuration {get; set;} = pBuffDuration;

    //Parent Class Methods.

    //Sets the status of buffs/debuffed.
    public static void SetStatus(string Status, bool Setter)
    {
        if (Status == "Stunned")
        {
            Stunned = Setter;
        }
        else if (Status == "Debuffed")
        {
            Debuffed = Setter;
        }
        else if (Status == "Buffed")
        {
            Buffed = Setter;
        }
        else if (Status == "Defend")
        {
            Defending = Setter;
        }
    }

    public static void SetDuration(string Status, int Timer)
    {
        if (Status == "Stunned")
        {
            StunDuration = Timer;
        }
        else if (Status == "Debuffed")
        {
            DebuffDuration = Timer;
        }
        else if (Status == "Buffed")
        {
            BuffDuration = Timer;
        }
    }

    public static void DecreaseDuration(string Status)
    {
        if (Status == "Stunned")
        {
            StunDuration--;
        }
        else if (Status == "Debuffed")
        {
            DebuffDuration--;
        }
        else if (Status == "Buffed")
        {
            BuffDuration--;
        }
    }

    //Returns a choosen status state.
    public static bool GetStatus(string Status)
    {
        bool RealStatus = false;

        if (Status == "Stunned")
        {
            RealStatus = Stunned;
        }
        else if (Status == "Debuffed")
        {
            RealStatus = Debuffed;
        }
        else if (Status == "Buffed")
        {
            RealStatus = Buffed;
        }
        else if (Status == "Defend")
        {
            RealStatus = Defending;
        }

        return RealStatus;
    }

    public static int GetDuration(string Status)
    {
        int RealDuration = false;

        if (Status == "Stunned")
        {
            RealDuration = StunnedDuration;
        }
        else if (Status == "Debuffed")
        {
            RealDuration = DebuffDuration;
        }
        else if (Status == "Buffed")
        {
            RealDuration = BuffDuration;
        }

        return RealDuration;
    }

    public static void AddDamage(int Damage)
    {
        Damage1 += Damage;
        Damage2 += Damage;
    }

    public static void RemoveDamage(int Damage)
    {
        Damage1 -= Damage;
        Damage2 -= Damage;
    }

    //Allows the entity to attack with crits and other effects.
    public abstract void Attacking1(Entities Attacker, Entities Defender);

    //Identitcal to Attacking1, but the second attack values are used instead.
    public abstract void Attacking2(Entities Attacker, Entities Defender);

    //Special Entities can use skills of up to 2.
    public abstract void SkillUsage1(Entities Attacker, Entities Defender);
    public abstract void SkillUsage2(Entities Attacker, Entities Defender);

    //Allows the entity to increase their defence during a turn.
    public abstract void Defend(bool State);

    //Allows the entity to take damage.
    public abstract void TakeDamage(int Damage);


}
//Class for Player classes that inherit the Class Entities.
class Player : Entities
{
    //Attributes given to objects (Constructor).
    private readonly string SkillName1;
    private readonly string Skill1Type;
    private int Skill1EffectVal { get; set; }
    private readonly string SkillName2;
    private readonly string Skill2Type;
    private int Skill2EffectVal { get; set; }
    private int SkillTimer { get; set; }
    public int[] PlayerPos { get;} = [0,0];

    public Player(string pName, int pHP, string pAttack1, int pDamage1,
                   string pAttack2, int pDamage2, string pSkill1, string pSkill1Type,
                   int pSkill1EffectVal, string pSkill2, string pSkill2Type,
                   int pSkill2EffectVal, int pSkillTimer, int pDefence, bool pDefending, int pCritChance)
                   : base(pName, pHP,pAttack1, pDamage1, pAttack2, pDamage2, pDefence, pDefending, pCritChance)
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


    override public void Attacking1(Player Attacker, Entities Defender)
    {
        //Skips turn if the attacker is stunned.
        if (GetStatus(Stunned))
        {
            Console.WriteLine($"{Attacker.Name} is stunned...");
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
        
        Defender.TakeDamage(Attacker.Damage1);
    }

    //Skill Usage in battle.
    public static void SkillUsage1(ref Player Attacker, Entities Defender)
    {
            switch (Attacker.Skill1Type)
            {
                //Applies stun values.
                case "Stun":
                    Defender.SetStatus("Stunned", true);
                    Defender.SetDuration("Stunned", Attacker.Skill1EffectVal);
                    break;
                
                //Heals the player to max HP or lower.
                case "Heal":
                    Attacker.HP = Math.Min(Attacker.MaxHP, Attacker.HP + Attacker.Skill1EffectVal);
                    break;
                
                //Gives the player a damage buff.
                case "DamageBuff":
                    Attacker.AddDamage(Attacker.Skill1EffectVal);
                    Attacker.SetStatus("Buffed", true);
                    Attacker.SetDuration("Buffed", Attacker.SkillTimer);
                    break;
                
                //Gives the enemy a damage debuff.
                case "DamageDebuff":
                    Defender.RemoveDamage(Attacker.Skill1EffectVal);
                    Defender.SetStatus("Debuffed", true);
                    Defender.SetDuration("Debuffed", Attacker.SkillTimer);
                    break;
                
                //Skill is not functional.
                default:
                    break;
            }
    }

    //Identitcal to SkillUsage1, but the second skill values are used instead.
    public static void SkillUsage2(ref Player Attacker, Entities Defender)
    {
            switch (Attacker.Skill2Type)
            {
                //Applies stun values.
                case "Stun":
                    Defender.SetStatus("Stunned", true);
                    Defender.SetDuration("Stunned", Attacker.Skill2EffectVal);
                    break;
                
                //Heals the player to max HP or lower.
                case "Heal":
                    Attacker.HP = Math.Min(Attacker.MaxHP, Attacker.HP + Attacker.Skill2EffectVal);
                    break;
                
                //Gives the player a damage buff.
                case "DamageBuff":
                    Attacker.AddDamage(Attacker.Skill2EffectVal);
                    Attacker.SetStatus("Buffed", true);
                    Attacker.SetDuration("Buffed", Attacker.SkillTimer);
                    break;
                
                //Gives the enemy a damage debuff.
                case "DamageDebuff":
                    Defender.RemoveDamage(Attacker.Skill2EffectVal);
                    Defender.SetStatus("Debuffed", true);
                    Defender.SetDuration("Debuffed", Attacker.SkillTimer);
                    break;
                
                //Skill is not functional.
                default:
                    break;
            }
    }

    //Lower defence bonus is given to the player when defending.
    override public void Defend(bool State)
    {
        //Defend is used.
        if (State == false)
        {
            //Increases player defence by 1.5 times.
            Defence = Math.Round(Defence * 1.5);
            Defending = true;
        }

        //Defend runs out next turn.
        else if (State == true)
        {
            Defence = Math.Round(Defence / 1.5);
            Defending = false;
        }
    }

    override public void TakeDamage(int Damage)
    {
        HP = Math.Max(0, HP - Damage);
    }

    
    //Ticks the timer on all effects and resets them once the timers hit 0.
    public static void SkillTimerCountdown(ref Entities Attacker, ref Entities Defender)
    {
        //Resetting the player damage buff.
        if (Attacker.GetStatus("Buffed"))
        {
            Attacker.DecreaseDuration("Buffed");
            if (Attacker.GetDuration("Buffed") <= 0)
            {
                Attacker.SetStatus("Buffed", false);
                Attacker.RemoveDamage(Attacker.Skill1EffectVal);
            }
        }
        //Resetting the enemy damage debuff.
        if (Defender.GetStatus("Debuffed"))
        {
            Defender.DecreaseDuration("Debuffed");
            if (Defender.GetDuration("Debuffed") <= 0)
            {
                Defender.SetStatus("Debuffed", false);
                Defender.AddDamage(Attacker.Skill1EffectVal);
            }
        }
        //Resetting the enemy stun.
        if (Defender.GetStatus("Stunned"))
        {
            Defender.DecreaseDuration("Stunned");
            if (Defender.SetDuration("Stunned") <= 0)
            {
                Defender.SetStatus("Stunned", false);
            }
        }

        //Resets the defending state of the player and enemy (Includes boolean logic and defence values).

        Attacker.Defend(Attacker.GetStatus("Defend"));
        Defender.Defend(Defender.GetStatus("Defend"));
        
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
        //Checking to see if the player movemnt will be past the bounderies.
        if (player.PlayerPos[0] + Horizontal < 0 || player.PlayerPos[0] + Horizontal >= 10 ||
            player.PlayerPos[1] + Vertical < 0 || player.PlayerPos[1] + Vertical >= 10)
        {
            Console.WriteLine("You cannot move outside the map boundaries.");
            return; //Returns back to the choices given to the player.
        }
        //Updates the map with the new player position.
        player.PlayerPos[0] += Horizontal;
        player.PlayerPos[1] += Vertical;


        //Updates the map to dislay the new player posiotion.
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
}

//System used when the player encounters a fightable entity.
class BattleSystem
{
    //Attributes.
    private Entities Player { get; set; }
    private Entities Enemy { get; set; }

    //Constructor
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

            //Decifering choice.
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
                //Give rewards.
                break;
            }

            //Enemy's turn
            Random rand = new();
            int enemyChoice = rand.Next(1, 3);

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

/*class Bosses : Entities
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
                   int pBossSkill2EffectVal, int pDefence, bool pDefending, int pCritChance)
                   : base(pName, pHP,pAttack1, pDamage1, pAttack2, pDamage2, pDefence, pDefending, pCritChance)
    {
        MaxHP = pHP;
        BossSkillName1 = pBossSkill1;
        BossSkill1Type = pBossSkill1Type;
        BossSkill1EffectVal = pBossSkill1EffectVal;
        BossSkillName2 = pBossSkill2;
        BossSkill2Type = pBossSkill2Type;
        BossSkill2EffectVal = pBossSkill2EffectVal;
    }
} */

class Enemies : Entities
{
    //Attributes given to objects (Constructor).
    private readonly string SkillName1;
    private readonly string Skill1Type;
    private int Skill1EffectVal { get; set; }
    private readonly string SkillName2;
    private readonly string Skill2Type;
    private int Skill2EffectVal { get; set; }
    private int SkillTimer { get; set; }
    public int[] PlayerPos { get;} = [0,0];

    public Player(string pName, int pHP, string pAttack1, int pDamage1,
                   string pAttack2, int pDamage2, string pSkill1, string pSkill1Type,
                   int pSkill1EffectVal, string pSkill2, string pSkill2Type,
                   int pSkill2EffectVal, int pSkillTimer, int pDefence, bool pDefending, int pCritChance)
                   : base(pName, pHP,pAttack1, pDamage1, pAttack2, pDamage2, pDefence, pDefending, pCritChance)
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