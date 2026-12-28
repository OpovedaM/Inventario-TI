using InventarioTI.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioTI.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Area> Areas => Set<Area>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Equipo> Equipos => Set<Equipo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Valores que no se pueden repetir
        modelBuilder.Entity<Area>().HasIndex(a => a.Nombre).IsUnique();
        modelBuilder.Entity<Empleado>().HasIndex(e => e.Documento).IsUnique();
        modelBuilder.Entity<Equipo>().HasIndex(e => e.Serial).IsUnique();
        modelBuilder.Entity<Equipo>().HasIndex(e => e.CodigoInterno).IsUnique();
        modelBuilder.Entity<Equipo>().HasIndex(e => e.CodigoPublico).IsUnique();

        // Un área con empleados no se puede borrar
        modelBuilder.Entity<Empleado>()
            .HasOne(e => e.Area)
            .WithMany(a => a.Empleados)
            .HasForeignKey(e => e.AreaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}