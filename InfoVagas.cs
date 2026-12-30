using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace RoboVagas;

public sealed class InfoVagas : IDisposable
{
    private const string DefaultSearchUrl =
        "https://www.infojobs.com.br/vagas-de-emprego-desenvolvedor-em-distrito-federal-trabalho-home-office.aspx";

    private readonly IWebDriver _driver;
    private readonly WebDriverWait _wait;
    private readonly string _searchUrl;
    private bool _disposed;

    public InfoVagas(bool headless = false, string searchUrl = DefaultSearchUrl)
    {
        _driver = WebDriverFactory.CreateEdgeDriver(headless);
        _wait = WebDriverFactory.CreateWait(_driver, TimeSpan.FromSeconds(30));
        _searchUrl = searchUrl;
    }

    private void AcceptCookiesIfPresent()
    {
        var shortWait = WebDriverFactory.CreateWait(_driver, TimeSpan.FromSeconds(8));

        try
        {
            IWebElement agreeButton = shortWait.Until(driver =>
            {
                var elements = driver.FindElements(By.Id("didomi-notice-agree-button"));
                var button = elements.FirstOrDefault();
                return (button is not null && button.Displayed && button.Enabled) ? button : null;
            });

            Console.WriteLine("Aceitando cookies...");
            agreeButton.Click();
        }
        catch (WebDriverTimeoutException)
        {
            Console.WriteLine("Banner de cookies não exibido; seguindo.");
        }
    }

    private void ScrollToBottom()
    {
        Console.WriteLine("Rolando a página para carregar mais vagas...");
        var js = (IJavaScriptExecutor)_driver;
        long previousHeight = -1;

        for (int i = 0; i < 10; i++)
        {
            long currentHeight = Convert.ToInt64(js.ExecuteScript("return document.body.scrollHeight;"));
            if (currentHeight == previousHeight)
            {
                break;
            }

            previousHeight = currentHeight;
            js.ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
            Thread.Sleep(800);
        }
    }

    private List<(string Title, string? Url)> CollectJobs()
    {
        var jobs = new List<(string Title, string? Url)>();

        try
        {
            var vagasRows = _wait.Until(d =>
            {
                var rows = d.FindElements(By.ClassName("grid-row"));
                return rows.Count > 0 ? rows : null;
            });

            foreach (var vagaRow in vagasRows)
            {
                string title = vagaRow.Text.Trim();
                if (string.IsNullOrEmpty(title))
                {
                    continue;
                }

                string? url = vagaRow
                    .FindElements(By.XPath(".//*[@id='VacancyHeader']/div[3]/div[1]/a"))
                    .FirstOrDefault()
                    ?.GetAttribute("href");

                jobs.Add((title, url));
            }
        }
        catch (WebDriverTimeoutException)
        {
            Console.WriteLine("Nenhuma vaga encontrada dentro do tempo limite.");
        }

        return jobs;
    }

    public void ExibirInfoVagas()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        Console.WriteLine("Exibindo informações das vagas...");
        _driver.Navigate().GoToUrl(_searchUrl);

        AcceptCookiesIfPresent();
        ScrollToBottom();

        var jobs = CollectJobs();
        if (jobs.Count == 0)
        {
            Console.WriteLine("Nenhuma vaga encontrada.");
            return;
        }

        Console.WriteLine($"\n{jobs.Count} vaga(s) encontrada(s):");
        for (int i = 0; i < jobs.Count; i++)
        {
            var (title, url) = jobs[i];
            Console.WriteLine($"\n[{i + 1}] {title}");
            Console.WriteLine($"Link: {url ?? "Não disponível"}");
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
