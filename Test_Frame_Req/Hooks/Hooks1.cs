using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using Reqnroll;

namespace Test_Frame_Req.Hooks
{
    [Binding]
    public sealed class Hooks1
    {
        // For additional details on Reqnroll hooks see https://go.reqnroll.net/doc-hooks

        [BeforeScenario("@tag1")]
        public void BeforeScenarioWithTag()
        {
            var appiumOptions = new AppiumOptions();

            appiumOptions.AddAdditionalAppiumOption("platformName", "Android");
            appiumOptions.PlatformVersion = "14";
            appiumOptions.AutomationName = "UiAutomator2";
            appiumOptions.AddAdditionalAppiumOption("appium:udid", "00116647H012857");
            appiumOptions.App = @"C:\Users\manik\OneDrive\Desktop\APK\app-release-v143.apk";
            appiumOptions.AddAdditionalAppiumOption("appium:noReset", true);//Not to expire session
            var driver = new AndroidDriver(new Uri("http://127.0.0.1:4723"), appiumOptions);
            Console.WriteLine("App Launched Successfully");
    
            Console.WriteLine("Press ENTER to close the session...");
            Console.ReadLine();

            driver.Quit();
        }

        [BeforeScenario(Order = 1)]
        public void FirstBeforeScenario()
        {
            // Example of ordering the execution of hooks
            // See https://go.reqnroll.net/doc-hooks#hook-execution-order

            //TODO: implement logic that has to run before executing each scenario
        }

        [AfterScenario]
        public void AfterScenario()
        {
            //TODO: implement logic that has to run after executing each scenario
        }
    }
}