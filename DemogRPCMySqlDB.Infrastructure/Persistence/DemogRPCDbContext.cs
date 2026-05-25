using DemogRPCMySqlDB.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemogRPCMySqlDB.Infrastructure.Persistence
{
    public class DemogRPCDbContext(DbContextOptions<DemogRPCDbContext> options) : DbContext(options)
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Factura> Facturas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>(p =>
            {
                p.HasKey(x => x.Id);
                p.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
                p.Property(x => x.Email).IsRequired();
            });

            modelBuilder.Entity<Producto>(p =>
            {
                p.HasKey(x => x.Id);
                p.Property(x => x.Precio).HasColumnType("decimal(18, 2)");
                p.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
                p.Property(x => x.Stock).IsRequired();
            });

            // Configuración de la Entidad Factura
            modelBuilder.Entity<Factura>(f =>
            {
                f.HasKey(x => x.Id);
                f.Property(x => x.Total).HasColumnType("decimal(18, 2)");

                // Configuración del Agregado: Detalles anidados
                f.HasMany(x => x.Detalles)
                 .WithOne()
                 .HasForeignKey(d => d.FacturaId)
                 .OnDelete(DeleteBehavior.Cascade); // Si se borra la factura, se borran los detalles.

                // Configuración de la relación con Cliente
                f.HasOne(x => x.Cliente)
                 .WithMany()
                 .HasForeignKey(x => x.ClienteId);
            });

            // Configuración de DetalleFactura
            modelBuilder.Entity<DetalleFactura>(d =>
            {
                d.HasKey(x => x.Id);
                d.Property(x => x.PrecioUnitario).HasColumnType("decimal(18, 2)");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
