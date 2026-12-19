using Pedidos.API.Dtos;
using Pedidos.API.Entidades;

namespace Pedidos.API.Sercicios;

public class ServcioPedidosEnMemoria
{

    private readonly List<Pedido> _pedidos = [];

    public Task<Pedido> Crear(List<DetallePedido> detalles)
    { 
        var pedido = new Pedido
        {
            Id = _pedidos.Count + 1,
            FechaCreacion = DateTime.UtcNow,
            Estado = EstadoPedido.Pendiente,
            Detalles = detalles.Select(d =>
                new DetallePedido
                {
                    ProductoId = d.ProductoId,
                    NombreProducto = d.NombreProducto,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                }).ToList()
        };

        _pedidos.Add(pedido);

        return Task.FromResult(pedido);
    }

    public Task<IEnumerable<Pedido>> ObtenerTodos()
    {
        return Task.FromResult(_pedidos.AsEnumerable());
    }

    public Task<Pedido?> ObtenerPorId(int id)
    {
        return Task.FromResult(_pedidos.FirstOrDefault(p => p.Id == id));
    }

}
