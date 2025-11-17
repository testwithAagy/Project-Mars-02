using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace qa_dotnet_cucumber.Utilities
{
    public static class BrowserManager
    {
        private static IWebDriver _driver;

        public static IWebDriver InitializeDriver(bool headless = false)
        {
            if (_driver != null)
                return _driver;

            new DriverManager().SetUpDriver(new ChromeConfig());

            var options = new ChromeOptions();
            if (headless)
                options.AddArgument("--headless");

            _driver = new ChromeDriver(options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            _driver.Manage().Window.Maximize();

            return _driver;
        }

        public static IWebDriver GetDriver()
        {
            return _driver;
        }

        public static void QuitDriver()
        {
            _driver?.Quit();
            _driver = null;
        }
    }
}
