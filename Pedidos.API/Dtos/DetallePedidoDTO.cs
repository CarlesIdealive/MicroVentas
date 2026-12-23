namespace Pedidos.API.Dtos;

public record DetallePedidoDTO(int ProductoId, int Cantidad, decimal PrecioUnitario, string NombreProducto);
