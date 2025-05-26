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
        Assert.That(test.Level(),Is.EqualTo(expectedLvl));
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
        Assert.That(test.ProfBonus(),Is.EqualTo(expectedProfBonus));
    }
}