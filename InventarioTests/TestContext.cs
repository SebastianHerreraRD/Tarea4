namespace InventarioTests;

public record TestCase(string Id, string Story, string Type, string Name, Action<TestContext> Run);

// Datos y pasos disponibles para cada prueba.
public class TestContext(Browser browser, string screenshotFolder, string testId)
{
    private readonly List<string> _screenshots = [];

    public Browser Browser { get; } = browser;
    public IReadOnlyList<string> Screenshots => _screenshots;

    // Toma una captura y la agrega al reporte.
    public void Capture(string step)
    {
        var file = $"{testId}_{_screenshots.Count + 1:00}_{step}.png";
        Browser.Screenshot(Path.Combine(screenshotFolder, file));
        _screenshots.Add(file);
    }

    public void Login(string user = "admin", string password = "Admin123!")
    {
        Browser.Open("/login");
        Browser.Type("username", user);
        Browser.Type("password", password);
        Browser.Click("btn-login");
    }

    public void FillProduct(string name, string quantity, string price)
    {
        Browser.Type("name", name);
        Browser.Type("quantity", quantity);
        Browser.Type("price", price);
        Browser.Click("btn-save");
    }

    public void CreateProduct(string name, string quantity = "10", string price = "25.50")
    {
        Browser.Open("/products/new");
        FillProduct(name, quantity, price);
        Check.Equal("Producto creado correctamente.", Browser.Text("success"));
    }

    public void Search(string text)
    {
        Browser.Type("search", text);
        Browser.Click("btn-search");
    }
}

public static class Check
{
    public static void True(bool condition, string message)
    {
        if (!condition) throw new Exception("Verificación fallida: " + message);
    }

    public static void Equal(string expected, string actual) =>
        True(expected == actual, $"se esperaba '{expected}' y se obtuvo '{actual}'.");
}
