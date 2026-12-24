using Pedidos.API.Dtos;
using System.Net;

namespace Pedidos.API.Sercicios;

public class ClienteCatalogo(HttpClient httpClient) : IClienteCatalogo
{
   
    public async Task<ProductoCatalogoDto?> ObtenerProductoPorId(int id, CancellationToken cancellationToken)
    {
        var response = await httpClient.GetAsync($"productos/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();

        var producto = await response.Content.ReadFromJsonAsync<ProductoCatalogoDto>(cancellationToken: cancellationToken);
        return producto;
    }
}