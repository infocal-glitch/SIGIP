using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SIGIP.Domain.Interfaces;

namespace SIGIP.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementación genérica del Repository Pattern sobre EF Core.
/// El Remove() aplica soft-delete en vez de borrar físicamente el registro,
/// preservando el historial patrimonial (requisito legal en instituciones públicas).
/// </summary>
public class EfRepository<T> : IRepository<T> where T : class
{
    protected readonly SIGIPDbContext Context;
    protected readonly DbSet<T> DbSet;

    public EfRepository(SIGIPDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await DbSet.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
        => await DbSet.AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => await DbSet.AsNoTracking().Where(predicate).ToListAsync(ct);

    public async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        await DbSet.AddAsync(entity, ct);
        return entity;
    }

    public void Update(T entity) => DbSet.Update(entity);

    public void Remove(T entity)
    {
        // Soft delete vía reflexión sobre AuditableEntity
        var prop = typeof(T).GetProperty("Eliminado");
        var fechaProp = typeof(T).GetProperty("FechaEliminacion");
        if (prop != null && fechaProp != null)
        {
            prop.SetValue(entity, true);
            fechaProp.SetValue(entity, DateTime.UtcNow);
            DbSet.Update(entity);
        }
        else
        {
            DbSet.Remove(entity);
        }
    }

    public IQueryable<T> Query() => DbSet.AsQueryable();
}
