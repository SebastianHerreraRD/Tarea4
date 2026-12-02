using System.Diagnostics;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;

namespace InventarioTests;

// Acciones reutilizables sobre el navegador.
public sealed class Browser : IDisposable
{
    private readonly IWebDriver _driver;
    private readonly string _baseUrl;
    private readonly int _pause;

    public Browser(string baseUrl)
    {
        _baseUrl = baseUrl;
        _pause = int.TryParse(Environment.GetEnvironmentVariable("PAUSA_MS"), out var ms) ? ms : 500;
        var headless = Environment.GetEnvironmentVariable("HEADLESS") == "1";

        if (Environment.GetEnvironmentVariable("BROWSER")?.ToLower() == "edge")
        {
            var options = new EdgeOptions();
            options.AddArgument("--window-size=1200,900");
            if (headless) options.AddArgument("--headless=new");
            _driver = new EdgeDriver(options);
        }
        else
        {
            var options = new ChromeOptions();
            options.AddArgument("--window-size=1200,900");
            if (headless) options.AddArgument("--headless=new");
            // Evita los avisos de contraseñas de Chrome durante las pruebas.
            options.AddUserProfilePreference("credentials_enable_service", false);
            options.AddUserProfilePreference("profile.password_manager_leak_detection", false);
            _driver = new ChromeDriver(options);
        }
    }

    public void Open(string path)
    {
        _driver.Navigate().GoToUrl(_baseUrl + path);
        Pause();
    }

    public void Type(string id, string text)
    {
        var field = Find(By.Id(id));
        field.Clear();
        field.SendKeys(text);
    }

    // Hace clic y espera a que cargue la página siguiente.
    public void Click(By by)
    {
        var oldPage = _driver.FindElement(By.TagName("html"));
        Find(by).Click();
        WaitUntil(() =>
        {
            try { _ = oldPage.TagName; return false; }
            catch (WebDriverException) { return true; } // elemento obsoleto o página cambiando
        }, "la página no cambió");
        WaitUntil(() => Equals(((IJavaScriptExecutor)_driver)
            .ExecuteScript("return document.readyState"), "complete"), "la página no terminó de cargar");
        Pause();
    }

    public void Click(string id) => Click(By.Id(id));

    public string Text(string id) => Find(By.Id(id)).Text;

    public string Value(string id) => Find(By.Id(id)).GetDomProperty("value") ?? "";

    public bool Exists(By by) => _driver.FindElements(by).Count > 0;

    public static By Row(string name) => By.XPath($"//tr[@data-name='{name}']");

    public string Cell(string name, string column) =>
        Find(Row(name)).FindElement(By.ClassName(column)).Text;

    public void ClickInRow(string name, string action) =>
        Click(By.XPath($"//tr[@data-name='{name}']//a[@class='{action}']"));

    public string CurrentUrl => _driver.Url;

    public void Screenshot(string path) =>
        ((ITakesScreenshot)_driver).GetScreenshot().SaveAsFile(path);

    private IWebElement Find(By by)
    {
        IWebElement? element = null;
        WaitUntil(() =>
        {
            try { element = _driver.FindElements(by).FirstOrDefault(); }
            catch (WebDriverException) { return false; } // la página aún está cambiando
            return element is not null;
        }, $"no se encontró el elemento {by}");
        return element!;
    }

    private static void WaitUntil(Func<bool> condition, string failure)
    {
        var timer = Stopwatch.StartNew();
        while (!condition())
        {
            if (timer.Elapsed > TimeSpan.FromSeconds(10))
                throw new TimeoutException("Tiempo agotado: " + failure);
            Thread.Sleep(100);
        }
    }

    private void Pause() => Thread.Sleep(_pause);

    public void Dispose() => _driver.Quit();
}
