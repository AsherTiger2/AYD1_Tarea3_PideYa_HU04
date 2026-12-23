using PideYa.Models;

namespace PideYa.Services;

public sealed class CatalogoProductos
{
    private readonly object _bloqueo = new();
    private readonly List<Producto> _productos =
    [
        new(1, "Café americano", 8.00m, true),
        new(2, "Sándwich de pollo", 18.00m, true),
        new(3, "Jugo de naranja", 10.00m, true),
        new(4, "Galleta de avena", 6.00m, false)
    ];

    public IReadOnlyList<Producto> Todos()
    {
        lock (_bloqueo)
            return _productos.ToArray();
    }

    public IReadOnlyList<Producto> Activos()
    {
        lock (_bloqueo)
            return _productos.Where(p => p.Activo).ToArray();
    }

    public bool CambiarEstado(int id)
    {
        lock (_bloqueo)
        {
            var indice = _productos.FindIndex(p => p.Id == id);
            if (indice < 0) return false;

            var producto = _productos[indice];
            _productos[indice] = producto with { Activo = !producto.Activo };
            return true;
        }
    }
}
