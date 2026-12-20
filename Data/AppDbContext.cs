using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Pedidos.Models;

namespace Pedidos.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<LineaPedido> LineasPedido => Set<LineaPedido>();
    public DbSet<Descuento> Descuentos => Set<Descuento>();
    public DbSet<Factura> Facturas => Set<Factura>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Las fechas se guardan en UTC y se leen marcadas como UTC
        configurationBuilder.Properties<DateTime>().HaveConversion<ConversorFechaUtc>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Tipo).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.Zona).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Estado).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.CodigoDescuento).HasMaxLength(30);
            entity.Property(e => e.MotivoDevolucion).HasMaxLength(500);
            entity.Property(e => e.MotivoCancelacion).HasMaxLength(500);

            entity.HasOne(e => e.Cliente)
                  .WithMany()
                  .HasForeignKey(e => e.ClienteId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Lineas)
                  .WithOne()
                  .HasForeignKey(l => l.PedidoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LineaPedido>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(e => e.Producto)
                  .WithMany()
                  .HasForeignKey(e => e.ProductoId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Descuento>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Codigo).IsRequired().HasMaxLength(30);
            entity.HasIndex(e => e.Codigo).IsUnique();
            entity.Property(e => e.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Serie).IsRequired().HasMaxLength(1);
            entity.Property(e => e.Numero).IsRequired().HasMaxLength(20);
            entity.HasIndex(e => e.Numero).IsUnique();

            entity.HasOne<Pedido>()
                  .WithMany()
                  .HasForeignKey(e => e.PedidoId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private class ConversorFechaUtc : ValueConverter<DateTime, DateTime>
    {
        public ConversorFechaUtc()
            : base(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc)) { }
    }
}
