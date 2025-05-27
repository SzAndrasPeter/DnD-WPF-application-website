using DnDHelperLib;
using Newtonsoft.Json;

namespace DnDHelperTests;

public class Tests
{
    
    [TestCase(325,2)]
    [TestCase(18042,6)]
    [TestCase(6500,5)]
    [TestCase(6501,5)]
    [TestCase(6499,4)]
    [TestCase(200,1)]
    [TestCase(195999,16)]
    public void TestLevel(int exp, int expectedLvl)
    {
        Character test = new Character("asd",exp,"asd","asd",0,0,10,10,10,10,10,10,-1);
        Assert.That(test.Level,Is.EqualTo(expectedLvl));
    }
    
    
    [TestCase(325,2)]
    [TestCase(18042,3)]
    [TestCase(6500,3)]
    [TestCase(6501,3)]
    [TestCase(6499,2)]
    [TestCase(200,2)]
    [TestCase(195999,5)]
    public void TestProf(int exp, int expectedProfBonus)
    {
        Character test = new Character("asd",exp,"asd","asd",0,0,10,10,10,10,10,10,-1);
        Assert.That(test.ProfBonus,Is.EqualTo(expectedProfBonus));
    }
    
    [TestCase(1,-5)]
    [TestCase(2,-4)]
    [TestCase(3,-4)]
    [TestCase(4,-3)]
    [TestCase(5,-3)]
    [TestCase(6,-2)]
    [TestCase(7,-2)]
    [TestCase(8,-1)]
    [TestCase(9,-1)]
    [TestCase(10,0)]
    [TestCase(11,0)]
    [TestCase(12,1)]
    [TestCase(13,1)]
    [TestCase(14,2)]
    [TestCase(15,2)]
    [TestCase(16,3)]
    [TestCase(17,3)]
    [TestCase(18,4)]
    [TestCase(19,4)]
    [TestCase(20,5)]
    public void TestModif(int AS,int expectedModif)
    {
        Character test = new Character("asd",0,"asd","asd",0,0,AS,10,10,10,10,10,-1);
        Assert.That(test.getModif(test.Strength),Is.EqualTo(expectedModif));
    }
    
    [TestCase(12,0,11)]
    [TestCase(16,301,18)]
    [TestCase(9,999,19)]
    [TestCase(20,299,15)]
    public void TestMaxhp(int consti,int experience, int expectedMaxhp)
    {
        Character test = new Character("asd",experience,"asd","asd",0,0,10,10,consti,10,10,10,-1);
        Assert.That(test.MaxHP,Is.EqualTo(expectedMaxhp));
    }
    
    [TestCase(0,0,"Lawful Good")]
    [TestCase(0,1,"Lawful Neutral")]
    [TestCase(0,2,"Lawful Evil")]
    [TestCase(1,0,"Neutral Good")]
    [TestCase(1,1,"True Neutral")]
    [TestCase(1,2,"Neutral Evil")]
    [TestCase(2,0,"Chaotic Good")]
    [TestCase(2,1,"Chaotic Neutral")]
    public void TestgetAlignment(int align1, int align2, string expectedAlignment)
    {
        Character test = new Character("asd",0,"asd","asd",align1,align2,10,10,10,10,10,10,-1);
        Assert.That(test.getAlignment(),Is.EqualTo(expectedAlignment));
    }
    
    [Test]
    public void TestSave()
    {
        Character test = new Character("test",0,"asd","asd",0,0,10,11,12,13,14,15,-1);
        test.save();
        string savePath = "../../../../saves/index.json";
        string json = File.ReadAllText(savePath);
        List<string> lines = JsonConvert.DeserializeObject<List<string>>(json);
        Assert.IsNotNull(lines, "Saved JSON file is empty or malformed");
        string expectedLine = $"{test.Name};{test.Experience};{test.Race};{test.Class};{test.Alignment1};{test.Alignment2};{test.Strength};{test.Dexterity};{test.Constitution};{test.Intelligence};{test.Wisdom};{test.Charisma};{test.CurrentHP}";
        string actualLine = lines.FirstOrDefault(line => line.StartsWith(test.Name + ";"));
        Assert.IsNotNull(actualLine, "Test character not found in saved data");
        Assert.That(actualLine, Is.EqualTo(expectedLine));
    }

    [TestCase(2,8)]
    [TestCase(99,0)]
    public void TestTakeDmg(int dmg,int expectedCurrentHP)
    {
        Character test = new Character("test",0,"asd","asd",0,0,10,10,10,10,10,10,-1);
        test.TakeDmg(dmg);
        Assert.That(test.CurrentHP,Is.EqualTo(expectedCurrentHP));

    }
    
    [TestCase(5,2,7)]
    [TestCase(5,99,10)]
    public void TestHeal(int dmg,int heal,int expectedCurrentHP)
    {
        Character test = new Character("test",0,"asd","asd",0,0,10,10,10,10,10,10,-1);
        test.TakeDmg(dmg);
        test.Heal(heal);
        Assert.That(test.CurrentHP,Is.EqualTo(expectedCurrentHP));
    }

    [TestCase(0, 300, 300, 2)]
    [TestCase(231, 82, 313, 2)]
    [TestCase(3433, 623, 4056, 4)]
    [TestCase(300, 600, 900, 3)]
    public void TestExpGain(int baseexp, int gainexp, int expectedexp, int expectedLevel)
    {
        Character test = new Character("test",baseexp,"asd","asd",0,0,10,10,10,10,10,10,-1);
        test.addExp(gainexp);
        Assert.Multiple(() =>
        {
            Assert.That(test.Experience, Is.EqualTo(expectedexp));
            Assert.That(test.Level, Is.EqualTo(expectedLevel));
        });
    }
    
    
}