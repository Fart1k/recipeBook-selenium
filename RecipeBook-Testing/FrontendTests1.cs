using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;

namespace RecipeBook_Testing
{
    [TestCaseOrderer("RecipeBook_Testing.PriorityOrder", "RecipeBook-Testing")]
    public class FrontendTests1
    {
        public string[] DataOfRecipe1 { get; set; } = {
            "SeleniumRecipe", 
            "SeleniumDescription", 
            "111111", 
            ""
        };

        internal void Login(IWebDriver driver)
        {
            driver.Url = "http://localhost:5173/login";
            Thread.Sleep(1500);

            driver.FindElement(By.Id("login-email")).SendKeys("test@example.com");

            driver.FindElement(By.Id("login-password")).SendKeys("TestPassword123");

            driver.FindElement(By.Id("loginButton")).Click();
            Thread.Sleep(1500);

            driver.Url = "http://localhost:5173/recipes";
            Thread.Sleep(1500);
        }

        [Fact] //Siin on test
        [Order(1)] //Järjekorranumber
        public void Should_NavigateToCreate_AddRecipe_WithCorrectData()
        {
            IWebDriver driver = new ChromeDriver();
            Login(driver);

            driver.FindElement(By.Id("addNewRecipeBtn")).Click();

            //Tegevus
            InputRecipeData(driver, DataOfRecipe1);

            IWebElement saveButton = driver.FindElement(By.Id("saveRecipe"));
            saveButton.Click();

            Thread.Sleep(2000);

            IWebElement thisRecipeButton = driver.FindElement(By.XPath($"//button[text()='{DataOfRecipe1[0]}']"));
            thisRecipeButton.Click();

            Thread.Sleep(2000);

            string recipeNameDetail = driver.FindElement(By.Id("recipe-title")).Text;
            string recipeIngredientsDetail = driver.FindElement(By.Id("recipe-ingredients")).Text;
            string recipeInstructionsDetail = driver.FindElement(By.Id("recipe-instructions")).Text;

            driver.Quit();

            Assert.Equal(DataOfRecipe1[0], recipeNameDetail);
            Assert.Equal(DataOfRecipe1[1], recipeIngredientsDetail);
            Assert.Equal(DataOfRecipe1[2], recipeInstructionsDetail);
        }

        [Fact]
        [Order(2)]
        public void Should_UpdatePreviouslyCreatedRecipe_WithCorrectData()
        {
            IWebDriver driver = new ChromeDriver();
            Login(driver);
            IWebElement thisRecipeButton = driver.FindElement(By.XPath($"//button[text()='{DataOfRecipe1[0]}']"));
            thisRecipeButton.Click();
            Thread.Sleep(2000);
            IWebElement editButton = driver.FindElement(By.Id("editButton"));
            editButton.Click();
            string[] updatedDataOfRecipe1 = {
                DataOfRecipe1[0] + "_Updated",
                DataOfRecipe1[1] + "_Updated",
                DataOfRecipe1[2] + "_Updated",
                DataOfRecipe1[3]
            };
            InputRecipeData(driver, updatedDataOfRecipe1);
            IWebElement saveButton = driver.FindElement(By.Id("saveRecipe"));
            saveButton.Click();
            Thread.Sleep(2000);
            IWebElement myRecipesButton = driver.FindElement(By.Id("myRecipesBtn"));
            myRecipesButton.Click();
            Thread.Sleep(2000);
            IWebElement updatedRecipeButton = driver.FindElement(By.XPath($"//button[text()='{updatedDataOfRecipe1[0]}']"));
            updatedRecipeButton.Click();
            Thread.Sleep(2000);
            string recipeNameDetail = driver.FindElement(By.Id("recipe-title")).Text;
            string recipeIngredientsDetail = driver.FindElement(By.Id("recipe-ingredients")).Text;
            string recipeInstructionsDetail = driver.FindElement(By.Id("recipe-instructions")).Text;
            driver.Quit();
            Assert.Equal(updatedDataOfRecipe1[0], recipeNameDetail);
            Assert.Equal(updatedDataOfRecipe1[1], recipeIngredientsDetail);
            Assert.Equal(updatedDataOfRecipe1[2], recipeInstructionsDetail);
        }

        [Fact]
        [Order(3)]
        public void Should_DeletePreviouslyCreatedRecipe()
        {
            IWebDriver driver = new ChromeDriver();
            Login(driver);
            IWebElement myRecipesButton = driver.FindElement(By.Id("myRecipesBtn"));
            myRecipesButton.Click();
            Thread.Sleep(2000);
            IWebElement thisRecipeButton = driver.FindElement(By.XPath($"//button[text()='{DataOfRecipe1[0]}_Updated']"));
            thisRecipeButton.Click();
            Thread.Sleep(2000);
            IWebElement deleteButton = driver.FindElement(By.Id("deleteButton"));
            deleteButton.Click();
            Thread.Sleep(2000);
            driver.SwitchTo().Alert().Accept();
            Thread.Sleep(2000);
            int count = driver.FindElements(By.XPath($"//button[text()='{DataOfRecipe1[0]}_Updated']")).Count;
            Assert.Equal(0, count);
            driver.Quit();
        }

        internal void InputRecipeData(IWebDriver driver, string[] dataOfGame1)
        {
            IWebElement inputTitle = driver.FindElement(By.Id("recipe-title"));
            inputTitle.Clear();
            inputTitle.SendKeys(dataOfGame1[0]);

            IWebElement ingredients = driver.FindElement(By.Id("recipe-ingredients"));
            ingredients.Clear();
            ingredients.SendKeys(dataOfGame1[1]);

            IWebElement instructions = driver.FindElement(By.Id("recipe-instructions"));
            instructions.Clear();
            instructions.SendKeys(dataOfGame1[2]);

            IWebElement imageUrl = driver.FindElement(By.Id("recipe-image"));
            imageUrl.Clear();
            imageUrl.SendKeys(dataOfGame1[3]);

            IWebElement visibility = driver.FindElement(By.CssSelector("label[for='recipe-visibility']"));
            visibility.Click();
        }
    }
}