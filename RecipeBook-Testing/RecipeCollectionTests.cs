using OpenQA.Selenium;
using OpenQA.Selenium.Firefox;

namespace RecipeBook_Testing
{
    [TestCaseOrderer("RecipeBook_Testing.PriorityOrder", "RecipeBook-Testing")]
    public class RecipeColloectionTests
    {
        private static string collectionName = "Selenium Collection";
        private static string updatedName = "Updated Selenium Collection";

        // Abimeetod rakendusse sisselogimiseks
        internal void Login(IWebDriver driver)
        {
            driver.Url = "http://localhost:5173/login";
            Thread.Sleep(1500);

            driver.FindElement(By.Id("login-email")).SendKeys("test@example.com");

            driver.FindElement(By.Id("login-password")).SendKeys("TestPassword123");

            driver.FindElement(By.Id("loginButton")).Click();
            Thread.Sleep(1500);

            driver.Url = "http://localhost:5173/collections";
            Thread.Sleep(1500);
        }

        // Test, mis kontrollib, kas kasutaja saab luua uue kollektsiooni ja kas see kuvatakse nimekirjas
        [Fact]
        [Order(1)]
        internal void CreateCollection()
        {
            IWebDriver driver = new FirefoxDriver();

            Login(driver);

            driver.FindElement(By.Id("newCollectionButton")).Click();

            driver.FindElement(By.Id("collection-name")).SendKeys(collectionName);
            driver.FindElement(By.Id("collection-description")).SendKeys("Selenium description");

            driver.FindElement(By.Id("saveCollectionButton")).Click();
            Thread.Sleep(1500);

            IWebElement collection = driver.FindElement(By.Id(collectionName));

            Assert.True(collection.Displayed);

            driver.Quit();
        }

        // Test, mis kontrollib, kas kasutaja saab vaadata loodud kollektsiooni detaile
        [Fact]
        [Order(2)]
        internal void ReadCollection()
        {
            IWebDriver driver = new FirefoxDriver();

            Login(driver);

            driver.FindElement(By.Id(collectionName)).Click();

            Thread.Sleep(1000);

            string name = driver.FindElement(By.Id("collectionDetailsName")).Text;
            string description = driver.FindElement(By.Id("collectionDetailsDescription")).Text;

            Assert.Equal(collectionName, name);
            Assert.Contains("Selenium description", description);

            driver.Quit();
        }

        // Test, mis kontrollib, kas kasutaja saab muuta loodud kollektsiooni andmeid
        [Fact]
        [Order(3)]
        internal void UpdateCollection()
        {
            IWebDriver driver = new FirefoxDriver();

            Login(driver);

            driver.FindElement(By.Id(collectionName)).Click();

            Thread.Sleep(1000);

            driver.FindElement(By.Id("editCollectionButton")).Click();

            IWebElement nameInput = driver.FindElement(By.Id("collection-name"));
            nameInput.Clear();
            nameInput.SendKeys(updatedName);

            IWebElement descriptionInput = driver.FindElement(By.Id("collection-description"));
            descriptionInput.Clear();
            descriptionInput.SendKeys("Updated description");

            driver.FindElement(By.Id("saveCollectionButton")).Click();
            Thread.Sleep(1500);

            string name = driver.FindElement(By.Id("collectionDetailsName")).Text;
            string description = driver.FindElement(By.Id("collectionDetailsDescription")).Text;

            Assert.Equal(updatedName, name);
            Assert.Contains("Updated description", description);

            driver.Quit();
        }

        // Test, mis kontrollib, kas kasutaja saab kustutada loodud kollektsiooni
        [Fact]
        [Order(4)]
        internal void DeleteCollection()
        {
            IWebDriver driver = new FirefoxDriver();

            Login(driver);

            driver.FindElement(By.Id(updatedName)).Click();

            Thread.Sleep(1000);

            driver.FindElement(By.Id("deleteCollectionButton")).Click();

            driver.SwitchTo().Alert().Accept();
            Thread.Sleep(1500);

            int count = driver.FindElements(By.Id(updatedName)).Count;

            Assert.Equal(0, count);

            driver.Quit();
        }
    }
}
