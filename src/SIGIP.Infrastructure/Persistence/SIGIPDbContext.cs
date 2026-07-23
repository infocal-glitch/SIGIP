using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SIGIP.Domain.Entities;
using SIGIP.Infrastructure.Identity;

namespace SIGIP.Infrastructure.Persistence;

/// <summary>
/// Contexto principal. Hereda de IdentityDbContext con SigipUser (IdentityUser
/// extendido) para integrar Usuarios/Roles/Permisos dentro del mismo esquema
/// relacional en PostgreSQL.
/// </summary>
public class SIGIPDbContext : IdentityDbContext<SigipUser, IdentityRole<Guid>, Guid>
{
    public SIGIPDbContext(DbContextOptions<SIGIPDbContext> options) : base(options) { }

    public DbSet<Institucion> Instituciones => Set<Institucion>();
    public DbSet<Sede> Sedes => Set<Sede>();
    public DbSet<Area> Areas => Set<Area>();
    public DbSet<Responsable> Responsables => Set<Responsable>();
    public DbSet<Cargo> Cargos => Set<Cargo>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Subcategoria> Subcategorias => Set<Subcategoria>();
    public DbSet<Marca> Marcas => Set<Marca>();
    public DbSet<Modelo> Modelos => Set<Modelo>();
    public DbSet<Estado> Estados => Set<Estado>();
    public DbSet<TipoBien> TiposBien => Set<TipoBien>();
    public DbSet<Bien> Bienes => Set<Bien>();
    public DbSet<Traslado> Traslados => Set<Traslado>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();
    public DbSet<Baja> Bajas => Set<Baja>();
    public DbSet<LevantamientoFisico> LevantamientosFisicos => Set<LevantamientoFisico>();
    public DbSet<DetalleLevantamiento> DetallesLevantamiento => Set<DetalleLevantamiento>();
    public DbSet<ConfiguracionSistema> ConfiguracionesSistema => Set<ConfiguracionSistema>();
    public DbSet<BitacoraEvento> BitacoraEventos => Set<BitacoraEvento>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(SIGIPDbContext).Assembly);

        // Filtro global: nunca mostrar registros eliminados lógicamente (soft-delete)
        builder.Entity<Institucion>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Sede>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Area>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Responsable>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Cargo>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Categoria>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Subcategoria>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Marca>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Modelo>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Estado>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<TipoBien>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Bien>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Traslado>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Prestamo>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<Baja>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<LevantamientoFisico>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<DetalleLevantamiento>().HasQueryFilter(e => !e.Eliminado);
        builder.Entity<ConfiguracionSistema>().HasQueryFilter(e => !e.Eliminado);
    }
}
