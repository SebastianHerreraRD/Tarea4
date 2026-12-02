using System.Globalization;
using System.Security.Claims;
using InventarioApp;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = "/login");
builder.Services.AddAuthorization();
builder.Services.AddAntiforgery();

var dataFile = Environment.GetEnvironmentVariable("INVENTORY_FILE") ?? "productos.json";
builder.Services.AddSingleton(new ProductStore(dataFile));

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

// Campo oculto que protege los formularios contra peticiones falsificadas (CSRF).
string Token(HttpContext context, IAntiforgery antiforgery)
{
    var tokens = antiforgery.GetAndStoreTokens(context);
    return $"<input type=\"hidden\" name=\"{tokens.FormFieldName}\" value=\"{tokens.RequestToken}\">";
}

IResult Html(string content, int status = 200) =>
    Results.Content(content, "text/html; charset=utf-8", statusCode: status);

app.MapGet("/", () => Results.Redirect("/products"));

app.MapGet("/login", (HttpContext context, IAntiforgery antiforgery) =>
    Html(Views.Login(Token(context, antiforgery))));

app.MapPost("/login", async (HttpContext context, IAntiforgery antiforgery) =>
{
    if (!await antiforgery.IsRequestValidAsync(context)) return Results.BadRequest();
    var form = await context.Request.ReadFormAsync();
    var username = form["username"].ToString();
    var password = form["password"].ToString();

    string? error = null;
    if (username.Length == 0 || password.Length == 0) error = "Usuario y contraseña son obligatorios.";
    else if (username.Length > 20 || password.Length > 20) error = "Usuario y contraseña admiten máximo 20 caracteres.";
    // Credenciales de demostración para la práctica; no usar así en un sistema real.
    else if (username != "admin" || password != "Admin123!") error = "Usuario o contraseña incorrectos.";

    if (error is not null) return Html(Views.Login(Token(context, antiforgery), error));

    var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, username)],
        CookieAuthenticationDefaults.AuthenticationScheme);
    await context.SignInAsync(new ClaimsPrincipal(identity));
    return Results.Redirect("/products");
});

var secure = app.MapGroup("").RequireAuthorization();

secure.MapPost("/logout", async (HttpContext context, IAntiforgery antiforgery) =>
{
    if (!await antiforgery.IsRequestValidAsync(context)) return Results.BadRequest();
    await context.SignOutAsync();
    return Results.Redirect("/login");
});

secure.MapGet("/products", (HttpContext context, IAntiforgery antiforgery, ProductStore store, string? q, string? msg) =>
{
    var query = (q ?? "").Trim();
    var token = Token(context, antiforgery);
    if (query.Length > 50)
        return Html(Views.List(token, store.All(), "", null, "La búsqueda admite máximo 50 caracteres.", store.All()));

    var products = store.All().Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
    var message = msg switch
    {
        "created" => "Producto creado correctamente.",
        "updated" => "Producto actualizado correctamente.",
        "deleted" => "Producto eliminado correctamente.",
        _ => null
    };
    return Html(Views.List(token, products, query, message, null, store.All()));
});

secure.MapGet("/products/new", (HttpContext context, IAntiforgery antiforgery) =>
    Html(Views.Form(Token(context, antiforgery), 0, "", "", "")));

secure.MapGet("/products/{id:int}/edit", (int id, HttpContext context, IAntiforgery antiforgery, ProductStore store) =>
{
    var product = store.Find(id);
    if (product is null) return NotFoundPage(context, antiforgery, store);
    return Html(Views.Form(Token(context, antiforgery), id, product.Name,
        product.Quantity.ToString(), product.Price.ToString(CultureInfo.InvariantCulture)));
});

secure.MapPost("/products/new", (HttpContext context, IAntiforgery antiforgery, ProductStore store) =>
    SaveProduct(0, context, antiforgery, store));

secure.MapPost("/products/{id:int}/edit", (int id, HttpContext context, IAntiforgery antiforgery, ProductStore store) =>
    SaveProduct(id, context, antiforgery, store));

secure.MapGet("/products/{id:int}/delete", (int id, HttpContext context, IAntiforgery antiforgery, ProductStore store) =>
{
    var product = store.Find(id);
    return product is null
        ? NotFoundPage(context, antiforgery, store)
        : Html(Views.ConfirmDelete(Token(context, antiforgery), product));
});

secure.MapPost("/products/{id:int}/delete", async (int id, HttpContext context, IAntiforgery antiforgery, ProductStore store) =>
{
    if (!await antiforgery.IsRequestValidAsync(context)) return Results.BadRequest();
    if (store.Find(id) is null) return NotFoundPage(context, antiforgery, store);
    store.Delete(id);
    return Results.Redirect("/products?msg=deleted");
});

app.Run();

IResult NotFoundPage(HttpContext context, IAntiforgery antiforgery, ProductStore store) =>
    Html(Views.List(Token(context, antiforgery), store.All(), "", null, "El producto no existe."), 404);

async Task<IResult> SaveProduct(int id, HttpContext context, IAntiforgery antiforgery, ProductStore store)
{
    if (!await antiforgery.IsRequestValidAsync(context)) return Results.BadRequest();
    if (id != 0 && store.Find(id) is null) return NotFoundPage(context, antiforgery, store);

    var form = await context.Request.ReadFormAsync();
    var name = form["name"].ToString();
    var quantity = form["quantity"].ToString();
    var price = form["price"].ToString();

    var error = ProductValidator.Validate(name, quantity, price, id, store.All(), out var product);
    if (error is not null)
        return Html(Views.Form(Token(context, antiforgery), id, name, quantity, price, error));

    store.Save(product!);
    return Results.Redirect(id == 0 ? "/products?msg=created" : "/products?msg=updated");
}
