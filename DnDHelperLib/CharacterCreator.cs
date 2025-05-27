namespace DnDHelperLib;

public class CharacterCreator
{
    public string Name { get; set; }
    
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

    public CharacterCreator()
    {
        Name = "No name";
        Race = "Human";
        Class = "Warrior";
        Alignment1 = 1;
        Alignment2 = 1;
        Strength = 10;
        Dexterity = 10;
        Constitution = 10;
        Intelligence = 10;
        Wisdom = 10;
        Charisma = 10;
    }
    
    public void SetName(string name)
    {
        Name = name;
    }

    public void SetRace(string race)
    {
        Race = race;
    }

    public void SetClass(string _class)
    {
        Class = _class;
    }

    public void SetAlignment(int align1, int align2)
    {
        Alignment1 = align1;
        Alignment2 = align2;
    }

    public void SetStat(int statID, int statValue)
    {
        switch (statID)
        {
            case 0:
                Strength = statValue;
                break;
            case 1:
                Dexterity = statValue;
                break;
            case 2:
                Constitution = statValue;
                break;
            case 3:
                Intelligence = statValue;
                break;
            case 4:
                Wisdom = statValue;
                break;
            case 5:
                Charisma = statValue;
                break;
        }
    }

    public Character Finalize()
        =>new Character(Name,0,Race,Class,Alignment1,Alignment2,Strength,Dexterity,Constitution,Intelligence,Wisdom,Charisma,-1);
}