using DnDHelperLib;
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
        BaseStats test = new BaseStats("asd",exp,"asd","asd",0,0,10,10,10,10,10,10);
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
        BaseStats test = new BaseStats("asd",exp,"asd","asd",0,0,10,10,10,10,10,10);
        Assert.That(test.ProfBonus,Is.EqualTo(expectedProfBonus));
    }
    
    [TestCase(1,-5)]
    [TestCase(2,-1)]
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
    public void TestModif(int Dex, int expectedModif)
    {
        BaseStats test = new BaseStats("asd",0,"asd","asd",0,0,10,Dex,10,10,10,10);
        Assert.That(test.getModif(test.Dexterity));
    }
}