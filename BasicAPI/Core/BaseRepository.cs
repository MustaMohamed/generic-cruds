using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace BasicAPI.Core;

public class BaseRepository<T>(DbContext context) : IBaseRepository<T>
    where T : class, IBaseEntity
{
    private readonly DbContext _context = context;
    private readonly DbSet<T> _dbSet = context.Set<T>();

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }
    
    public async Task<IEnumerable<T>> GetAsync(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        params Expression<Func<T, object>>[] includeProperties)
    {
        IQueryable<T> query = _dbSet;

        // 1. Apply filter/where clause
        if (filter != null)
        {
            query = query.Where(filter);
        }

        // 2. Apply includes for related entities
        foreach (var includeProperty in includeProperties)
        {
            query = query.Include(includeProperty);
        }

        // 3. Apply ordering
        if (orderBy != null)
        {
            return await orderBy(query).ToListAsync();
        }
        else
        {
            return await query.ToListAsync();
        }
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        // The Attach method is used to start tracking an entity that is already in the database.
        _dbSet.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}