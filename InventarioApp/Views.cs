using System.Globalization;
using System.Net;

namespace InventarioApp;

// Genera el HTML. E() codifica los textos para evitar inyección de HTML.
// Los id, las clases edit/delete/quantity/price y los mensajes los usan las pruebas de Selenium.
public static class Views
{
    private static string E(string? text) => WebUtility.HtmlEncode(text ?? "");

    private static string Money(decimal value) => value.ToString("N2", CultureInfo.InvariantCulture);

    private const string Css = """
        :root{--ink:#0f1c2e;--muted:#5b6b7f;--line:#e3e8ef;--bg:#f4f6fa;--brand:#0b5cab;--brand-dark:#084a8c;
              --brand-soft:#e8f1fb;--ok:#146c43;--ok-bg:#e6f4ec;--bad:#a4262c;--bad-bg:#fdecec;--warn:#8a5a00;--warn-bg:#fff4db}
        *{box-sizing:border-box}
        body{margin:0;font-family:"Segoe UI",system-ui,-apple-system,Roboto,Arial,sans-serif;background:var(--bg);color:var(--ink);line-height:1.5}
        a{color:var(--brand)}
        h1{font-size:1.6rem;margin:0 0 4px;letter-spacing:-.01em}
        .subtitle{color:var(--muted);margin:0 0 22px}
        .topbar{background:#0f1c2e;color:#fff}
        .topbar-inner{max-width:1040px;margin:0 auto;padding:12px 24px;display:flex;align-items:center;justify-content:space-between}
        .brand{display:flex;align-items:center;gap:10px;font-weight:700;font-size:1.05rem;letter-spacing:.02em}
        .brand-mark{width:30px;height:30px;border-radius:8px;background:var(--brand);display:grid;place-items:center;font-size:.85rem}
        .user{display:flex;align-items:center;gap:14px;font-size:.9rem;color:#c5d0df}
        .user form{margin:0}
        .container{max-width:1040px;margin:0 auto;padding:28px 24px 48px}
        .card{background:#fff;border:1px solid var(--line);border-radius:12px;padding:24px;box-shadow:0 1px 3px rgba(15,28,46,.06)}
        label{display:block;font-weight:600;font-size:.88rem;margin-bottom:5px}
        input{width:100%;padding:10px 12px;margin-bottom:16px;border:1px solid #c3ccd8;border-radius:8px;font:inherit;background:#fff}
        input:focus{outline:3px solid #b7d3f2;border-color:var(--brand)}
        button,.button{display:inline-block;background:var(--brand);color:#fff;border:0;padding:10px 18px;border-radius:8px;font:inherit;font-weight:600;text-decoration:none;cursor:pointer}
        button:hover,.button:hover{background:var(--brand-dark)}
        button:focus-visible,.button:focus-visible,a:focus-visible{outline:3px solid #b7d3f2;outline-offset:2px}
        .btn-light{background:#fff;color:var(--ink);border:1px solid #c3ccd8}
        .btn-light:hover{background:var(--bg)}
        .topbar button{background:transparent;border:1px solid #3b4d66;padding:6px 14px;color:#fff}
        .topbar button:hover{background:#1c2f49}
        .error,.success{padding:12px 14px;border-radius:8px;margin:0 0 18px;border:1px solid;font-weight:500}
        .error{background:var(--bad-bg);color:var(--bad);border-color:#f3c1c3}
        .success{background:var(--ok-bg);color:var(--ok);border-color:#b9dfc9}
        .stats{display:grid;grid-template-columns:repeat(3,1fr);gap:14px;margin-bottom:20px}
        .stat{background:#fff;border:1px solid var(--line);border-radius:12px;padding:16px 18px}
        .stat span{display:block;color:var(--muted);font-size:.82rem;text-transform:uppercase;letter-spacing:.05em}
        .stat strong{font-size:1.5rem}
        .toolbar{display:flex;gap:14px;align-items:flex-end;justify-content:space-between;flex-wrap:wrap;margin-bottom:16px}
        .toolbar form{display:flex;gap:10px;align-items:flex-end;flex:1;min-width:260px;max-width:480px}
        .toolbar .field{flex:1}.toolbar input{margin-bottom:0}
        .table-wrap{overflow-x:auto}
        table{width:100%;border-collapse:collapse}
        th{font-size:.78rem;text-transform:uppercase;letter-spacing:.05em;color:var(--muted);background:#f8fafc}
        th,td{padding:12px 14px;text-align:left;border-bottom:1px solid var(--line);overflow-wrap:anywhere}
        tbody tr:hover{background:#f8fbff}
        td.quantity,td.price,th.num{text-align:right}
        td a.edit,td a.delete{font-weight:600;text-decoration:none;padding:5px 10px;border-radius:6px;margin-right:4px}
        td a.edit{color:var(--brand);background:var(--brand-soft)}
        td a.delete{color:var(--bad);background:var(--bad-bg)}
        .badge{display:inline-block;padding:3px 10px;border-radius:999px;font-size:.78rem;font-weight:600}
        .badge.ok{background:var(--ok-bg);color:var(--ok)}.badge.low{background:var(--warn-bg);color:var(--warn)}.badge.out{background:var(--bad-bg);color:var(--bad)}
        .empty-state{text-align:center;padding:42px 12px;color:var(--muted);font-size:1.05rem;margin:0}
        .narrow{max-width:520px;margin:0 auto}
        .actions{display:flex;gap:12px;align-items:center;margin-top:6px}
        .hint{color:var(--muted);font-size:.8rem;font-weight:400}
        .login-page{min-height:100vh;display:grid;grid-template-columns:1.1fr 1fr}
        .login-brand{background:linear-gradient(150deg,#0f1c2e,#0b5cab);color:#fff;padding:56px;display:flex;flex-direction:column;justify-content:center}
        .login-brand h2{font-size:2rem;margin:18px 0 10px;letter-spacing:-.02em}
        .login-brand p{color:#cfe0f5;max-width:380px;margin:0}
        .login-form{display:flex;align-items:center;justify-content:center;padding:32px}
        .login-form .card{width:100%;max-width:400px}
        @media (max-width:760px){.login-page{grid-template-columns:1fr}.login-brand{display:none}.stats{grid-template-columns:1fr}
          .topbar-inner,.container{padding-left:16px;padding-right:16px}}
        """;

