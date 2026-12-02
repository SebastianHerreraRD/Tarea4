using OpenQA.Selenium;

namespace InventarioTests;

// 5 historias de usuario x 3 tipos de prueba = 15 casos.
public static class TestCases
{
    private const string Happy = "Camino feliz";
    private const string Negative = "Negativa";
    private const string Limit = "Límites";

    public static List<TestCase> All() =>
    [
        new("CP01", "HU01 Login", Happy, "Entrar con credenciales válidas", t =>
        {
            t.Login();
            Check.True(t.Browser.Exists(By.Id("btn-logout")), "debe mostrarse el inventario.");
            t.Capture("sesion_iniciada");
        }),

        new("CP02", "HU01 Login", Negative, "Rechazar una contraseña incorrecta", t =>
        {
            t.Login(password: "incorrecta");
            Check.Equal("Usuario o contraseña incorrectos.", t.Browser.Text("error"));
            t.Capture("acceso_rechazado");
            t.Browser.Open("/products");
            Check.True(t.Browser.CurrentUrl.Contains("/login"), "no debe permitir entrar sin sesión.");
            t.Capture("ruta_protegida");
        }),

        new("CP03", "HU01 Login", Limit, "Validar 20 y 21 caracteres", t =>
        {
            t.Login(new string('a', 20), new string('b', 20));
            Check.Equal("Usuario o contraseña incorrectos.", t.Browser.Text("error"));
            t.Capture("20_caracteres");
            t.Login(new string('a', 21), "clave");
            Check.Equal("Usuario y contraseña admiten máximo 20 caracteres.", t.Browser.Text("error"));
            t.Capture("usuario_21");
            t.Login("admin", new string('b', 21));
            Check.Equal("Usuario y contraseña admiten máximo 20 caracteres.", t.Browser.Text("error"));
            t.Capture("clave_21");
        }),

        new("CP04", "HU02 Crear", Happy, "Crear un producto válido", t =>
        {
            t.Login();
            t.Browser.Click("btn-new");
            t.FillProduct("Teclado", "10", "25.50");
            Check.Equal("Producto creado correctamente.", t.Browser.Text("success"));
            Check.Equal("10", t.Browser.Cell("Teclado", "quantity"));
            Check.Equal("25.50", t.Browser.Cell("Teclado", "price"));
            t.Capture("producto_creado");
        }),

        new("CP05", "HU02 Crear", Negative, "Rechazar un nombre vacío", t =>
        {
            t.Login();
            t.Browser.Click("btn-new");
            t.FillProduct("", "10", "25.50");
            Check.Equal("El nombre es obligatorio.", t.Browser.Text("error"));
            t.Capture("nombre_vacio");
            t.Browser.Open("/products");
            Check.Equal("No hay productos registrados.", t.Browser.Text("empty"));
            t.Capture("no_se_guardo");
        }),

        new("CP06", "HU02 Crear", Limit, "Validar límites de nombre y cantidad", t =>
        {
            t.Login();
            t.CreateProduct("abc", "0");
            t.Capture("minimos_validos");
            var longName = new string('x', 50);
            t.CreateProduct(longName, "1000");
            t.Capture("maximos_validos");

            var invalid = new[]
            {
                ("ab", "5", "El nombre debe tener entre 3 y 50 caracteres.", "nombre_2"),
                (new string('y', 51), "5", "El nombre debe tener entre 3 y 50 caracteres.", "nombre_51"),
                ("Monitor", "-1", "La cantidad debe estar entre 0 y 1000.", "cantidad_menos_1"),
                ("Monitor", "1001", "La cantidad debe estar entre 0 y 1000.", "cantidad_1001")
            };
            foreach (var (name, quantity, message, step) in invalid)
            {
                t.Browser.Open("/products/new");
                t.FillProduct(name, quantity, "10");
                Check.Equal(message, t.Browser.Text("error"));
                t.Capture(step);
            }
        }),

        new("CP07", "HU03 Consultar", Happy, "Buscar un producto existente", t =>
        {
            t.Login();
            t.CreateProduct("Mouse");
            t.CreateProduct("Impresora");
            t.Search("mou");
            Check.True(t.Browser.Exists(Browser.Row("Mouse")), "debe aparecer Mouse.");
            Check.True(!t.Browser.Exists(Browser.Row("Impresora")), "no debe aparecer Impresora.");
            t.Capture("resultado");
        }),

        new("CP08", "HU03 Consultar", Negative, "Buscar un producto inexistente", t =>
        {
            t.Login();
            t.CreateProduct("Mouse");
            t.Search("Televisor");
            Check.Equal("No se encontraron productos.", t.Browser.Text("empty"));
            t.Capture("sin_resultados");
        }),

        new("CP09", "HU03 Consultar", Limit, "Buscar con 50 y 51 caracteres", t =>
        {
            t.Login();
            var name = new string('m', 50);
            t.CreateProduct(name);
            t.Search(name);
            Check.True(t.Browser.Exists(Browser.Row(name)), "debe encontrar el nombre de 50 caracteres.");
            t.Capture("busqueda_50");
            t.Search(name + "m");
            Check.Equal("La búsqueda admite máximo 50 caracteres.", t.Browser.Text("error"));
            t.Capture("busqueda_51");
        }),

        new("CP10", "HU04 Actualizar", Happy, "Actualizar un producto", t =>
        {
            t.Login();
            t.CreateProduct("Laptop");
            t.Browser.ClickInRow("Laptop", "edit");
            t.FillProduct("Laptop Pro", "5", "900");
            Check.Equal("Producto actualizado correctamente.", t.Browser.Text("success"));
            Check.Equal("5", t.Browser.Cell("Laptop Pro", "quantity"));
            Check.Equal("900.00", t.Browser.Cell("Laptop Pro", "price"));
            Check.True(!t.Browser.Exists(Browser.Row("Laptop")), "no debe quedar el nombre anterior.");
            t.Capture("producto_actualizado");
        }),

        new("CP11", "HU04 Actualizar", Negative, "Rechazar una cantidad no numérica", t =>
        {
            t.Login();
            t.CreateProduct("Camara", "8");
            t.Browser.ClickInRow("Camara", "edit");
            t.FillProduct("Camara", "muchas", "25.50");
            Check.Equal("La cantidad debe ser un número entero.", t.Browser.Text("error"));
            t.Capture("cantidad_invalida");
            t.Browser.Open("/products");
            Check.Equal("8", t.Browser.Cell("Camara", "quantity"));
            t.Capture("sin_cambios");
        }),

        new("CP12", "HU04 Actualizar", Limit, "Validar límites del precio", t =>
        {
            t.Login();
            t.CreateProduct("Router");
            foreach (var (price, shown, step) in new[] { ("0.01", "0.01", "precio_minimo"), ("100000", "100000.00", "precio_maximo") })
            {
                t.Browser.ClickInRow("Router", "edit");
                t.FillProduct("Router", "10", price);
                Check.Equal(shown, t.Browser.Cell("Router", "price"));
                t.Capture(step);
            }
            foreach (var (price, step) in new[] { ("0", "precio_cero"), ("100000.01", "precio_excedido") })
            {
                t.Browser.ClickInRow("Router", "edit");
                t.FillProduct("Router", "10", price);
                Check.Equal("El precio debe estar entre 0.01 y 100000.", t.Browser.Text("error"));
                t.Capture(step);
                t.Browser.Open("/products");
                Check.Equal("100000.00", t.Browser.Cell("Router", "price"));
            }
        }),

        new("CP13", "HU05 Eliminar", Happy, "Eliminar un producto con confirmación", t =>
        {
            t.Login();
            t.CreateProduct("Parlante");
            t.CreateProduct("Microfono");
            t.Browser.ClickInRow("Parlante", "delete");
            t.Capture("confirmacion");
            t.Browser.Click("btn-confirm");
            Check.Equal("Producto eliminado correctamente.", t.Browser.Text("success"));
            Check.True(!t.Browser.Exists(Browser.Row("Parlante")), "Parlante debe desaparecer.");
            Check.True(t.Browser.Exists(Browser.Row("Microfono")), "Microfono debe conservarse.");
            t.Capture("eliminado");
        }),

        new("CP14", "HU05 Eliminar", Negative, "Rechazar un producto inexistente", t =>
        {
            t.Login();
            t.CreateProduct("Pantalla");
            t.Browser.Open("/products/9999/delete");
            Check.Equal("El producto no existe.", t.Browser.Text("error"));
            Check.True(t.Browser.Exists(Browser.Row("Pantalla")), "los demás productos deben conservarse.");
            t.Capture("producto_inexistente");
        }),

        new("CP15", "HU05 Eliminar", Limit, "Eliminar el último producto", t =>
        {
            t.Login();
            t.CreateProduct("Unico");
            t.Browser.ClickInRow("Unico", "delete");
            t.Browser.Click("btn-confirm");
            Check.Equal("No hay productos registrados.", t.Browser.Text("empty"));
            t.Capture("inventario_vacio");
        })
    ];
}
