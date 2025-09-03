using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;


namespace TestProject1
{
    public class Tests
{
    private IWebDriver driver;  

    [SetUp]
    public void Setup()
    {
        driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        driver.Navigate().GoToUrl("https://www.google.com/");
    }

    [Test]
    public void Test1()
    {
        IWebElement searchBox = driver.FindElement(By.Name("q"));
        searchBox.SendKeys("Selenium");
        searchBox.Submit();
    }

    [TearDown]
        public void Cleanup()
        {
            if (driver != null)
            {
                driver.Quit();     
                driver.Dispose();  
            }
        }
    }
}