    private static string Page(string title, string body, string? token = null)
    {
        var bar = token is null ? "" : $"""
            <header class="topbar"><div class="topbar-inner">
              <div class="brand"><span class="brand-mark">IT</span>InvenTrack</div>
              <div class="user"><span>Administrador</span>
                <form method="post" action="/logout">{token}<button id="btn-logout">Cerrar sesión</button></form></div>
            </div></header>
            """;
        return $$"""
            <!doctype html>
            <html lang="es">
            <head>
              <meta charset="utf-8">
              <meta name="viewport" content="width=device-width, initial-scale=1">
              <title>{{E(title)}} - Inventario</title>
              <style>{{Css}}</style>
            </head>
            <body>{{bar}}{{body}}</body>
            </html>
            """;
    }

    private static string Alert(string kind, string? text) =>
        string.IsNullOrEmpty(text) ? "" : $"<p id=\"{kind}\" class=\"{kind}\" role=\"{(kind == "error" ? "alert" : "status")}\">{E(text)}</p>";

    public static string Login(string token, string? error = null) => Page("Iniciar sesión", $"""
        <div class="login-page">
          <section class="login-brand">
            <div class="brand"><span class="brand-mark">IT</span>InvenTrack</div>
            <h2>Control de inventario simple y confiable</h2>
            <p>Registre, consulte y actualice sus productos desde un solo lugar.</p>
          </section>
          <section class="login-form"><div class="card">
            <h1>Iniciar sesión</h1>
            <p class="subtitle">Ingrese sus credenciales para continuar.</p>
            {Alert("error", error)}
            <form method="post" action="/login">
              {token}
              <label for="username">Usuario</label><input id="username" name="username" autocomplete="off">
              <label for="password">Contraseña</label><input id="password" name="password" type="password" autocomplete="off">
              <button id="btn-login" style="width:100%">Entrar</button>
            </form>
          </div></section>
        </div>
        """);

