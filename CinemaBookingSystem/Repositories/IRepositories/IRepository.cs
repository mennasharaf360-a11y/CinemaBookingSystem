using System.Linq.Expressions;

namespace CinemaBookingSystem.Repositories.IRepositories;

public interface IRepository<T> where T : class
{
    Task CreateAsync(T entity, CancellationToken ct = default);

    void Edit(T entity);

    void Delete(T entity);

    Task<int> CommitAsync(CancellationToken ct = default);

    IEnumerable<T> Get(Expression<Func<T, bool>>? expression = null,
        Expression<Func<T, object>>[]? includes = null,
        bool isTracked = true);

    T? GetOne(Expression<Func<T, bool>>? expression = null,
        Expression<Func<T, object>>[]? includes = null,
        bool isTracked = true);
}
