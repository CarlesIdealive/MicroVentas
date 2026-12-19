namespace Pedidos.API.Entidades;

public class DetallePedido
{
    public int ProductoId { get; set; }
    public required string NombreProducto { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal => Cantidad * PrecioUnitario;


}
