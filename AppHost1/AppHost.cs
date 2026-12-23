var builder = DistributedApplication.CreateBuilder(args);

// Referencia del Valor de la configuración en secretos de usuario
var passwordSQL = builder.AddParameter("passwordSQL", secret: true);
//var llaveIA = builder.AddParameter("llave-ia", secret: true);
//Instalación de SQL Server con volumen de datos persistente
var sqlServer = builder.AddSqlServer("sql",password: passwordSQL).WithDataVolume();
//Nombre de la conexion/recurso , Nombre de la BDs
var catalogoDB = sqlServer.AddDatabase("catalogodb","CatalogoDB");
//Referencia del proyecto Catalogo.API y su dependencia de la base de datos
var catalogbuilder = builder.AddDotnetProject("catalogo", "../Catalogo.API/Catalogo.API.csproj")
    .WithReference(catalogoDB)
    .WaitFor(catalogoDB);
//.WithEnvironment("llaveIA", llaveIA);
catalogbuilder.AddEFMigrations("catalogos-migration").RunDatabaseUpdateOnStart();


// Referencia del proyecto Pedidos.API y su dependencia de la base de datos
var pedidosDB = sqlServer.AddDatabase("pedidosdb", "PedidosDB");
// Referencia del proyecto Pedidos.API y su dependencia de la base de datos
var pedidosbuilder = builder.AddDotnetProject("pedidos", "../Pedidos.API/Pedidos.API.csproj")
    .WithReference(catalogbuilder)
    .WithReference(pedidosDB)
    .WaitFor(pedidosDB);
pedidosbuilder.AddEFMigrations("pedidos-migration").RunDatabaseUpdateOnStart();





builder.Build().Run();
