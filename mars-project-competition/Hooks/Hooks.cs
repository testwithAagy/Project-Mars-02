using OpenQA.Selenium;
using AventStack.ExtentReports;
using qa_dotnet_cucumber.Helpers;
using qa_dotnet_cucumber.Utilities;
using Reqnroll.BoDi;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace qa_dotnet_cucumber.Hooks
{
    [Binding]
    public class Hooks
    {
        private readonly IObjectContainer _objectContainer;
        private IWebDriver? _driver;
        private ExtentTest? _test;

        private static readonly object _reportLock = new object();

        public Hooks(IObjectContainer objectContainer)
        {
            _objectContainer = objectContainer;
        }

        #region BeforeScenario
        [BeforeScenario]
        public void BeforeScenario(ScenarioContext scenarioContext)
        {
            // Initialize Browser
            _driver = BrowserManager.InitializeDriver();
            _objectContainer.RegisterInstanceAs(_driver);

            // Initialize ExtentReports
            var extent = ExtentReportManager.GetExtent();
            _test = ExtentReportManager.CreateTest(scenarioContext.ScenarioInfo.Title);

            // Login
            LoginHelper.LoginAsTestUser(_driver!);

            // Navigate to Education or Certification tab and clean up 
            if (scenarioContext.ScenarioInfo.Tags.Contains("Education"))
            {
                EducationHelper.NavigateToEducationTab(_driver!);
                try
                {
                    EducationHelper.DeleteAllEducationRecords(_driver!);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"No existing education records to delete: {ex.Message}");
                }
            }
            else if (scenarioContext.ScenarioInfo.Tags.Contains("Certification"))
            {
                CertificationHelper.NavigateToCertificationTab(_driver!);
                try
                {
                    CertificationHelper.DeleteAllCertificationRecords(_driver!);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"No existing certification records to delete: {ex.Message}");
                }
            }
        }
        #endregion

        #region AfterStep
        [AfterStep]
        public void AfterStep(ScenarioContext scenarioContext)
        {
            var stepType = scenarioContext.StepContext.StepInfo.StepDefinitionType.ToString();
            var stepText = scenarioContext.StepContext.StepInfo.Text;

            lock (_reportLock)
            {
                if (scenarioContext.TestError == null)
                {
                    _test!.Log(Status.Pass, $"{stepType} {stepText}");
                }
                else
                {
                    // Screenshot on failure
                    var screenshot = ((ITakesScreenshot)_driver!).GetScreenshot();
                    string screenshotPath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        $"Screenshot_{DateTime.Now.Ticks}_{Thread.CurrentThread.ManagedThreadId}.png");
                    screenshot.SaveAsFile(screenshotPath);

                    _test!.Log(Status.Fail, $"{stepType} {stepText}",
                        MediaEntityBuilder.CreateScreenCaptureFromPath(screenshotPath).Build());
                }
            }
            ExtentReportManager.FlushReport();
        }
        #endregion

        #region AfterScenario
        [AfterScenario]
        public void AfterScenario(ScenarioContext scenarioContext)
        {
            // Delete Education records added by scenario
            if (scenarioContext.ContainsKey("AddedEducations"))
            {
                var addedEducations = (List<string>)scenarioContext["AddedEducations"];
                EducationHelper.DeleteEducationRecordsByScenario(_driver!, addedEducations);
                foreach (var edu in addedEducations)
                    _test!.Log(Status.Info, $"Deleted Education '{edu}' added by this scenario");
            }

            // Delete Certification records added by scenario
            if (scenarioContext.ContainsKey("AddedCertifications"))
            {
                var addedCerts = (List<string>)scenarioContext["AddedCertifications"];
                CertificationHelper.DeleteCertificationRecordsByScenario(_driver!, addedCerts);
                foreach (var cert in addedCerts)
                    _test!.Log(Status.Info, $"Deleted Certification '{cert}' added by this scenario");
            }

            // Close browser
            BrowserManager.QuitDriver();
        }
        #endregion
    }
}
