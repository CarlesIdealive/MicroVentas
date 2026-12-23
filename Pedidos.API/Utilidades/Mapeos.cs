using Pedidos.API.Dtos;
using Pedidos.API.Entidades;

namespace Pedidos.API.Utilidades;

public static class Mapeos
{
    public static PedidoDTO ConvertirADTO(this Pedido pedido)
    {
        return new PedidoDTO(
            pedido.Id,
            pedido.FechaCreacion,
            pedido.Estado,
            pedido.Total,
            [.. pedido.Detalles.Select(d => new DetallePedidoDTO(
                d.ProductoId,
                d.Cantidad,
                d.PrecioUnitario,
                d.NombreProducto
            ))]
        );
    }


}
