using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Kukushka.Data.Entities.Base;
using LiteDB.Async;

namespace Kukushka.Data.Repositories.Base;

public abstract class BaseNoSQLRepository<T>(ILiteDatabaseAsync connection) : IRepository<T>
    where T : class, IEntity
{
    private readonly ILiteCollectionAsync<T> _collection = connection.GetCollection<T>();

    public bool IsReady { get; private set; } = true;

    public async Task<Guid?> Create(T item)
    {
        if (!IsReady)
            return null;

        return await _collection.InsertAsync(item);
    }

    public async Task<bool> Update(T item)
    {
        if (!IsReady)
            return false;

        return await _collection.UpdateAsync(item);
    }

    public async Task<bool> Delete(T item)
    {
        if (!IsReady)
            return false;

        return await _collection.DeleteAsync(item.Id);
    }

    public async Task<IEnumerable<T>> GetAll(int? skip = null, int? take = null)
    {
        if (!IsReady)
            return [];

        ILiteQueryableAsyncResult<T> query = _collection.Query();
        
        if (skip.HasValue)
            query = query.Skip(skip.Value);
        
        if (take.HasValue)
            query = query.Limit(take.Value);
        
        return await query.ToArrayAsync();
    }

    public async Task<T?> GetById(Guid id)
    {
        if (!IsReady)
            return null;
        
        return await _collection.FindOneAsync(x => x.Id == id);
    }

    public async Task<IEnumerable<T>> FilterBy(Expression<Func<T, bool>> predicate, int? skip = null, int? take = null)
    {
        if (!IsReady)
            return [];
        
        ILiteQueryableAsyncResult<T> query = _collection.Query().Where(predicate);
        if (skip.HasValue)
            query = query.Skip(skip.Value);
        
        if (take.HasValue)
            query = query.Limit(take.Value);
        
        return await query.ToArrayAsync();
    }
    
    public async Task<bool> EraseAll()
    {
        if (!IsReady)
            return false;

        await _collection.DeleteAllAsync();
        return true;
    }
}