using System.Text.Json;

namespace DnDHelperLib;

public class Character
{
    public Character(string name, int experience, string race, string _class, int alignment1, int alignment2, int strength, int dexterity, int constitution, int intelligence, int wisdom, int charisma, int currHP)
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
        if (currHP==-1)
            CurrentHP = MaxHP;
        else
            CurrentHP = currHP;
        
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

    public int MaxHP => GetMaxHP();
    public int CurrentHP { get; set; }
    
    public int Level => GetLevelFromExperience(Experience);

    public int ProfBonus => GetProficiencyBonus(Level);

    private int GetMaxHP() => 10 + getModif(Constitution)*Level + ((Level - 1) * 5);
    private int GetLevelFromExperience(int xp) => xp switch
    {
        >= 355000 => 20,
        >= 305000 => 19,
        >= 265000 => 18,
        >= 225000 => 17,
        >= 195000 => 16,
        >= 165000 => 15,
        >= 140000 => 14,
        >= 120000 => 13,
        >= 100000 => 12,
        >= 85000  => 11,
        >= 64000  => 10,
        >= 48000  => 9,
        >= 34000  => 8,
        >= 23000  => 7,
        >= 14000  => 6,
        >= 6500   => 5,
        >= 2700   => 4,
        >= 900    => 3,
        >= 300    => 2,
        _         => 1
    };

    private int GetProficiencyBonus(int level) => level switch
    {
        >= 17 => 6,
        >= 13 => 5,
        >= 9  => 4,
        >= 5  => 3,
        _     => 2
    };

    public int getModif(int score) => score switch
    {
        <= 1 => -5,
        <= 3 => -4,
        <= 5 => -3,
        <= 7 => -2,
        <= 9 => -1,
        <= 11 => 0,
        <= 13 => 1,
        <= 15 => 2,
        <= 17 => 3,
        <= 19 => 4,
        >= 20 => 5,
    };

    public string getAlignment()
    {
        string[] align1Options = { "Lawful", "Neutral", "Chaotic" };
        string[] align2Options = { "Good", "Neutral", "Evil" };

        if (Alignment1 < 0 || Alignment1 > 2 || Alignment2 < 0 || Alignment2 > 2)
            return "Unknown Alignment";

        if (Alignment1 == 1 && Alignment2 == 1)
            return "True Neutral";

        return $"{align1Options[Alignment1]} {align2Options[Alignment2]}";
    }

    public void save()
    {
        string savePath = "../../../../saves/index.json";
        string json = File.ReadAllText(savePath);
        List<string> lines = JsonSerializer.Deserialize<List<string>>(json);
        if (lines == null)
            lines = new List<string>();
        
        string newLine = $"{Name};{Experience};{Race};{Class};{Alignment1};{Alignment2};{Strength};{Dexterity};{Constitution};{Intelligence};{Wisdom};{Charisma};{CurrentHP}";
        int index = lines.FindIndex(line => line.StartsWith(Name + ";"));
        
        if (index >= 0)
            lines[index] = newLine;
        else
            lines.Add(newLine);
        
        var options = new JsonSerializerOptions { WriteIndented = true };
        string updatedJson = JsonSerializer.Serialize(lines, options);
        File.WriteAllText(savePath, updatedJson);
    }

    public void TakeDmg(int dmg)
    {
        CurrentHP=Math.Clamp(CurrentHP-dmg,0,MaxHP);
    }

    public void Heal(int heal)
    {
        CurrentHP=Math.Clamp(CurrentHP+heal,0,MaxHP);
    }

    public void addExp(int exp)
    {
        Experience += exp;
    }

    public int SkillCheck(int statID)
    {
        int roll = Random.Shared.Next(1, 21);

        switch (statID)
        {
            case 0:
                return roll + getModif(Strength);
            case 1:
                return roll + getModif(Dexterity);
            case 2:
                return roll + getModif(Constitution);
            case 3:
                return roll + getModif(Intelligence);
            case 4:
                return roll + getModif(Wisdom);
            case 5:
                return roll + getModif(Charisma);
            default:
                return roll;
        }
    }
    
    public void delete()
    {
        string savePath = "../../../../saves/index.json";

        string json = File.ReadAllText(savePath);
        List<string> lines = JsonSerializer.Deserialize<List<string>>(json);

        if (lines == null)
            return;
        
        lines.RemoveAll(line => line.StartsWith(Name + ";"));

        var options = new JsonSerializerOptions { WriteIndented = true };
        string updatedJson = JsonSerializer.Serialize(lines, options);
        File.WriteAllText(savePath, updatedJson);
    }
}