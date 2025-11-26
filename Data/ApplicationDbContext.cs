using Factory.Back.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Factory.Back.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {

        }
        public DbSet<Productos> Productos { get; set; }
        public DbSet<TiposEmpleado> TiposEmpleado { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Salidas> Salidas { get; set; }
        public DbSet<DetalleSalida> DetallesSalida { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // RELACIÓN 1:1 entre Empleado y Usuario
            modelBuilder.Entity<Empleado>()
                .HasOne(e => e.Usuario)
                .WithOne(u => u.Empleado)
                .HasForeignKey<Usuario>(u => u.IdEmp)
                .OnDelete(DeleteBehavior.Cascade);

            // RELACIÓN 1:N entre TipoEmpleado y Empleado
            modelBuilder.Entity<TiposEmpleado>()
                .HasMany(t => t.Empleados)
                .WithOne(e => e.TipoEmpleado)
                .HasForeignKey(e => e.IdTipEmp)
                .OnDelete(DeleteBehavior.Restrict);

            // RELACIÓN 1:N entre Proveedor y Productos
            modelBuilder.Entity<Proveedor>()
                .HasMany(p => p.Productos)
                .WithOne(b => b.Proveedor)
                .HasForeignKey(b => b.IdProveedor)
                .OnDelete(DeleteBehavior.Restrict);

            // RELACIÓN 1:N entre Categoria y Productos
            modelBuilder.Entity<Categoria>()
                .HasMany(c => c.Productos)
                .WithOne(b => b.Categoria)
                .HasForeignKey(b => b.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);

            // RELACIÓN 1:N entre Empleado y Salidas
            modelBuilder.Entity<Empleado>()
                .HasMany(e => e.Salidas)
                .WithOne(s => s.Empleado)
                .HasForeignKey(s => s.IdEmp)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuración de clave compuesta para DetallesSalida
            modelBuilder.Entity<DetalleSalida>()
                .HasKey(d => new { d.IdSalida, d.CodProducto });
        }
    }
}
