var builder = DistributedApplication.CreateBuilder(args);

// Referencia del Valor de la configuración en appsettings.Development.json
var maximoProductos = builder.AddParameter("maximo-productos", "20");
var llaveIA = builder.AddParameter("llave-ia", secret: true);

var catalogbuilder = builder.AddDotnetProject("catalogo", "../Catalogo.API/Catalogo.API.csproj")
    .WithEnvironment("llaveIA", llaveIA);

builder.AddDotnetProject("pedidos", "../Pedidos.API/Pedidos.API.csproj")
    .WithReference(catalogbuilder)
    .WithEnvironment("Pedidos_MaxProductos", maximoProductos)
    .WithEnvironment("llaveIA", llaveIA);






builder.Build().Run();
