using System.Net;
using Microsoft.EntityFrameworkCore;
using Pedidos.API.Datos;
using Pedidos.API.Dtos;
using Pedidos.API.Entidades;
using Pedidos.API.Sercicios;
using Pedidos.API.Utilidades;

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
pedidos.MapGet("/", async (PedidosDbContext db, CancellationToken cancellationToken) =>
{
    var pedidos = await db.Pedidos
        .AsNoTracking()
        .Include(p => p.Detalles)
        .ToListAsync(cancellationToken);
    var dtos = pedidos.Select(p => p.ConvertirADTO());
    return Results.Ok(dtos);
});
pedidos.MapGet("/{id:int}", async (int id, PedidosDbContext db, CancellationToken cancellationToken) =>
{
    var pedido = await db.Pedidos
        .AsNoTracking()
        .Include(p => p.Detalles)
        .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    if (pedido is null)
    {
        return Results.NotFound();
    }
    return Results.Ok(pedido.ConvertirADTO());
});
pedidos.MapPost("/", async (CrearPedidoDto dto, 
    PedidosDbContext db,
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


    var pedidoCreado =  new Pedido
    {
        FechaCreacion = DateTime.UtcNow,
        Estado =  EstadoPedido.Pendiente,
        Detalles = detalles,
        Total = detalles.Sum(d => d.Cantidad * d.PrecioUnitario)
    };

    db.Pedidos.Add(pedidoCreado);
    await db.SaveChangesAsync(cancellationToken);
    return Results.Created($"/pedidos/{pedidoCreado.Id}", pedidoCreado.ConvertirADTO());
});


// Map default endpoints for health checks and aliveness checks.
app.MapDefaultEndpoints();

app.Run();

