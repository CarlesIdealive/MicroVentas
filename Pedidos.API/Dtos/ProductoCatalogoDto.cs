namespace Pedidos.API.Dtos;

// Son los datos que se quieren traer al pedido de un producto del catalogo, no es necesario traer todos los datos del producto, solo los que se necesitan para el pedido
public record ProductoCatalogoDto(int Id, string Nombre, string Descripcion, decimal Precio);
