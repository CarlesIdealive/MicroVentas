using Pedidos.API.Dtos;

namespace Pedidos.API.Sercicios;

public interface IClienteCatalogo
{
    Task<ProductoCatalogoDto?> ObtenerProductoPorId(int id, CancellationToken cancellationToken);
}
