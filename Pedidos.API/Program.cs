using System.Net;
using Microsoft.EntityFrameworkCore;
using Pedidos.API.Datos;
using Pedidos.API.Dtos;
using Pedidos.API.Entidades;
using Pedidos.API.Sercicios;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("pedidosdb") 
    ?? throw new InvalidOperationException("Connection string 'PedidosDbContext' not found.");

builder.Services.AddDbContext<PedidosDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.EnrichSqlServerDbContext<PedidosDbContext>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add common Aspire services: service discovery, resilience, health checks, and OpenTelemetry.
builder.AddServiceDefaults();


builder.Services.AddHttpClient("Catalogo", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["CatalogoUrl"] ?? "http://localhost:5127");
    client.Timeout = TimeSpan.FromSeconds(2);
});
builder.Services.AddSingleton<ServcioPedidosEnMemoria>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var pedidos = app.MapGroup("/pedidos");
pedidos.MapGet("/", async (Pedidos.API.Sercicios.ServcioPedidosEnMemoria servicio) =>
{
    var pedidos = await servicio.ObtenerTodos();
    return Results.Ok(pedidos);
});
pedidos.MapGet("/{id:int}", async (int id, Pedidos.API.Sercicios.ServcioPedidosEnMemoria servicio) =>
{
    var pedido = await servicio.ObtenerPorId(id);
    if (pedido is null)
    {
        return Results.NotFound();
    }
    return Results.Ok(pedido);
});
pedidos.MapPost("/", async (CrearPedidoDto dto, 
    ServcioPedidosEnMemoria servicio,
    IHttpClientFactory httpClientFactory,
    CancellationToken cancellationToken,
    ILogger<Program> logger,
    IConfiguration configuration
    ) =>
{
    // Obtener el valor de maximo-productos desde la variable que hemos cargado en el AppHost
    var maximoProductos = configuration.GetValue<int>("Pedidos_MaxProductos");
    logger.LogInformation("El valor de maximo-productos es {MaximoProductos}", maximoProductos);


    if (dto.Detalles is null || !dto.Detalles.Any())
    {
        return Results.BadRequest("El pedido debe contener al menos un detalle.");
    }
    logger.LogInformation("Creando pedido con {CantidadDetalles} detalles.", dto.Detalles.Count);

    var httpClient = httpClientFactory.CreateClient("Catalogo");
    var detalles = new List<DetallePedido>();

    try
    {

        foreach (var item in dto.Detalles)
        {
            using var response = await httpClient.GetAsync($"/productos/{item.ProductoId}", cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return Results.BadRequest($"El producto con id {item.ProductoId} no existe en el catalogo.");
            }
            if (!response.IsSuccessStatusCode)
            {
                return Results.StatusCode((int)response.StatusCode);
            }
            var producto = await response.Content.ReadFromJsonAsync<ProductoCatalogoDto>(cancellationToken: cancellationToken);
            if (producto is null)
            {
                return Results.StatusCode((int)HttpStatusCode.InternalServerError);
            }
            detalles.Add(new DetallePedido
            {
                ProductoId = item.ProductoId,
                NombreProducto = producto.Nombre,
                Cantidad = item.Cantidad,
                PrecioUnitario = producto.Precio
            });

        }
    
    }
    catch (OperationCanceledException ex)
        when (cancellationToken.IsCancellationRequested)
    {
        logger.LogError(ex, ex.Message);
        return Results.Problem("Catalogo tardó demasiado en responder.", 
            statusCode: (int)HttpStatusCode.RequestTimeout);
    }


    var pedidoCreado = await servicio.Crear(detalles);
    return Results.Created($"/pedidos/{pedidoCreado.Id}", pedidoCreado);
});


// Map default endpoints for health checks and aliveness checks.
app.MapDefaultEndpoints();

app.Run();

