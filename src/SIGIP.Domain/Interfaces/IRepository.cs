using System.Linq.Expressions;

namespace SIGIP.Domain.Interfaces;

/// <summary>
/// Repositorio genérico. Cada agregado del dominio obtiene su repositorio tipado
/// vía IUnitOfWork, evitando duplicar lógica CRUD en cada módulo.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<T> AddAsync(T entity, CancellationToken ct = default);
    void Update(T entity);
    void Remove(T entity); // soft-delete gestionado en la implementación
    IQueryable<T> Query();
}
