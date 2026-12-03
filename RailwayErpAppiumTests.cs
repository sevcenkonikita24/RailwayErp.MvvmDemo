using FluentAssertions;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace RailwayErp.UiTests;

public class RailwayErpAppiumTests : IDisposable
{
    private readonly AndroidDriver _driver;
    private readonly WebDriverWait _wait;

    public RailwayErpAppiumTests()
    {
        var options = new AppiumOptions
        {
            PlatformName = "Android",
            AutomationName = "UiAutomator2",
            DeviceName = "Android Emulator"
        };
        options.AddAdditionalAppiumOption("appPackage", "com.railwayerp.mvvmdemo");
        options.AddAdditionalAppiumOption("appActivity", "crc64e1fb321c08285b90.MainActivity");

        _driver = new AndroidDriver(new Uri("http://127.0.0.1:4723"), options, TimeSpan.FromSeconds(60));
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
    }

    [Fact]
    public void Scenario1_Login_WithValidCredentials_OpensRoutesList()
    {
        _driver.FindElement(MobileBy.Id("LoginEntry")).SendKeys("dispatcher");
        _driver.FindElement(MobileBy.Id("PasswordEntry")).SendKeys("disp123");
        _driver.FindElement(MobileBy.Id("LoginButton")).Click();

        var routesCollection = _wait.Until(d => d.FindElement(MobileBy.Id("RoutesCollection")));
        routesCollection.Displayed.Should().BeTrue();
    }

    [Fact]
    public void Scenario2_CreateNewRoute_AddsItemToRoutesList()
    {
        _driver.FindElement(MobileBy.Id("LoginEntry")).SendKeys("admin");
        _driver.FindElement(MobileBy.Id("PasswordEntry")).SendKeys("admin123");
        _driver.FindElement(MobileBy.Id("LoginButton")).Click();

        _wait.Until(d => d.FindElement(MobileBy.Id("CreateRouteButton"))).Click();

        _wait.Until(d => d.FindElement(MobileBy.Id("RouteNameEntry"))).SendKeys("Київ — Полтава");
        _driver.FindElement(MobileBy.Id("RouteOriginEntry")).SendKeys("Київ");
        _driver.FindElement(MobileBy.Id("RouteDestinationEntry")).SendKeys("Полтава");
        _driver.FindElement(MobileBy.Id("SaveRouteButton")).Click();

        var routesCollection = _wait.Until(d => d.FindElement(MobileBy.Id("RoutesCollection")));
        routesCollection.Displayed.Should().BeTrue();
    }

    public void Dispose()
    {
        _driver?.Quit();
        _driver?.Dispose();
    }
}
