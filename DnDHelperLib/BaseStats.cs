namespace DnDHelperLib;

public class BaseStats
{
    public BaseStats(string name, int experience, string race, string _class, int alignment1, int alignment2, int strength, int dexterity, int constitution, int intelligence, int wisdom, int charisma, int maxHp)
    {
        Name = name;
        Experience = experience;
        Race = race;
        Class = _class;
        Alignment1 = alignment1;
        Alignment2 = alignment2;
        Strength = strength;
        Dexterity = dexterity;
        Constitution = constitution;
        Intelligence = intelligence;
        Wisdom = wisdom;
        Charisma = charisma;
        MaxHP = maxHp;
        CurrentHP = maxHp;

    }

    public string Name { get; set; }
    public int Experience { get; set; }
    
    public string Race  { get; set; }
    public string Class { get; set; }
    
    public int Alignment1 { get; set; }
    public int Alignment2 { get; set; }
    
    public int Strength { get; set; }
    public int Dexterity { get; set; }
    public int Constitution { get; set; }
    public int Intelligence { get; set; }
    public int Wisdom { get; set; }
    public int Charisma { get; set; }
    
    public int MaxHP { get; set; }
    public int CurrentHP { get; set; }
    
    
}