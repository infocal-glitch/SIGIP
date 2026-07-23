using SIGIP.Domain.Entities;

namespace SIGIP.Domain.Interfaces;

/// <summary>
/// Unit of Work: coordina repositorios y garantiza que cada caso de uso
/// (Command) se ejecute dentro de una única transacción.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<Institucion> Instituciones { get; }
    IRepository<Sede> Sedes { get; }
    IRepository<Area> Areas { get; }
    IRepository<Responsable> Responsables { get; }
    IRepository<Cargo> Cargos { get; }
    IRepository<Categoria> Categorias { get; }
    IRepository<Subcategoria> Subcategorias { get; }
    IRepository<Marca> Marcas { get; }
    IRepository<Modelo> Modelos { get; }
    IRepository<Estado> Estados { get; }
    IRepository<TipoBien> TiposBien { get; }
    IRepository<Bien> Bienes { get; }
    IRepository<Traslado> Traslados { get; }
    IRepository<Prestamo> Prestamos { get; }
    IRepository<Baja> Bajas { get; }
    IRepository<LevantamientoFisico> LevantamientosFisicos { get; }
    IRepository<DetalleLevantamiento> DetallesLevantamiento { get; }
    IRepository<ConfiguracionSistema> ConfiguracionesSistema { get; }
    IRepository<BitacoraEvento> BitacoraEventos { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
