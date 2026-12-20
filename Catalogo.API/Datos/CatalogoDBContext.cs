using Catalogo.API.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.API.Datos;

public class CatalogoDBContext : DbContext
{
    public CatalogoDBContext(DbContextOptions options) : base(options)
    {
    }

    protected CatalogoDBContext()
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entidad =>
        {
            entidad.HasKey(e => e.Id);
            entidad.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entidad.Property(e => e.Descripcion).IsRequired().HasMaxLength(500);
            entidad.Property(e => e.Precio).HasPrecision(18, 2);
        });

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Producto> Productos { get; set; }

}
