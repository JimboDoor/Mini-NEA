//Main program.
string[,] GameMap = new string[10, 10];
CreateMap(ref GameMap);
MapDisplay(GameMap);

//Characters (Needs selection screen at start + needs to inheret and have a seperate class + more moves/actions needed).
Entities[] Classes =
{
    new("Knight", 300, "Sweeping Sword", 50, "Knighty Duty", 50, 50, 20)
};

//Enemies (Needs to be implimented as bots + choosen randomly, maybe more than one at a time + Bosses needed in own entities/class)
Entities[] Enemies =
{
    new("Skeleton", 100, "Arrow Shot", 30, "Split and Pierce", 55, 20, 35)
};



//Classs blueprint for the entities in the game.
class Entities (string pName, int pHP, string pAttack1, int pDamage1, string pAttack2, int pDamage2, int pDefence, int pCritChance, bool Stunned = false, bool Debuffed = false, bool Buffed = false, int SkillDuration = 0)
{
    //Attributes given to objects (Constructor).
    private string Name {get; set;} = pName;
    private int HP {get; set;} = pHP;
    private int MaxHP {get; set;} = pHP;
    private string Attack1 {get; set;} = pAttack1;
    private int Damage1 {get; set;} = pDamage1;
    private string Attack2 {get; set;} = pAttack2;
    private int Damage2 {get; set;} = pDamage2;
    private int Defence {get; set;} = pDefence;
    private int CritChance {get; set;} = pCritChance;
    public bool Stunned {get;} = Stunned;
    public bool Debuffed {get;} = Debuffed;
    public bool Buffed {get;} = Buffed;
    private int SkillDuration {get; set;} = SkillDuration;

    //Attacks 1 and 2.
    //Includes crits.
    //May want specific effects to go along with some attacks.
    static void Attacking1(Entities Attacker, ref Entities Defender)
    {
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

    //Present movement choice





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
    public int[] PlayerPos { get;} = [0,0];

    public Player(string pName, int pHP, string pAttack1, int pDamage1,
                   string pAttack2, int pDamage2, string pSkill1, string pSkill1Type,
                   int pSkill1EffectVal, string pSkill2, string pSkill2Type,
                   int pSkill2EffectVal, int pDefence, int pCritChance)
                   : base(pName, pHP,pAttack1, pDamage1, pAttack2, pDamage2, pDefence, pCritChance)
    {
        MaxHP = pHP;
        SkillName1 = pSkill1;
        Skill1Type = pSkill1Type;
        Skill1EffectVal = pSkill1EffectVal;
        SkillName2 = pSkill2;
        Skill2Type = pSkill2Type;
        Skill2EffectVal = pSkill2EffectVal;
    }

    //Class Methods.

    //Skill Usage in battle.
    static void SkillUsage1(Player Attacker, ref Entities Defender)
    {
            switch (Attacker.Skill1Type)
            {
                case "Stun":
                    Defender.Stunned = true;
                    break;
                case "Heal":
                    Attacker.HP = Math.Min(Attacker.MaxHP, Attacker.HP + Attacker.Skill1EffectVal);
                    break;
                case "DamageBuff":
                    Attacker.Damage1 = Math.Min(0, Defender.Damage1 - Attacker.Skill1EffectVal);
                    break;
                case "Debuff":
                    Defender.Damage1 -= Attacker.Damage1;
                    break;
                default:
                    break;
            }
    }
}

class Map
{
    //Attributes given to objects (Constructor).
    private string[,] GameMap {get; set;} = new string[10, 10];

    static void CreateMap(ref string[,] GameMap)
    {
        int Copies = 0;
        Random rand = new();
        int[,] Boss = new int[2, 3]; //Rows == X and Y coordinates, Columns == number of Bosses.
        int[,] Event = new int[2, 6]; //Rows == X and Y coordinates, Columns == number of Events.
        int[,] Encounters = new int[2, 9]; //Rows == X and Y coordinates, Columns == number of Encounters.
        int[,] HealingWells = new int[2, 2]; //Rows == X and Y coordinates, Columns == number of Healing Wells.

        //Ensuring there are no copies of set coordinates.
        while(true)
        {
            //Encounter Coordinates.
            Encounters = new int[,]
            {
                {rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0))},
                {rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1))}
            };

            //Healing Well Coordinates.
            HealingWells = new int[,]
            {
                {rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0))},
                {rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1))}
            };
            
            //Boss Coordinates.
            Boss = new int[,]
            {
                {rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0))},
                {rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1))}
            };

            //Event Coordiantes.
            Event = new int[,]
            {
                {rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0))},
                {rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1))}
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
            Map[Boss[0, i], Boss[1, i]] = "[!]";
        }

        //Inputs a "?" at the Events coordinates.
        for (int i = 0; i < Event.GetLength(1); i++)
        {
            Map[Event[0, i], Event[1, i]] = "[?]";
        }

        //Inputs a "E" at the Encounters coordinates.
        for (int i = 0; i < Encounters.GetLength(1); i++)
        {
            Map[Encounters[0, i], Encounters[1, i]] = "[E]";
        }

        //Inputs a "H" at the Healing Well coordinates.
        for (int i = 0; i < HealingWells.GetLength(1); i++)
        {
            Map[HealingWells[0, i], HealingWells[1, i]] = "[H]";
        }

        //Imnplementing base values for the rest of the map.
        for (int x = 0; x < Map.GetLength(0); x++)
        {
            for (int y = 0; y < Map.GetLength(1); y++)
            {
                //If no Boss or Event is at cordinates, base values are added.
                if (Map[x,y] == null)
                {
                    Map[x,y] = "[.]";
                }
            }
        }
        //Places the starting player position at index [0,0].
        Map[0,0] = "[X]";

        //Places the final boss on the last square for now.
        Map[9,9] = "[!!!]";
    }

    //Updates the map with player movement and checks to see if the move is valid.
    static void MapUpdater(ref Player player, int Horizontal, int Vertical)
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
        for (int x = 0; x < Map.GetLength(0); x++)
        {
            for (int y = 0; y < Map.GetLength(1); y++)
            {
                if (x == player.PlayerPos[0] && y == player.PlayerPos[1])
                {
                    Map[x, y] = "[X]";
                }
                else if (Map[x, y] == "[X]")
                {
                    Map[x, y] = "[.]"; // Reset previous position to empty
                }
            }
        }
    }


    //Displays the map to the player.
    public void MapDisplay(string[,] Map)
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
    public void MapMovement(ref Player player, string[,] Map)
    {
        Console.WriteLine("Enter your move (W/A/S/D): ");
        string move = Console.ReadLine().ToUpper();

        switch (move)
        {
            case "W":
                MapUpdater(ref player, -1, 0);
                break;
            case "A":
                MapUpdater(ref player, 0, -1);
                break;
            case "S":
                MapUpdater(ref player, 1, 0);
                break;
            case "D":
                MapUpdater(ref player, 0, 1);
                break;
            default:
                Console.WriteLine("Invalid move. Please enter W, A, S, or D.");
                break;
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