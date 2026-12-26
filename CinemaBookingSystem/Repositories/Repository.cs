using System.Linq.Expressions;
using CinemaBookingSystem.Data;
using CinemaBookingSystem.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace CinemaBookingSystem.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task CreateAsync(T entity, CancellationToken ct = default) =>
        await _dbSet.AddAsync(entity, ct);

    public void Edit(T entity) => _dbSet.Update(entity);

    public void Delete(T entity) => _dbSet.Remove(entity);

    public Task<int> CommitAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);

    public IEnumerable<T> Get(Expression<Func<T, bool>>? expression = null,
        Expression<Func<T, object>>[]? includes = null,
        bool isTracked = true)
    {
        var entities = _dbSet.AsQueryable();

        if (expression is not null)
            entities = entities.Where(expression);

        if (includes is not null)
            foreach (var include in includes)
                entities = entities.Include(include);

        if (!isTracked)
            entities = entities.AsNoTracking();

        return entities.AsEnumerable();
    }

    public T? GetOne(Expression<Func<T, bool>>? expression = null,
        Expression<Func<T, object>>[]? includes = null,
        bool isTracked = true) =>
        Get(expression, includes, isTracked).FirstOrDefault();
}
