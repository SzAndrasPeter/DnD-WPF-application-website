using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Interactions;

[FixtureLifeCycle(LifeCycle.SingleInstance)]
[TestFixture]
public class WebTests
{
#pragma warning disable NUnit1032
    private WebDriver _driver;
#pragma warning restore NUnit1032

    private const string Url = "http://localhost:5500/";
    
    [OneTimeSetUp]
    public void Setup()
    {
        _driver = new FirefoxDriver();
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        _driver.Quit();
    }

    [Test]
    public void TitleTest()
    {
        _driver.Navigate().GoToUrl(Url);
        var title = _driver.Title;
        Assert.That(title, Is.EqualTo("CharacterCatalog"));
    }

    [Test]
    public void ButtonExists()
    {
        _driver.Navigate().GoToUrl(Url);
        var button = _driver.FindElements(By.Id("submit")).FirstOrDefault();
        Assert.That(button, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(button.Displayed, Is.True);
            Assert.That(button.Enabled, Is.True);
            Assert.That(button.Text, Is.EqualTo("Mehet!"));
        });
    }
}