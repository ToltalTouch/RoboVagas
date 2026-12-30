using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace RoboVagas;

public sealed class LinkedInBot : IDisposable
{
    private const string DefaultLoginUrl = "https://www.linkedin.com/login";

    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;
    private readonly string _loginUrl;
    private bool _disposed;

    public LinkedInBot(bool headless = false, string loginUrl = DefaultLoginUrl)
    {
        _driver = WebDriverFactory.CreateEdgeDriver(headless);
        _wait = WebDriverFactory.CreateWait(_driver, TimeSpan.FromSeconds(120));
        _loginUrl = loginUrl;
    }

    public bool PerformLogin()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        try
        {
            Console.WriteLine("Acessando LinkedIn para login...");
            _driver.Navigate().GoToUrl(_loginUrl);
            string initialUrl = _driver.Url;

            string email = ConsoleHelper.ReadRequiredInput("Digite seu email: ");
            string password = ConsoleHelper.ReadPassword("Digite sua senha: ");

            Console.WriteLine("Realizando login...");
            IWebElement usernameInput = _wait.Until(d => d.FindElement(By.Id("username")));
            usernameInput.Clear();
            usernameInput.SendKeys(email);

            IWebElement passwordInput = _wait.Until(d => d.FindElement(By.Id("password")));
            passwordInput.Clear();
            passwordInput.SendKeys(password);
            passwordInput.SendKeys(Keys.Enter);

            try
            {
                _wait.Until(d => d.Url != initialUrl);
                Console.WriteLine("Login bem-sucedido!");
                Console.WriteLine($"Título da página: {_driver.Title}");
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("Falha no login: URL não mudou após o tempo limite.");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ocorreu um erro durante o login: {ex.Message}");
            return false;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        WebDriverFactory.SafeDispose(_driver);
    }
}
