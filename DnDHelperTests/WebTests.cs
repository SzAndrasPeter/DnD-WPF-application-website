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
        var button = _driver.FindElements(By.Id("Load")).FirstOrDefault();
        Assert.That(button, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(button.Displayed, Is.True);
            Assert.That(button.Enabled, Is.True);
            Assert.That(button.Text, Is.EqualTo("Load Characters"));
        });
    }
    
    [Test]
    public void H1Exists()
    {
        _driver.Navigate().GoToUrl(Url);
        var h1 = _driver.FindElements(By.CssSelector("h1#title")).FirstOrDefault();
        Assert.That(h1, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(h1.Displayed, Is.True);
            Assert.That(h1.Enabled, Is.True);
            Assert.That(h1.Text, Is.EqualTo("Character Catalog"));
        });
    }
    
    [Test]
    public void ClickButtonTest()
    {
        _driver.Navigate().GoToUrl(Url);
        var button = _driver.FindElement(By.Id("Load"));
        Assert.That(button, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(button.Displayed, Is.True);
            Assert.That(button.Enabled, Is.True);
        });

        var actions = new Actions(_driver);
        actions.MoveToElement(button).Click().Perform();
        
        Thread.Sleep(250);
        
        var output = _driver.FindElements(By.CssSelector("div.card")).FirstOrDefault();
        Assert.That(output, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(output.Displayed, Is.True);
            Assert.That(output.Enabled, Is.True);
        });

    }
}