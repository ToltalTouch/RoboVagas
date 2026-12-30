using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace RoboVagas;

public static class WebDriverFactory
{
    /// <summary>
    /// Cria uma instância configurada do EdgeDriver com preferências padrão de automação.
    /// </summary>
    public static IWebDriver CreateEdgeDriver(bool headless = false)
    {
        var driverService = EdgeDriverService.CreateDefaultService();
        driverService.HideCommandPromptWindow = true;

        var options = new EdgeOptions();
        options.AddUserProfilePreference("profile.default_content_setting_values.geolocation", 2);
        options.AddUserProfilePreference("profile.default_content_setting_values.notifications", 2);
        options.AddArgument("--start-maximized");
        options.AddArgument("--disable-blink-features=AutomationControlled");

        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        return new EdgeDriver(driverService, options);
    }

    public static WebDriverWait CreateWait(IWebDriver driver, TimeSpan timeout)
    {
        return new WebDriverWait(driver, timeout);
    }

    public static void SafeDispose(IWebDriver? driver)
    {
        if (driver is null)
        {
            return;
        }

        try
        {
            driver.Quit();
        }
        catch
        {
            // Ignora erros ao encerrar a sessão do navegador durante a limpeza.
        }
        finally
        {
            driver.Dispose();
        }
    }
}
