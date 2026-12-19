using Catalogo.API.Entidades;

namespace Catalogo.API.Servicios;

public class ServicioCatalogoEnMemoria
{
    private readonly List<Producto> _productos =
       [
       new()
        {
            Id = 1,
            Nombre = "Laptop Lenovo",
            Descripcion = "Laptop con 16 GB de RAM y SSD de 512 GB",
            Precio = 45000m
        },
        new()
        {
            Id = 2,
            Nombre = "Mouse Logitech",
            Descripcion = "Mouse inalámbrico",
            Precio = 1200m
        },
        new()
        {
            Id = 3,
            Nombre = "Monitor Samsung",
            Descripcion = "Monitor de 27 pulgadas",
            Precio = 12500m
        },
        new()
        {
            Id = 4,
            Nombre = "Teclado mecánico",
            Descripcion = "Teclado mecánico RGB",
            Precio = 3500m
        }
    ];



    public Task<IEnumerable<Producto>> ObtenerTodos()
    {
        return Task.FromResult(_productos.AsEnumerable());
    }

    public Task<Producto?> ObtenerPorId(int id)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(producto);
    }



}
