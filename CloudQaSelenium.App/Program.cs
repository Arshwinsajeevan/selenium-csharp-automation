using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Threading;

class Program
{
    static void Main()
    {
        using var driver = new ChromeDriver(new ChromeOptions());
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(8);

        try
        {
            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");

            // Helper: try each locator until one works
            IWebElement Find(params By[] locs)
            {
                foreach (var by in locs)
                    try { return driver.FindElement(by); } catch { }
                throw new Exception("No matching locator");
            }

            // 1) First Name
            var first = Find(
                By.Id("fname"),
                By.XPath("//label[.='First Name']/following::input[1]"),
                By.XPath("//input[contains(@placeholder,'Name')]")
            );
            first.Clear();
            first.SendKeys("John Peter");

            // 2) Gender (Male)
            try { driver.FindElement(By.Id("male")).Click(); }
            catch
            {
                Find(
                    By.XPath("//input[@name='gender' and @value='Male']"),
                    By.XPath("//label[contains(.,'Male')]")
                ).Click();
            }

            // 3) Mobile
            var mobile = Find(
                By.Id("mobile"),
                By.XPath("//label[contains(.,'Mobile')]/following::input[1]"),
                By.XPath("//input[contains(@placeholder,'Mobile')]")
            );
            mobile.Clear();
            mobile.SendKeys("9876543210");

            Thread.Sleep(2000);
            Console.WriteLine("Done.");
        }
        catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
        finally { driver.Quit(); }
    }
}
