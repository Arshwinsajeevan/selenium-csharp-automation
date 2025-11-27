CloudQA Selenium Automation

This project automates three fields on the CloudQA Automation Practice Form using C# + Selenium:

First Name

Gender (Male)

Mobile Number

The script uses multiple locator strategies (ID + label-based + placeholder-based) to stay stable even if HTML attributes or field positions change.

Run Instructions
dotnet add package Selenium.WebDriver
dotnet add package Selenium.WebDriver.ChromeDriver
dotnet run

File

Program.cs — main Selenium script.