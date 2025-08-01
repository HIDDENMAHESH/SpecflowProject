using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using TechTalk.SpecFlow.Assist;
using WebDriverManager.DriverConfigs.Impl;

namespace SpecFlowProject1.StepDefinitions
{
    [Binding]
    public sealed class Feature1StepDefinitions
    {
        private IWebDriver driver;

        public Feature1StepDefinitions(IWebDriver driver)
        {
            this.driver = driver;
        }

        [Given(@"Open the browser")]
        public void GivenOpenTheBrowser()
        {

        }

        [When(@"Go to Practice Home Page")]
        public void WhenGoToPracticeHomePage()
        {
           // driver.Url = "https://practice.expandtesting.com/";
        }

        /*
          [Then(@"Scroll to Dynamic pagination table option")]
          public void ThenScrollToDynamicPaginationTableOption()
          {
              Actions actions = new Actions(driver);
              actions.SendKeys(Keys.Escape).Perform();
              IWebElement element = driver.FindElement(By.CssSelector(".btn.btn-outline-primary.me-1"));
              ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
              element.Click();
          }
        */

        // data driven testing 
        [Then(@"Searched hero '([^']*)'")]
        public void ThenSearchFor(string SearchKey)
        {
            driver.Url = "https://youtube.com/";
            Thread.Sleep(5000);
            driver.FindElement(By.Name("search_query")).SendKeys(SearchKey);
            //throw new PendingStepException();
        }

        //data driven testing on multiple keys
        [Then(@"Search for (.*)")]
        public void ThenSearchForLordGanesha(string SearchKey)
        {
            driver.Url = "https://youtube.com/";
            Console.WriteLine("searchkey is: " + SearchKey);
            Thread.Sleep(5000);
            driver.FindElement(By.Name("search_query")).SendKeys(SearchKey);

        }

        //when multiple data from feature file to run in loop
        [Then(@"Searching good tollywood couples")]
        public void ThenSearchForBestTollywoodCouples(Table table)
        {
            driver.Url = "https://youtube.com/";
            Thread.Sleep(5000);
            var DataList= table.CreateSet<DataDrivenTesting>();

            foreach(DataDrivenTesting Data in DataList)
            {
                driver.FindElement(By.Name("search_query")).SendKeys(Data.SearchedKey);
                Thread.Sleep(5000);
            }
            
        }

        [Then(@"Click on Dynamic pagination Table")]
        public void ThenClickOnDynamicPaginationTable()
        {
            Thread.Sleep(5000);
            driver.Quit();
        }

    }


    public class DataDrivenTesting
    {
        public string SearchedKey { get; set; }
        public string SearchedKey2 { get; set; }
    }
}

