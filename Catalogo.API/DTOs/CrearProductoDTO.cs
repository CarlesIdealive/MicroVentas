namespace Catalogo.API.DTOs;

public record CrearProductoDTO(
    string Nombre,
    string Descripcion,
    decimal Precio);
