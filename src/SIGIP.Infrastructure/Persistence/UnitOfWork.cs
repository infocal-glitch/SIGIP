using SIGIP.Domain.Entities;
using SIGIP.Domain.Interfaces;
using SIGIP.Infrastructure.Persistence.Repositories;

namespace SIGIP.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly SIGIPDbContext _context;

    private IRepository<Institucion>? _instituciones;
    private IRepository<Sede>? _sedes;
    private IRepository<Area>? _areas;
    private IRepository<Responsable>? _responsables;
    private IRepository<Cargo>? _cargos;
    private IRepository<Categoria>? _categorias;
    private IRepository<Subcategoria>? _subcategorias;
    private IRepository<Marca>? _marcas;
    private IRepository<Modelo>? _modelos;
    private IRepository<Estado>? _estados;
    private IRepository<TipoBien>? _tiposBien;
    private IRepository<Bien>? _bienes;
    private IRepository<Traslado>? _traslados;
    private IRepository<Prestamo>? _prestamos;
    private IRepository<Baja>? _bajas;
    private IRepository<LevantamientoFisico>? _levantamientosFisicos;
    private IRepository<DetalleLevantamiento>? _detallesLevantamiento;
    private IRepository<ConfiguracionSistema>? _configuracionesSistema;
    private IRepository<BitacoraEvento>? _bitacoraEventos;

    public UnitOfWork(SIGIPDbContext context) => _context = context;

    public IRepository<Institucion> Instituciones => _instituciones ??= new EfRepository<Institucion>(_context);
    public IRepository<Sede> Sedes => _sedes ??= new EfRepository<Sede>(_context);
    public IRepository<Area> Areas => _areas ??= new EfRepository<Area>(_context);
    public IRepository<Responsable> Responsables => _responsables ??= new EfRepository<Responsable>(_context);
    public IRepository<Cargo> Cargos => _cargos ??= new EfRepository<Cargo>(_context);
    public IRepository<Categoria> Categorias => _categorias ??= new EfRepository<Categoria>(_context);
    public IRepository<Subcategoria> Subcategorias => _subcategorias ??= new EfRepository<Subcategoria>(_context);
    public IRepository<Marca> Marcas => _marcas ??= new EfRepository<Marca>(_context);
    public IRepository<Modelo> Modelos => _modelos ??= new EfRepository<Modelo>(_context);
    public IRepository<Estado> Estados => _estados ??= new EfRepository<Estado>(_context);
    public IRepository<TipoBien> TiposBien => _tiposBien ??= new EfRepository<TipoBien>(_context);
    public IRepository<Bien> Bienes => _bienes ??= new EfRepository<Bien>(_context);
    public IRepository<Traslado> Traslados => _traslados ??= new EfRepository<Traslado>(_context);
    public IRepository<Prestamo> Prestamos => _prestamos ??= new EfRepository<Prestamo>(_context);
    public IRepository<Baja> Bajas => _bajas ??= new EfRepository<Baja>(_context);
    public IRepository<LevantamientoFisico> LevantamientosFisicos => _levantamientosFisicos ??= new EfRepository<LevantamientoFisico>(_context);
    public IRepository<DetalleLevantamiento> DetallesLevantamiento => _detallesLevantamiento ??= new EfRepository<DetalleLevantamiento>(_context);
    public IRepository<ConfiguracionSistema> ConfiguracionesSistema => _configuracionesSistema ??= new EfRepository<ConfiguracionSistema>(_context);
    public IRepository<BitacoraEvento> BitacoraEventos => _bitacoraEventos ??= new EfRepository<BitacoraEvento>(_context);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);

    public void Dispose() => _context.Dispose();
}
