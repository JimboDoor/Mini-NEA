//Main program.
using System.Diagnostics;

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
    int[,] Boss = new int[2, 3]; //Rows == X and Y coordinates, Columns == number of Bosses.
    int[,] Event = new int[2, 6]; //Rows == X and Y coordinates, Columns == number of Events.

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
    //Places the starting player position at index [0,0].
    Map[0,0] = "X";

    //Places the final boss on the last square for now.
    Map[9,9] = "!!!";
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
class Entities (string pName, int pHP, string pAttack1, int pAttack1Cooldown, int pDamage1, string pAttack2, int pAttack2Cooldown, int pDamage2,bool pDefending int pDefence = false, int pCritChance, int pMissChance,double pAttackPercent = 1.00
                 , int pAttackPercentTimer = 0, bool pSpeedy = false, int pSpeedyTimer = 0, bool pStunned = false, int pStunnedTimer = 0, bool pDazed = false, int pDazedTimer = 0)
{
    //Attributes given to objects (Constructor).
    private string Name {get; set;} = pName;
    private int HP {get; set;} = pHP;
    private string Attack1 {get; set;} = pAttack1;
    private int Attack1Cooldown {get; set;} = pAttack1Cooldown;
    private int Damage1 {get; set;} = pDamage1;
    private string Attack2 {get; set;} = pAttack2;
    private int Attack2Cooldown {get; set;} = pAttack2Cooldown;

    private int Damage2 {get; set;} = pDamage2;
    private int Defending{get; set;} = pDefending;
    private int Defence {get; set;} = pDefence;
    private int CritChance {get; set;} = pCritChance;
    private int MissChance {get; set;} = pMissChance;
    private double AttackPercent {set;} = pAttackPercent;
    private int AttackPercentTimer {set;} = pAttackPercentTimer;
    private bool Speedy {set;} = pSpeedy;
    private int SpeedyTimer {set;} = pSpeedyTimer;
    private bool Stunned {set;} = pStunned;
    private int StunnedTimer {set;} = pStunnedTimer;
    private bool Dazed {set;} = pDazed;
    private int DazedTimer {set;} = pDazedTimer;

    //Attacks 1 and 2.
    //Includes crits.
    //May want specific effects to go along with some attacks.
    static void Attacking1(Entities Attacker, ref Entities Defender)
    {
        Random RND = new();

        //Creates a more random damage output.
        Attacker.Damage1 = RND.Next(Math.Max(0, Attacker.Damage1 - 20), Attacker.Damage1 + 20);

        //Adding/Removing damage in case of a buff or debuff.
        if (Attacker.AttackPercentTimer > 0)
        {
            Attacker.Damage1 = int.Parse(Math.Round(Attacker.Damage1 * Attacker.AttackPercent).ToString());
        }

        if (Attacker.DazedTimer> 0)
        {
            Attacker.MissChance += 30;
        }

        //Checks to see if Attacker has missed.
        int HitMissed = RND.Next(0, 101);

        if (HitMissed <= Attacker.MissChance) //Missed.
        {
            Console.WriteLine($"{Attacker.Name} missed.")
        }
        else //Hit
        {
            //Determines if attack is a crit.
            int CritRoll = RND.Next (0,101);
            if (CritRoll <= Attacker.CritChance)
            {
                Attacker.Damage1 = int.Parse(Math.Round(Attacker.Damage1 * 1.5).ToString());
            }
            Attacker.Damage1 -= Defender.Defence;
            
            Defender.HP -= Attacker.Damage1;
        }
    }

    //Present movement choice





    //Random room events






    //Collection of items (Needs own class!!!!)





    //Battle choices (Bot required) + turns + Boss Detection + Continuations.
}

class Classes(string pName, int pHP, string pAttack1, int pDamage1,
    string pAttack2, int pDamage2, string pSkill1, string pSkill1Type,
    int pSkill1EffectVal, int pSkill1UpTime, int pSkil1Cost, string pSkill2, string pSkill2Type,
    int pSkill2EffectVal, int pSkill2UpTime, int pSkil2Cost, int pDefence, int pCritChance) : Entities(pName, pHP, pAttack1, pAttack1Cooldown, pDamage1, pAttack2, pAttack2Cooldown, pDamage2, pDefending = false, pDefence, pCritChance, pMissChance, pAttackPercent = 1.00, pAttackPercentTimer = 0,pSpeedy = false, SpeedyTimer = 0, pStunned = false, pStunnedTimer = 0, pDazed = false, pDazedTimer = 0)
{
    //Attributes given to objects (Constructor).
    private string SkillName1 { get; set; } = pSkill1;
    private string Skill1Type { get; set; } = pSkill1Type;
    private int Skill1EffectVal { get; set; } = pSkill1EffectVal;
    private int Skill1UpTime { get; set; } = pSkill1UpTime;
    private int Skil1Cost { get; set; } = pSkil1Cost;
    private string SkillName2 { get; set; } = pSkill2;
    private string Skill2Type { get; set; } = pSkill2Type;
    private int Skill2EffectVal { get; set; } = pSkill2EffectVal;
    private int Skill2UpTime { get; set; } = pSkill2UpTime;
    private int pSkil2Cost { get; set; } = pSkil2Cost;

    //Class Methods.

    //Skill Usage in battle.
    static void SkillUsage1(ref Classes Player)
    {
        switch(Player.Skill1Type)
        {
            case "DamageBuff": DamageBuff(Player); break;
            case "SpeedBuff": SkillType = "SpeedBuff"; break;
            case "Stun": SkillType = "Stun"; break;
            case "Daze": SkillType = "Daze"; break;
            default: Console.WriteLine("Error is using skill."); break;
        }


    }

    //Increases the Damage of an Entity.
     static void DamageUp(ref Entities Attacker)
    {
        Attacker.AttackPercentTimer = Attacker.Skill1UpTime;
        Attacker.AttackPercent += Attacker.Skill1EffectVal;
    }
    //Increases the DodgeChance of the Attacker (Needs adding to the class to function)
    static void SpeedBuff(ref Entities Attacker)
    {
        Attacker.SpeedyTimer = Attacker.Skill1UpTime;
        Attacker. += Attacker.Skill1EffectVal;
    }


    //Decreases each timer by one for the player and enemy.
    static void MinusTimers(ref Entities Attacker, ref Entities Defender)
    {
        //Damage Buffs
        if (Attacker.AttackPercentTimer > 0)
        {
            Attacker.AttackPercentTimer -= 1;
        }
        if (Defender.AttackPercentTimer > 0)
        {
            Defender.AttackPercentTimer -= 1;
        }
        //Stunned Effects.
        if (Attacker.StunnedTimer > 0)
        {
            Attacker.StunnedTimer -= 1;
        }
        if (Defender.StunnedTimer > 0)
        {
            Defender.StunnedTimer -= 1;
        }
        //Dazed Effects
        if (Attacker.DazedTimer > 0)
        {
            Attacker.DazedTimer -= 1;
        }
        if (Defender.DazedTimer > 0)
        {
            Defender.DazedTimer -= 1;
        }
        //Speedy Effects (Needs adding)
    }

    //Needs a method to resset boolean logic/

    //Needs a method to check boolean logic and resset values.
}