using Pedidos.API.Entidades;

namespace Pedidos.API.Dtos;

public record PedidoDTO(int Id, DateTime FechaCreacion, EstadoPedido Estado, decimal Total, List<DetallePedidoDTO> Detalles);
