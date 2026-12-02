# Inventario con pruebas automatizadas (Selenium + C#)

- `InventarioApp`: aplicación web ASP.NET Core con login y CRUD de productos.
- `InventarioTests`: 15 casos de prueba con Selenium WebDriver, capturas y reporte HTML.

## Requisitos
SDK de .NET 8 o posterior, Google Chrome (o Edge) e internet en la primera ejecución.

## Ejecutar la aplicación
    dotnet run --project InventarioApp --urls http://localhost:5080
Usuario de demostración: `admin` / `Admin123!` (solo para la práctica).

## Ejecutar las pruebas
    dotnet run --project InventarioTests
Las pruebas inician la aplicación, usan datos separados y generan
`Resultados/<fecha>/reporte.html` con la carpeta `capturas`.

Para usar Edge, en CMD: `set BROWSER=edge` antes de ejecutar.
