using Microsoft.EntityFrameworkCore;
using Pedidos.API.Entidades;

namespace Pedidos.API.Datos;

public class PedidosDbContext: DbContext
{

    public PedidosDbContext(DbContextOptions options) : base(options)
    {
    }


    protected PedidosDbContext()
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pedido>(entidad =>
        {
            entidad.HasKey(p => p.Id);
            entidad.Property(p => p.FechaCreacion).IsRequired();
            entidad.Property(p => p.Estado).IsRequired();
            entidad.Property(p => p.Total)
                .HasPrecision(18, 2)
                .IsRequired();
            entidad.HasMany(p => p.Detalles)
                .WithOne(d => d.Pedido)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DetallePedido>(entidad =>
        {
            entidad.HasKey(d => d.Id);
            entidad.Property(d => d.ProductoId).IsRequired();
            entidad.Property(d => d.NombreProducto).IsRequired();
            entidad.Property(d => d.Cantidad).IsRequired();
            entidad.Property(d => d.PrecioUnitario)
                .HasPrecision(18, 2)
                .IsRequired();
        });
    }


    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<DetallePedido> DetallePedidos { get; set; }


}
