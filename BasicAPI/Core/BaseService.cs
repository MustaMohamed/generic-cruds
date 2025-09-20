using System.Linq.Expressions;

namespace BasicAPI.Core;

public class BaseService<T>(IBaseRepository<T> repository) : IBaseService<T>
    where T : class, IBaseEntity
{
    public async Task<T?> GetByIdAsync(int id)
    {
        return await repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<T>> GetAsync(
        Expression<Func<T, bool>>? filter = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        params Expression<Func<T, object>>[] includeProperties)
    {
        return await repository.GetAsync(filter, orderBy, includeProperties);
    }

    public async Task<T> CreateAsync(T entity)
    {
        await repository.AddAsync(entity);
        await repository.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(int id, T entity)
    {
        var existingEntity = await repository.GetByIdAsync(id);

        if (existingEntity == null)
        {
            return false; // Not found
        }

        // Ensure the ID from the URL matches the entity ID
        entity.Id = id;

        repository.Update(entity);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id);

        if (entity == null)
        {
            return false; // Not found
        }

        repository.Delete(entity);
        await repository.SaveChangesAsync();
        return true;
    }
}