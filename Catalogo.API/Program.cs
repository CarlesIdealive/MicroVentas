using Catalogo.API.Datos;
using Catalogo.API.DTOs;
using Catalogo.API.Entidades;
using Catalogo.API.Servicios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("catalogodb") ??
    throw new InvalidOperationException("Connection string 'catalogodb' not found.");
builder.Services.AddDbContext<CatalogoDBContext>(options =>
    options.UseSqlServer(connectionString));
builder.EnrichSqlServerDbContext<CatalogoDBContext>();


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add common Aspire services: service discovery, resilience, health checks, and OpenTelemetry.
builder.AddServiceDefaults();


// Al declarar el servicio como Singleton, se asegura que la misma instancia de ServicioCatalogoEnMemoria
// se utilice durante toda la vida de la aplicación.
// Esto es útil para mantener un estado compartido en memoria, como la lista de productos en este caso.
//builder.Services.AddSingleton<ServicioCatalogoEnMemoria>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


var productos = app.MapGroup("/productos");
productos.MapGet("/", async (CatalogoDBContext db) =>
{
    var productos = await db.Productos.AsNoTracking().ToListAsync();
    return Results.Ok(productos);
});
productos.MapGet("/{id:int}", async (int id, CatalogoDBContext db, ILogger<Program> logger) =>
{
    logger.LogInformation("Consultando producto con id {Id}.", id);
    var producto = await db.Productos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    if (producto is null)
    {
        logger.LogWarning("Producto con id {Id} no encontrado.", id);
        return Results.NotFound();
    }
    return Results.Ok(producto);
});
productos.MapPost("/",
    async (CrearProductoDTO dto, CatalogoDBContext db, ILogger<Program> logger) =>
    {
        var producto = new Producto
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio
        };
        db.Productos.Add(producto);
        await db.SaveChangesAsync();
        logger.LogInformation("Producto con id {Id} creado.", producto.Id);
        return Results.Created($"/productos/{producto.Id}", producto);
    }
);

// Map default endpoints for health checks and aliveness checks.
app.MapDefaultEndpoints();

app.Run();


