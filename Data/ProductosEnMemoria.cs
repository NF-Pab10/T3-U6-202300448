using PideYa.Models;

namespace PideYa.Data;

public static class ProductosEnMemoria
{
    public static List<Producto> Lista = new()
    {
        new() { Id = 1, Nombre = "Café americano", Precio = 10, Activo = true },
        new() { Id = 2, Nombre = "Capuchino", Precio = 15, Activo = true },
        new() { Id = 3, Nombre = "Sándwich de jamón", Precio = 20, Activo = true },
        new() { Id = 4, Nombre = "Pan con pollo", Precio = 18, Activo = false },
        new() { Id = 5, Nombre = "Jugo de naranja", Precio = 12, Activo = true }
    };
}
