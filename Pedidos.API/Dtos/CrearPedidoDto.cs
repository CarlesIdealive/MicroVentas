namespace Pedidos.API.Dtos;

public record CrearPedidoDto(
    List<CrearDetallePedidoDto> Detalles
);
