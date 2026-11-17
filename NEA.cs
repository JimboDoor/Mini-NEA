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


//Creates the map used in the rest of the game.
static void CreateMap(ref string[,] Map)
{
    int Copies = 0;
    Random rand = new();
    int[,] Boss = new int[2, 3];
    int[,] Event = new int[2, 6];

    //Ensuring there are no copies of set coordinates.
    while(true)
    {
        Boss = new int[,]
        {
            {rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0)), rand.Next(Map.GetLength(0))},
            {rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1)), rand.Next(Map.GetLength(1))}
        };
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
                if (Boss[0, boss] == Event[0, evt] &&
                    Boss[1, boss] == Event[1, evt])
                {
                    Copies++; //Copy is found.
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

    //Places the starting player position at index [0,0].
    Map[0,0] = "X";

    //Places the final boss on the last square for now.
    Map[9,9] = "!!!";

    //Inputs a "!" at the Boss coordiantes.
    for (int i = 0; i < Boss.GetLength(1); i++)
    {
        Map[Boss[0, i], Boss[1, i]] = "!";
    }
    //Inputs a "?" at the Events coordinates.
    for (int i = 0; i < Event.GetLength(1); i++)
    {
        Map[Event[0, i], Event[1, i]] = "?";
    }

    for (int x = 0; x < Map.GetLength(0); x++)
    {
        for (int y = 0; y < Map.GetLength(1); y++)
        {
            //If no Boss or Event is at cordinates, base values are added.
            if (Map[x,y] == null)
            {
                Map[x,y] = $"{x}{y}";
            }
        }
    }
}




//Map Update.

static void MapUpdater(int[] PlayerPos, int Horizontal, int Vertical)
    {
        //Insert code.
    }



//Map display

static void MapDisplay(string[,] Map)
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
        Console.WriteLine("? = Event");
        Console.WriteLine("! = Boss");
        Console.WriteLine("!!! = Final Boss"); //To be decided...
    }



//Classs blueprint for the entities in the game.
class Entities (string pName, int pHP, string pAttack1, int pDamage1, string pAttack2, int pDamage2, int pDefence, int pCritChance)
{
    //Attributes given to objects (Constructor).
    private string Name {get; set;} = pName;
    private int HP {get; set;} = pHP;
    private string Attack1 {get; set;} = pAttack1;
    private int Damage1 {get; set;} = pDamage1;
    private string Attack2 {get; set;} = pAttack2;
    private int Damage2 {get; set;} = pDamage2;
    private int Defence {get; set;} = pDefence;
    private int CritChance {get; set;} = pCritChance;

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
        if (CritRoll >= Attacker.CritChance)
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