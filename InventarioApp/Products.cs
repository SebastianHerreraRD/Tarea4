using System.Globalization;
using System.Text.Json;

namespace InventarioApp;

public record Product(int Id, string Name, int Quantity, decimal Price);

// Guarda los productos en un archivo JSON.
public class ProductStore(string path)
{
    public List<Product> All() =>
        File.Exists(path)
            ? JsonSerializer.Deserialize<List<Product>>(File.ReadAllText(path)) ?? []
            : [];

    public Product? Find(int id) => All().FirstOrDefault(p => p.Id == id);

    public void Save(Product product)
    {
        var products = All();
        if (product.Id == 0)
        {
            var nextId = products.Count == 0 ? 1 : products.Max(p => p.Id) + 1;
            products.Add(product with { Id = nextId });
        }
        else
        {
            var index = products.FindIndex(p => p.Id == product.Id);
            if (index >= 0) products[index] = product;
        }
        Write(products);
    }

    public void Delete(int id) => Write(All().Where(p => p.Id != id).ToList());

    private void Write(List<Product> products) =>
        File.WriteAllText(path, JsonSerializer.Serialize(products));
}

public static class ProductValidator
{
    public static string? Validate(string name, string quantityText, string priceText,
        int id, IEnumerable<Product> products, out Product? product)
    {
        product = null;
        name = name.Trim();

        if (name.Length == 0) return "El nombre es obligatorio.";
        if (name.Length is < 3 or > 50) return "El nombre debe tener entre 3 y 50 caracteres.";
        if (products.Any(p => p.Id != id && p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            return "Ya existe un producto con ese nombre.";
        if (!int.TryParse(quantityText, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var quantity))
            return "La cantidad debe ser un número entero.";
        if (quantity is < 0 or > 1000) return "La cantidad debe estar entre 0 y 1000.";
        if (!decimal.TryParse(priceText, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var price))
            return "El precio debe ser un número (use punto decimal).";
        if (price < 0.01m || price > 100000m) return "El precio debe estar entre 0.01 y 100000.";
        if (decimal.Round(price, 2) != price) return "El precio admite máximo 2 decimales.";

        product = new Product(id, name, quantity, price);
        return null;
    }
}
