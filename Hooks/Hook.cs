using AventStack.ExtentReports.Gherkin.Model;
using BoDi;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SpecFlowProject1.Utility;
//using TechTalk.SpecFlow;
using WebDriverManager.DriverConfigs.Impl;

namespace SpecFlowProject1.Hooks
{
    [Binding]
    public sealed class Hook : ExtentReport
    {
        private readonly IObjectContainer _container;


        public Hook(IObjectContainer container)
        {
            _container = container;
        }

        //after done utility------------------------------------------
        [BeforeTestRun]
        public static void BeforeTestRun()
        {
            Console.WriteLine("Running before test run.....");
            ExtentReportInit();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            Console.WriteLine("Running After test run.....");
            ExtentReportTearDown();
        }

        [BeforeFeature]
        public static void BeforeFeature(FeatureContext featurecontext)
        {
            Console.WriteLine("Running Before feature.....");
            _feature = _extentReports.CreateTest<Feature>(featurecontext.FeatureInfo.Title);

        }

        [AfterFeature]
        public static void AfterFeature()
        {
            Console.WriteLine("Running After feature......");
        }

        //---------------------------------------------------------
        [BeforeScenario]
        public void FirstBeforeScenario(ScenarioContext ScenarioContext)
        {
            TestContext.Progress.WriteLine("my new test is running");
            //new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            IWebDriver driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            _container.RegisterInstanceAs<IWebDriver>(driver);
            _scenario = _feature.CreateNode<Scenario>(ScenarioContext.ScenarioInfo.Title);
        }


        [AfterScenario]
        public void AfterScenario()
        {
            var driver = _container.Resolve<IWebDriver>();
            if (driver != null)
            {
                driver.Quit();
            }
        }

        [AfterStep]
        public void AfterStep(ScenarioContext scenarioContext)
        {
            string stepType = scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
            string stepName = scenarioContext.StepContext.StepInfo.Text;

            if (scenarioContext.TestError == null)
            {
                // Passed Step
                switch (stepType)
                {
                    case "Given":
                        _scenario.CreateNode<Given>(stepName);
                        break;
                    case "When":
                        _scenario.CreateNode<When>(stepName);
                        break;
                    case "Then":
                        _scenario.CreateNode<Then>(stepName);
                        break;
                }
            }
            else
            {
                // Failed Step
                switch (stepType)
                {
                    case "Given":
                        _scenario.CreateNode<Given>(stepName).Fail(scenarioContext.TestError.Message);
                        break;
                    case "When":
                        _scenario.CreateNode<When>(stepName).Fail(scenarioContext.TestError.Message);
                        break;
                    case "Then":
                        _scenario.CreateNode<Then>(stepName).Fail(scenarioContext.TestError.Message);
                        break;
                }
            }
        }


    }
}