    public static string List(string token, IEnumerable<Product> products, string query, string? message, string? error,
        IReadOnlyCollection<Product>? all = null)
    {
        var items = products.ToList();
        var totals = all ?? items;

        string Badge(int quantity) => quantity == 0 ? "<span class=\"badge out\">Sin stock</span>"
            : quantity <= 5 ? "<span class=\"badge low\">Stock bajo</span>"
            : "<span class=\"badge ok\">Disponible</span>";

        var rows = string.Concat(items.Select(p => $"""
            <tr data-name="{E(p.Name)}">
              <td>{E(p.Name)}</td>
              <td class="quantity">{p.Quantity}</td>
              <td class="price">{p.Price.ToString("0.00", CultureInfo.InvariantCulture)}</td>
              <td class="status">{Badge(p.Quantity)}</td>
              <td><a class="edit" href="/products/{p.Id}/edit">Editar</a><a class="delete" href="/products/{p.Id}/delete">Eliminar</a></td>
            </tr>
            """));
        var empty = query.Length > 0 ? "No se encontraron productos." : "No hay productos registrados.";
        var content = items.Count == 0
            ? $"<p id=\"empty\" class=\"empty-state\">{empty}</p>"
            : $"<div class=\"table-wrap\"><table><thead><tr><th>Nombre</th><th class=\"num\">Cantidad</th><th class=\"num\">Precio (RD$)</th><th>Estado</th><th>Acciones</th></tr></thead><tbody>{rows}</tbody></table></div>";

        return Page("Productos", $"""
            <main class="container">
              <h1>Inventario de productos</h1>
              <p class="subtitle">Administre las existencias y los precios de su catálogo.</p>
              {Alert("success", message)}{Alert("error", error)}
              <div class="stats">
                <div class="stat"><span>Productos</span><strong>{totals.Count}</strong></div>
                <div class="stat"><span>Unidades en stock</span><strong>{totals.Sum(p => p.Quantity):N0}</strong></div>
                <div class="stat"><span>Valor del inventario</span><strong>RD$ {Money(totals.Sum(p => p.Quantity * p.Price))}</strong></div>
              </div>
              <div class="card">
                <div class="toolbar">
                  <form method="get" action="/products">
                    <div class="field"><label for="search">Buscar por nombre</label><input id="search" name="q" value="{E(query)}"></div>
                    <button id="btn-search">Buscar</button>
                  </form>
                  <a id="btn-new" class="button" href="/products/new">Nuevo producto</a>
                </div>
                {content}
              </div>
            </main>
            """, token);
    }

    public static string Form(string token, int id, string name, string quantity, string price, string? error = null)
    {
        var title = id == 0 ? "Nuevo producto" : "Editar producto";
        var action = id == 0 ? "/products/new" : $"/products/{id}/edit";
        return Page(title, $"""
            <main class="container"><div class="narrow">
              <h1>{title}</h1>
              <p class="subtitle">Complete los datos del producto.</p>
              <div class="card">
                {Alert("error", error)}
                <form method="post" action="{action}">
                  {token}
                  <label for="name">Nombre <span class="hint">(3 a 50 caracteres)</span></label><input id="name" name="name" value="{E(name)}">
                  <label for="quantity">Cantidad <span class="hint">(0 a 1000)</span></label><input id="quantity" name="quantity" value="{E(quantity)}">
                  <label for="price">Precio en RD$ <span class="hint">(0.01 a 100000)</span></label><input id="price" name="price" value="{E(price)}">
                  <div class="actions"><button id="btn-save">Guardar</button><a class="button btn-light" href="/products">Cancelar</a></div>
                </form>
              </div>
            </div></main>
            """, token);
    }

    public static string ConfirmDelete(string token, Product product) => Page("Eliminar producto", $"""
        <main class="container"><div class="narrow"><div class="card">
          <h1>Eliminar producto</h1>
          <p class="subtitle">¿Seguro que desea eliminar <strong>{E(product.Name)}</strong>? Esta acción no se puede deshacer.</p>
          <form method="post" action="/products/{product.Id}/delete">
            {token}
            <div class="actions"><button id="btn-confirm" style="background:#a4262c">Sí, eliminar</button>
            <a id="btn-cancel" class="button btn-light" href="/products">Cancelar</a></div>
          </form>
        </div></div></main>
        """, token);
}
